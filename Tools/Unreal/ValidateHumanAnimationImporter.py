#!/usr/bin/env python3
"""Static guard for the human animation importer; does not require Unreal Python."""
import ast
from pathlib import Path

path = Path("Tools/Unreal/ImportHumanSquadAssets.py")
source = path.read_text(encoding="utf-8")
tree = ast.parse(source, filename=str(path))

assignments = {}
functions = {}
for node in tree.body:
    if isinstance(node, ast.Assign):
        for target in node.targets:
            if isinstance(target, ast.Name):
                assignments[target.id] = node.value
    elif isinstance(node, ast.FunctionDef):
        functions[node.name] = node

destination = assignments.get("ANIMATION_DESTINATION")
assert isinstance(destination, ast.BinOp), "Animation destination must be derived from character destination"
assert isinstance(destination.right, ast.Constant) and destination.right.value == "/SourceAnimations", (
    "Raw FBX clips must be isolated in /SourceAnimations"
)

options_fn = functions.get("make_fbx_animation_options")
assert options_fn is not None, "FBX source animation options function missing"
skeleton_assignments = [
    node for node in ast.walk(options_fn)
    if isinstance(node, ast.Assign)
    and any(isinstance(t, ast.Attribute) and t.attr == "skeleton" for t in node.targets)
]
assert skeleton_assignments, "FBX source import must explicitly leave skeleton unassigned"
assert any(isinstance(node.value, ast.Constant) and node.value.value is None for node in skeleton_assignments), (
    "FBX source clips must not be forced onto the target character Skeleton"
)

main_fn = functions.get("main")
assert main_fn is not None, "Importer main() missing"
calls = [
    node for node in ast.walk(main_fn)
    if isinstance(node, ast.Call)
    and isinstance(node.func, ast.Name)
    and node.func.id == "make_fbx_animation_options"
]
assert calls and all(not call.args and not call.keywords for call in calls), (
    "Importer must create source FBX options without passing the target Skeleton"
)

print("PASS: human animation importer keeps FBX source clips separate from target-skeleton animations.")
print("NOTE: this static guard does not run Unreal Editor or validate actual FBX compatibility.")

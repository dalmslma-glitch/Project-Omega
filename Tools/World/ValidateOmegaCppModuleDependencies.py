#!/usr/bin/env python3
"""Static Unreal C++ include/UHT/module dependency preflight for Project Omega."""
import re
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
SOURCE = ROOT / "Source" / "ProjectOmega"
BUILD = SOURCE / "ProjectOmega.Build.cs"

def require(ok, message):
    if not ok:
        raise SystemExit("FAIL: " + message)

def main():
    require(SOURCE.is_dir(), "Source/ProjectOmega directory is missing")
    require(BUILD.is_file(), "ProjectOmega.Build.cs is missing")
    source_files = sorted(
        p for p in SOURCE.iterdir()
        if p.is_file() and p.suffix in (".h", ".cpp")
    )
    require(source_files, "no C++ source/header files found")
    local_names = {p.name for p in source_files}
    missing_includes = []
    bad_generated_includes = []

    for path in source_files:
        text = path.read_text(encoding="utf-8")
        for include in re.findall(r'^\s*#include\s+"([^"]+)"', text, re.M):
            # Unreal Engine and plugin headers are commonly included with quotes too.
            # Only project-owned headers use the Omega/ProjectOmega naming convention;
            # validate those against this module's actual source/header inventory.
            include_name = Path(include).name
            is_project_header = include_name.startswith(("Omega", "ProjectOmega"))
            if (include.endswith((".h", ".hpp"))
                    and not include.endswith(".generated.h")
                    and is_project_header
                    and include_name not in local_names):
                missing_includes.append(f"{path.name} -> {include}")
        if path.suffix == ".h" and re.search(r'\bUCLASS\s*\(|\bUSTRUCT\s*\(|\bUENUM\s*\(', text):
            generated = path.stem + ".generated.h"
            includes = re.findall(r'^\s*#include\s+"([^"]+)"', text, re.M)
            if not includes or includes[-1] != generated:
                bad_generated_includes.append(path.name + " must include " + generated + " last")

    require(not missing_includes, "unresolved local includes:\n" + "\n".join(missing_includes))
    require(not bad_generated_includes, "UnrealHeaderTool generated include ordering errors:\n" + "\n".join(bad_generated_includes))

    build_text = BUILD.read_text(encoding="utf-8")
    required_modules = ("Core", "CoreUObject", "Engine", "InputCore", "AIModule",
                        "NavigationSystem", "UMG", "Slate", "SlateCore", "ChaosVehicles")
    absent = [name for name in required_modules if '"' + name + '"' not in build_text]
    require(not absent, "missing direct module dependencies: " + ", ".join(absent))

    hud = (SOURCE / "OmegaMobileHUDWidget.cpp").read_text(encoding="utf-8")
    if "FSlateColor" in hud or "FSlateFontInfo" in hud or "Input/Reply.h" in hud:
        require('"Slate"' in build_text and '"SlateCore"' in build_text,
                "HUD directly uses Slate types but Slate/SlateCore dependencies are not declared")

    game_mode = (SOURCE / "ProjectOmegaGameMode.cpp").read_text(encoding="utf-8")
    require("DefaultPawnClass = AProjectOmegaCharacter::StaticClass()" in game_mode,
            "default game mode is not configured for the 3D third-person player")
    require("PlayerControllerClass = AOmegaMobilePlayerController::StaticClass()" in game_mode,
            "default game mode is not configured for the mobile player controller")
    require("OmegaTopDown2DPawn" not in game_mode,
            "legacy 2D pawn must not be the default game-mode pawn")

    print("PASS: Project Omega local include, UHT ordering and module dependency preflight")
    print(f"Scanned: {len(source_files)} C++ headers/sources")
    print("Include policy: validates Omega*/ProjectOmega* project headers; treats other quoted headers as engine/plugin dependencies")
    print("Modules: Core, CoreUObject, Engine, InputCore, AIModule, NavigationSystem, UMG, Slate, SlateCore, ChaosVehicles")
    print("Default player: 3D ProjectOmegaCharacter + OmegaMobilePlayerController")
    print("LIMIT: static source checks only; UnrealHeaderTool, C++ compilation, linking and runtime remain unverified.")

if __name__ == "__main__":
    main()

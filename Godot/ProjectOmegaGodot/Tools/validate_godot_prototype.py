from pathlib import Path
import json
import re
import sys

root = Path(__file__).resolve().parents[1]
project = root / "project.godot"
scene = root / "Main.tscn"
world = root / "Scripts" / "main_world.gd"
controller = root / "Scripts" / "player_controller.gd"
target_dummy = root / "Scripts" / "target_dummy.gd"
enemy_ai = root / "Scripts" / "enemy_ai.gd"
mission_director = root / "Scripts" / "mission_director.gd"
campaign_registry = root / "Data" / "syria_campaign.json"
assets = root / "Assets"

required = [project, scene, world, controller, target_dummy, enemy_ai, mission_director, campaign_registry]
missing = [str(p.relative_to(root)) for p in required if not p.is_file()]
if missing:
    print("FAIL missing project files:", ", ".join(missing))
    sys.exit(1)

glbs = sorted(assets.glob("*.glb"))
if len(glbs) < 20:
    print(f"FAIL expected at least 20 copied GLB assets, found {len(glbs)}")
    sys.exit(1)

world_text = world.read_text(encoding="utf-8")
controller_text = controller.read_text(encoding="utf-8")
target_text = target_dummy.read_text(encoding="utf-8")
enemy_text = enemy_ai.read_text(encoding="utf-8")
mission_text = mission_director.read_text(encoding="utf-8")
registry = json.loads(campaign_registry.read_text(encoding="utf-8"))
checks = {
    "3D scene root": '[node name="OmegaWorld" type="Node3D"]' in scene.read_text(encoding="utf-8"),
    "3D terrain and solid collision": "StaticBody3D" in world_text and "CollisionShape3D" in world_text,
    "existing infantry GLB instantiation": 'res://Assets/infantry-soldier.glb' in world_text,
    "third-person camera": "SpringArm3D" in controller_text and "Camera3D" in controller_text,
    "touch movement and camera": "InputEventScreenDrag" in controller_text and "left_finger" in controller_text and "right_finger" in controller_text,
    "3D character physics": "CharacterBody3D" in controller_text and "move_and_slide()" in controller_text,
    "locomotion animation hooks": all(x in controller_text for x in ['"Idle"', '"Walk"', '"Run"']),
    "visible mobile joystick": "joystick_base = Panel.new()" in controller_text and "joystick_knob = Panel.new()" in controller_text,
    "touch jump, sprint and aim buttons": all(x in controller_text for x in ['"JUMP"', '"SPRINT"', '"AIM"']),
    "aim camera zoom": "aim_fov" in controller_text and "camera.fov = lerpf" in controller_text,
    "jump touch action wired": 'Input.action_press("jump")' in controller_text,
    "weapon firing raycast": "PhysicsRayQueryParameters3D.create" in controller_text and "_fire_weapon()" in controller_text,
    "reload and magazine": "magazine_size" in controller_text and "_finish_reload()" in controller_text,
    "fire and reload HUD controls": '"FIRE"' in controller_text and '"RELOAD"' in controller_text,
    "damageable 3D target dummy": "func apply_damage" in target_text and "queue_free()" in target_text,
    "five training targets spawned": "range(5)" in world_text and "_spawn_training_targets()" in world_text,
    "enemy patrol and awareness AI": "detection_range" in enemy_text and "wander_direction" in enemy_text and "move_and_slide()" in enemy_text,
    "three 3D enemies spawned": "range(3)" in world_text and "_spawn_enemies()" in world_text and "desert-soldier.glb" in world_text,
    "Damascus mission director wired": 'res://Scripts/mission_director.gd' in world_text and 'mission_director.call_deferred("setup", self)' in world_text,
    "three ordered mission objectives": all(x in mission_text for x in ["_on_civilians_rescued", "_on_evidence_found", "_on_extracted"]),
    "mission HUD and extraction completion": "MissionHUD" in mission_text and "completed = true" in mission_text,
    "in-game Arabic Turkish English language selector": all(x in mission_text for x in ['"ar"', '"tr"', '"en"', "_cycle_language", "language_button.pressed.connect"]),
    "localized mission objectives and completion": all(x in mission_text for x in ["objectives := {", "completion_lines :=", "voice_status_lines :="]),
    "right-to-left Arabic and left-to-right Turkish English": "Control.TEXT_DIRECTION_RTL" in mission_text and "Control.TEXT_DIRECTION_LTR" in mission_text,
    "Syria includes all 14 governorates": len(registry.get("regions", [])) == 14,
    "Damascus mission has three language text slots": all(k in registry["missions"][0] for k in ["title_ar", "title_tr", "title_en", "objectives_ar", "objectives_tr", "objectives_en"]),
}
failed = [name for name, ok in checks.items() if not ok]
for name, ok in checks.items():
    print(("PASS " if ok else "FAIL ") + name)
print(f"GLB assets copied: {len(glbs)}")
if failed:
    sys.exit(1)
print("PASS: static Godot full-3D project and Damascus mission structure audit.")
print("NOTE: this is a static source/JSON audit; it does not replace Godot runtime, visual, voice, or Android device QA.")

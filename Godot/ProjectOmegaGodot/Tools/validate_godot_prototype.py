from pathlib import Path
import json
import sys

root = Path(__file__).resolve().parents[1]
project = root / "project.godot"
scene = root / "Main.tscn"
world = root / "Scripts" / "main_world.gd"
controller = root / "Scripts" / "player_controller.gd"
target_dummy = root / "Scripts" / "target_dummy.gd"
enemy_ai = root / "Scripts" / "enemy_ai.gd"
radio_audio = root / "Audio" / "omega_radio_ops_ar.mp3"
mission_director = root / "Scripts" / "mission_director.gd"
campaign_registry = root / "Data" / "syria_campaign.json"
assets = root / "Assets"

required = [project, scene, world, controller, target_dummy, enemy_ai, mission_director, campaign_registry, radio_audio]
missing = [str(p.relative_to(root)) for p in required if not p.is_file()]
if missing:
    print("FAIL missing project files:", ", ".join(missing))
    sys.exit(1)

glbs = sorted(assets.glob("*.glb"))
if len(glbs) < 20:
    print(f"FAIL expected at least 20 copied GLB assets, found {len(glbs)}")
    sys.exit(1)

project_text = project.read_text(encoding="utf-8")
world_text = world.read_text(encoding="utf-8")
controller_text = controller.read_text(encoding="utf-8")
target_text = target_dummy.read_text(encoding="utf-8")
enemy_text = enemy_ai.read_text(encoding="utf-8")
mission_text = mission_director.read_text(encoding="utf-8")
registry = json.loads(campaign_registry.read_text(encoding="utf-8"))
mission_ids = {item.get("id") for item in registry.get("missions", [])}
checks = {
    "Android ETC2/ASTC texture import enabled": "textures/vram_compression/import_etc2_astc=true" in project_text,
    "3D scene root": '[node name="OmegaWorld" type="Node3D"]' in scene.read_text(encoding="utf-8"),
    "3D terrain and solid collision": "StaticBody3D" in world_text and "CollisionShape3D" in world_text,
    "existing infantry GLB instantiation": 'res://Assets/infantry-soldier.glb' in world_text,
    "third-person camera": "SpringArm3D" in controller_text and "Camera3D" in controller_text,
    "touch movement and camera": "InputEventScreenDrag" in controller_text and "left_finger" in controller_text and "right_finger" in controller_text,
    "3D character physics": "CharacterBody3D" in controller_text and "move_and_slide()" in controller_text,
    "locomotion animation hooks": all(x in controller_text for x in ['"Idle"', '"Walk"', '"Run"']),
    "visible mobile joystick": "joystick_base = Panel.new()" in controller_text and "joystick_knob = Panel.new()" in controller_text,
    "touch jump, sprint and aim buttons": all(x in controller_text for x in ['_add_hud_button(root, "قفز"', '_add_hud_button(root, "ركض"', '_add_hud_button(root, "تصويب"', '_set_touch_action(action, true)', '_set_touch_action(action, false)']),
    "aim camera zoom": "aim_fov" in controller_text and "camera.fov = lerpf" in controller_text,
    "weapon firing raycast": "PhysicsRayQueryParameters3D.create" in controller_text and "_fire_weapon()" in controller_text,
    "reload and magazine": "magazine_size" in controller_text and "_finish_reload()" in controller_text,
    "fire and reload HUD controls": all(x in controller_text for x in ['_add_hud_button(root, "إطلاق"', '_add_hud_button(root, "تلقيم"', 'action == "fire"', 'action == "reload"', '_fire_weapon()', '_start_reload()']),
    "damageable 3D target dummy": "func apply_damage" in target_text and "queue_free()" in target_text,
    "five training targets spawned": "range(5)" in world_text and "_spawn_training_targets()" in world_text,
    "enemy patrol and awareness AI": "detection_range" in enemy_text and "wander_direction" in enemy_text and "move_and_slide()" in enemy_text,
    "three 3D enemies spawned": "range(3)" in world_text and "_spawn_enemies()" in world_text and "desert-soldier.glb" in world_text,
    "mission selector and ordered objectives": all(x in mission_text for x in ["_next_mission", "_on_first_objective", "_on_second_objective", "_on_extracted"]),
    "mission HUD and extraction completion": "MissionHUD" in mission_text and "completed = true" in mission_text,
    "Arabic-only mission display without language selector": 'var language := "ar"' in mission_text and 'mission_button.text = "المهمة التالية"' in mission_text and "_cycle_language" not in mission_text and "language_button" not in mission_text,
    "localized mission objectives and completion": all(x in mission_text for x in ['"objectives":', '"complete":', '"voice":']),
    "right-to-left Arabic mission HUD": "Control.TEXT_DIRECTION_RTL" in mission_text and "HORIZONTAL_ALIGNMENT_RIGHT" in mission_text,
    "Syria includes all 14 governorates": len(registry.get("regions", [])) == 14,
    "All 14 governorates have mission data": len(mission_ids) == 14 and {r.get("id") + "_01" for r in registry.get("regions", [])}.issubset(mission_ids),
    "Rural Damascus mission region registered": any(r.get("id") == "SYR_RURAL_DAMASCUS" and r.get("status") == "IN_ENGINE_PROTOTYPE" for r in registry.get("regions", [])),
    "Aleppo mission region registered": any(r.get("id") == "SYR_ALEPPO" and r.get("status") == "IN_ENGINE_PROTOTYPE" for r in registry.get("regions", [])),
    "Aleppo 3D old-market blockout": "_spawn_aleppo_old_city()" in world_text and "AleppoStoneBuilding" in world_text,
    "Eight additional 3D governorate blockouts": "_spawn_governorate_locations()" in world_text and all(x in world_text for x in ["SYR_HOMS", "SYR_HAMA", "SYR_LATakia", "SYR_TARTUS", "SYR_IDLIB", "SYR_DEIR_EZ_ZOR", "SYR_RAQAA", "SYR_HASAKAH", "SYR_DARAA", "SYR_SUWAYDA", "SYR_QUNEITRA"]),
    "Mission director contains all 14 governorate missions": all((r.get("id") + "_01") in mission_text for r in registry.get("regions", [])),
    "Arabic radio operations voice is sequenced after commander briefing": "omega_radio_ops_ar.mp3" in world_text and "commander_voice.finished.connect(radio_voice.play)" in world_text,
    "Mission HUD title is Arabic": 'title.text = "مشروع أوميغا"' in mission_text,
}
failed = [name for name, ok in checks.items() if not ok]
for name, ok in checks.items():
    print(("PASS " if ok else "FAIL ") + name)
print(f"GLB assets copied: {len(glbs)}")
if failed:
    sys.exit(1)
print("PASS: static Godot full-3D project and all-14-governorate Syria campaign audit.")
print("NOTE: static source/JSON audit does not replace visual, voice, or Android device QA.")

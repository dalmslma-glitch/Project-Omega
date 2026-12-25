extends Node

var world: Node3D
var hud_label: Label
var objective_index := 0
var objectives := [
	"المهمة 1/3: توجه إلى نقطة المدنيين وأنقذهم",
	"المهمة 2/3: اعثر على ملف الفريق المفقود",
	"المهمة 3/3: عد إلى نقطة الإخلاء"
]
var completed := false

func setup(target_world: Node3D) -> void:
	world = target_world
	_create_hud()
	_create_marker("CivilianRescueZone", Vector3(0, 0, -16), Color(0.2, 0.8, 0.55), 2.8, _on_civilians_rescued)
	_create_marker("EvidenceZone", Vector3(0, 0, -29), Color(0.95, 0.72, 0.18), 2.4, _on_evidence_found)
	_create_marker("ExtractionZone", Vector3(0, 0, 23), Color(0.25, 0.65, 1.0), 3.2, _on_extracted)
	_update_hud()

func _create_hud() -> void:
	var layer := CanvasLayer.new()
	layer.name = "MissionHUD"
	world.add_child(layer)
	var panel := PanelContainer.new()
	panel.position = Vector2(18, 18)
	panel.custom_minimum_size = Vector2(440, 88)
	layer.add_child(panel)
	hud_label = Label.new()
	hud_label.name = "MissionObjective"
	hud_label.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	hud_label.add_theme_font_size_override("font_size", 22)
	hud_label.add_theme_color_override("font_color", Color(0.95, 0.98, 0.92))
	panel.add_child(hud_label)

func _create_marker(marker_name: String, marker_position: Vector3, marker_color: Color, radius: float, callback: Callable) -> void:
	var area := Area3D.new()
	area.name = marker_name
	area.position = marker_position
	area.collision_layer = 0
	area.collision_mask = 1
	var collision := CollisionShape3D.new()
	var sphere := SphereShape3D.new()
	sphere.radius = radius
	collision.shape = sphere
	area.add_child(collision)
	area.body_entered.connect(callback)
	world.add_child(area)
	var beacon := MeshInstance3D.new()
	var cylinder := CylinderMesh.new()
	cylinder.top_radius = 0.35
	cylinder.bottom_radius = 0.7
	cylinder.height = 2.2
	beacon.mesh = cylinder
	var material := StandardMaterial3D.new()
	material.albedo_color = marker_color
	material.emission_enabled = true
	material.emission = marker_color
	material.emission_energy_multiplier = 1.4
	beacon.material_override = material
	beacon.position = marker_position + Vector3(0, 1.1, 0)
	world.add_child(beacon)

func _is_player(body: Node3D) -> bool:
	return body.is_in_group("player")

func _on_civilians_rescued(body: Node3D) -> void:
	if objective_index == 0 and _is_player(body):
		objective_index = 1
		_update_hud()

func _on_evidence_found(body: Node3D) -> void:
	if objective_index == 1 and _is_player(body):
		objective_index = 2
		_update_hud()

func _on_extracted(body: Node3D) -> void:
	if objective_index == 2 and _is_player(body) and not completed:
		completed = true
		objective_index = 3
		_update_hud()

func _update_hud() -> void:
	if hud_label == null:
		return
	if completed:
		hud_label.text = "اكتملت المهمة: نداء من دمشق\nتم إنقاذ المدنيين واستعادة الملف والوصول إلى الإخلاء."
	else:
		hud_label.text = "PROJECT OMEGA — نداء من دمشق\n" + objectives[objective_index]

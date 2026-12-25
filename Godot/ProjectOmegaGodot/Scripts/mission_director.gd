extends Node

var world: Node3D
var hud_label: Label
var subtitle_label: Label
var language_button: Button
var mission_button: Button
var objective_index := 0
var language_index := 0
var mission_index := 0
var completed := false
var mission_nodes: Array[Node] = []

var languages := ["ar", "tr", "en"]
var language_names := ["العربية", "Türkçe", "English"]

var missions: Array[Dictionary] = [
	{
		"id": "SYR_DAMASCUS_01",
		"title": {"ar": "نداء من دمشق", "tr": "Şam'dan Çağrı", "en": "A Call from Damascus"},
		"objectives": {
			"ar": ["المهمة 1/3: توجه إلى نقطة المدنيين وأنقذهم", "المهمة 2/3: اعثر على ملف الفريق المفقود", "المهمة 3/3: عد إلى نقطة الإخلاء"],
			"tr": ["Görev 1/3: Sivillere ulaş ve onları kurtar", "Görev 2/3: Kayıp ekibin dosyasını bul", "Görev 3/3: Tahliye noktasına dön"],
			"en": ["Objective 1/3: Reach and rescue the civilians", "Objective 2/3: Find the missing team's dossier", "Objective 3/3: Return to the extraction point"]
		},
		"voice": {"ar": "الصوت غير مسجل بعد — الترجمة مفعّلة", "tr": "Ses kaydı henüz yok — altyazılar etkin", "en": "Voice not recorded yet — subtitles active"},
		"complete": {"ar": "اكتملت المهمة: أُنقذ المدنيون واستُعيد الملف وتم الإخلاء.", "tr": "Görev tamamlandı: Siviller kurtarıldı, dosya alındı ve tahliye tamamlandı.", "en": "Mission complete: civilians rescued, dossier recovered, and extraction completed."},
		"start": Vector3(0, 0.15, 8),
		"markers": [Vector3(0, 0, -16), Vector3(0, 0, -29), Vector3(0, 0, 23)]
	},
	{
		"id": "SYR_RURAL_DAMASCUS_01",
		"title": {"ar": "طريق الإغاثة", "tr": "Yardım Yolu", "en": "The Relief Route"},
		"objectives": {
			"ar": ["المهمة 1/3: أمّن قافلة الإغاثة عند مدخل البلدة", "المهمة 2/3: فعّل جهاز الاتصال فوق التلة", "المهمة 3/3: رافق القافلة إلى نقطة الإخلاء"],
			"tr": ["Görev 1/3: Kasaba girişindeki yardım konvoyunu güvene al", "Görev 2/3: Tepedeki telsizi etkinleştir", "Görev 3/3: Konvoyu tahliye noktasına götür"],
			"en": ["Objective 1/3: Secure the relief convoy at the town entrance", "Objective 2/3: Activate the radio on the hill", "Objective 3/3: Escort the convoy to extraction"]
		},
		"voice": {"ar": "الصوت غير مسجل بعد — الترجمة مفعّلة", "tr": "Ses kaydı henüz yok — altyazılar etkin", "en": "Voice not recorded yet — subtitles active"},
		"complete": {"ar": "اكتملت المهمة: أُمّنت القافلة وأُرسل نداء الاستغاثة ووصلت إلى الإخلاء.", "tr": "Görev tamamlandı: Konvoy güvene alındı, yardım çağrısı gönderildi ve tahliye tamamlandı.", "en": "Mission complete: the convoy is secure, the distress call is sent, and extraction is complete."},
		"start": Vector3(32, 0.15, 8),
		"markers": [Vector3(32, 0, -18), Vector3(48, 0, -36), Vector3(32, 0, 22)]
	},
	{
		"id": "SYR_ALEPPO_01",
		"title": {"ar": "أصداء حلب", "tr": "Halep'in Yankıları", "en": "Echoes of Aleppo"},
		"objectives": {
			"ar": ["المهمة 1/3: أمّن ممر السوق القديم", "المهمة 2/3: استعد سجل الاتصالات من مركز القيادة", "المهمة 3/3: توجه إلى منطقة الإخلاء الآمنة"],
			"tr": ["Görev 1/3: Eski çarşı geçidini güvene al", "Görev 2/3: Komuta merkezinden telsiz kayıtlarını al", "Görev 3/3: Güvenli tahliye bölgesine ulaş"],
			"en": ["Objective 1/3: Secure the Old Market passage", "Objective 2/3: Recover the radio log from the command post", "Objective 3/3: Reach the safe extraction zone"]
		},
		"voice": {"ar": "الصوت غير مسجل بعد — الترجمة مفعّلة", "tr": "Ses kaydı henüz yok — altyazılar etkin", "en": "Voice not recorded yet — subtitles active"},
		"complete": {"ar": "اكتملت المهمة: فُتح الممر واستُعيد سجل الاتصالات وتم الإخلاء.", "tr": "Görev tamamlandı: Geçit açıldı, telsiz kayıtları alındı ve tahliye tamamlandı.", "en": "Mission complete: the passage is secure, the radio log is recovered, and extraction is complete."},
		"start": Vector3(-48, 0.15, 8),
		"markers": [Vector3(-48, 0, -16), Vector3(-64, 0, -36), Vector3(-48, 0, 24)]
	}
]

func setup(target_world: Node3D) -> void:
	world = target_world
	_create_hud()
	_activate_mission(0)

func _create_hud() -> void:
	var layer := CanvasLayer.new()
	layer.name = "MissionHUD"
	world.add_child(layer)
	var panel := PanelContainer.new()
	panel.position = Vector2(18, 18)
	panel.custom_minimum_size = Vector2(560, 158)
	layer.add_child(panel)
	var column := VBoxContainer.new()
	panel.add_child(column)
	var header := HBoxContainer.new()
	column.add_child(header)
	var title := Label.new()
	title.text = "PROJECT OMEGA"
	title.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	header.add_child(title)
	mission_button = Button.new()
	mission_button.text = "المهمة التالية"
	mission_button.custom_minimum_size = Vector2(150, 42)
	mission_button.pressed.connect(_next_mission)
	header.add_child(mission_button)
	language_button = Button.new()
	language_button.custom_minimum_size = Vector2(110, 42)
	language_button.pressed.connect(_cycle_language)
	header.add_child(language_button)
	hud_label = Label.new()
	hud_label.name = "MissionObjective"
	hud_label.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	hud_label.add_theme_font_size_override("font_size", 19)
	hud_label.add_theme_color_override("font_color", Color(0.95, 0.98, 0.92))
	column.add_child(hud_label)
	subtitle_label = Label.new()
	subtitle_label.name = "MissionSubtitle"
	subtitle_label.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	subtitle_label.add_theme_font_size_override("font_size", 15)
	subtitle_label.add_theme_color_override("font_color", Color(0.95, 0.82, 0.48))
	column.add_child(subtitle_label)

func _cycle_language() -> void:
	language_index = (language_index + 1) % languages.size()
	_update_hud()

func _next_mission() -> void:
	_activate_mission((mission_index + 1) % missions.size())

func _activate_mission(index: int) -> void:
	mission_index = index
	objective_index = 0
	completed = false
	for node in mission_nodes:
		if is_instance_valid(node):
			node.queue_free()
	mission_nodes.clear()
	var mission: Dictionary = missions[mission_index]
	var markers: Array = mission["markers"]
	_create_marker("ObjectiveMarker1", markers[0], Color(0.2, 0.8, 0.55), 3.0, _on_first_objective)
	_create_marker("ObjectiveMarker2", markers[1], Color(0.95, 0.72, 0.18), 2.6, _on_second_objective)
	_create_marker("ExtractionMarker", markers[2], Color(0.25, 0.65, 1.0), 3.4, _on_extracted)
	var player := world.get_tree().get_first_node_in_group("player")
	if player != null:
		player.global_position = mission["start"]
		if player is CharacterBody3D:
			player.velocity = Vector3.ZERO
	_update_hud()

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
	mission_nodes.append(area)
	var beacon := MeshInstance3D.new()
	beacon.name = marker_name + "_Beacon"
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
	mission_nodes.append(beacon)

func _is_player(body: Node3D) -> bool:
	return body.is_in_group("player")

func _on_first_objective(body: Node3D) -> void:
	if objective_index == 0 and _is_player(body):
		objective_index = 1
		_update_hud()

func _on_second_objective(body: Node3D) -> void:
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
	var language: String = languages[language_index]
	var mission: Dictionary = missions[mission_index]
	language_button.text = language_names[language_index]
	mission_button.text = "المهمة التالية" if language == "ar" else ("Sonraki Görev" if language == "tr" else "Next Mission")
	var is_rtl := language == "ar"
	hud_label.text_direction = Control.TEXT_DIRECTION_RTL if is_rtl else Control.TEXT_DIRECTION_LTR
	subtitle_label.text_direction = Control.TEXT_DIRECTION_RTL if is_rtl else Control.TEXT_DIRECTION_LTR
	hud_label.horizontal_alignment = HORIZONTAL_ALIGNMENT_RIGHT if is_rtl else HORIZONTAL_ALIGNMENT_LEFT
	subtitle_label.horizontal_alignment = HORIZONTAL_ALIGNMENT_RIGHT if is_rtl else HORIZONTAL_ALIGNMENT_LEFT
	if completed:
		hud_label.text = mission["title"][language]
		subtitle_label.text = mission["complete"][language]
	else:
		hud_label.text = mission["title"][language] + "\n" + mission["objectives"][language][objective_index]
		subtitle_label.text = mission["voice"][language]

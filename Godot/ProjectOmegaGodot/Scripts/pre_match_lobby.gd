extends CanvasLayer
## Arabic pre-match lobby overlay. The 3D soldiers remain in the world behind this UI.
signal match_started

func _ready() -> void:
	layer = 20
	var root := Control.new()
	root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	add_child(root)
	var shade := ColorRect.new()
	shade.color = Color(0.025, 0.055, 0.075, 0.78)
	shade.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	root.add_child(shade)
	var panel := PanelContainer.new()
	panel.anchor_left = 0.06
	panel.anchor_top = 0.08
	panel.anchor_right = 0.94
	panel.anchor_bottom = 0.92
	root.add_child(panel)
	var style := StyleBoxFlat.new()
	style.bg_color = Color(0.035, 0.07, 0.085, 0.96)
	style.border_color = Color(0.78, 0.62, 0.22, 0.95)
	style.set_border_width_all(2)
	style.set_corner_radius_all(18)
	style.content_margin_left = 22
	style.content_margin_right = 22
	style.content_margin_top = 18
	style.content_margin_bottom = 18
	panel.add_theme_stylebox_override("panel", style)
	var column := VBoxContainer.new()
	column.add_theme_constant_override("separation", 14)
	panel.add_child(column)
	var title := Label.new()
	title.text = "PROJECT OMEGA"
	title.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	title.add_theme_font_size_override("font_size",  thirty_two())
	column.add_child(title)
	var subtitle := Label.new()
	subtitle.text = "ساحة انتظار ما قبل المباراة"
	subtitle.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	subtitle.add_theme_font_size_override("font_size", 22)
	column.add_child(subtitle)
	var flag_title := Label.new()
	flag_title.text = "علم سورية الجديد"
	flag_title.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	flag_title.add_theme_font_size_override("font_size", 16)
	column.add_child(flag_title)
	_add_flag_widget(column, 150, 30)
	var cards := HBoxContainer.new()
	cards.alignment = BoxContainer.ALIGNMENT_CENTER
	cards.add_theme_constant_override("separation", 16)
	column.add_child(cards)
	_add_character_card(cards, "الصقر", "قائد الفريق")
	_add_character_card(cards, "البرق", "مساعد القائد")
	var spacer := Control.new()
	spacer.size_flags_vertical = Control.SIZE_EXPAND_FILL
	column.add_child(spacer)
	var start := Button.new()
	start.text = "بدء المباراة"
	start.custom_minimum_size = Vector2(0, 64)
	start.add_theme_font_size_override("font_size", 28)
	start.pressed.connect(_on_start_pressed)
	column.add_child(start)
	var note := Label.new()
	note.text = "الصقر والبرق — فريق أوميغا"
	note.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	note.add_theme_font_size_override("font_size", 14)
	column.add_child(note)

func thirty_two() -> int:
	return 32

func _add_character_card(parent: HBoxContainer, title_text: String, detail: String) -> void:
	var card := PanelContainer.new()
	card.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	var box := StyleBoxFlat.new()
	box.bg_color = Color(0.10, 0.15, 0.17, 0.98)
	box.border_color = Color(0.78, 0.62, 0.22, 0.8)
	box.set_border_width_all(1)
	box.set_corner_radius_all(12)
	box.content_margin_left = 10
	box.content_margin_right = 10
	box.content_margin_top = 16
	box.content_margin_bottom = 16
	card.add_theme_stylebox_override("panel", box)
	parent.add_child(card)
	var content := VBoxContainer.new()
	content.alignment = BoxContainer.ALIGNMENT_CENTER
	content.add_theme_constant_override("separation", 8)
	card.add_child(content)
	var avatar := Label.new()
	avatar.text = "ص" if title_text == "الصقر" else "ب"
	avatar.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	avatar.add_theme_color_override("font_color", Color(0.90, 0.76, 0.38))
	avatar.add_theme_font_size_override("font_size", 42)
	content.add_child(avatar)
	var name := Label.new()
	name.text = title_text
	name.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	name.add_theme_font_size_override("font_size", 21)
	content.add_child(name)
	var desc := Label.new()
	desc.text = detail
	desc.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	desc.add_theme_font_size_override("font_size", 14)
	content.add_child(desc)
	var ready_label := Label.new()
	ready_label.text = "◆ مرجع المظهر معتمد"
	ready_label.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	ready_label.add_theme_color_override("font_color", Color(0.92, 0.72, 0.32))
	ready_label.add_theme_font_size_override("font_size", 13)
	content.add_child(ready_label)
	var model_status := Label.new()
	model_status.text = "النموذج ثلاثي الأبعاد قيد التجهيز"
	model_status.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	model_status.add_theme_color_override("font_color", Color(0.72, 0.78, 0.80))
	model_status.add_theme_font_size_override("font_size", 11)
	content.add_child(model_status)
	_add_flag_widget(content, 78, 22)

func _add_flag_widget(parent: Node, flag_width: float, stripe_height: float) -> void:
	var flag := VBoxContainer.new()
	flag.custom_minimum_size = Vector2(flag_width, stripe_height)
	flag.size_flags_horizontal = Control.SIZE_SHRINK_CENTER
	flag.add_theme_constant_override("separation", 0)
	parent.add_child(flag)
	var green := ColorRect.new()
	green.color = Color(0.0, 0.48, 0.24)
	green.custom_minimum_size.y = stripe_height / 3.0
	flag.add_child(green)
	var white_band := ColorRect.new()
	white_band.color = Color(0.96, 0.96, 0.92)
	white_band.custom_minimum_size.y = stripe_height / 3.0
	flag.add_child(white_band)
	var stars := Label.new()
	stars.text = "★  ★  ★"
	stars.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	stars.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	stars.add_theme_color_override("font_color", Color(0.82, 0.12, 0.15))
	stars.add_theme_font_size_override("font_size", max(9, int(stripe_height * 0.42)))
	stars.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	white_band.add_child(stars)
	var black := ColorRect.new()
	black.color = Color(0.08, 0.08, 0.08)
	black.custom_minimum_size.y = stripe_height / 3.0
	flag.add_child(black)

func _on_start_pressed() -> void:
	match_started.emit()
	queue_free()

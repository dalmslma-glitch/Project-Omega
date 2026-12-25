extends CharacterBody3D

@export var walk_speed := 5.2
@export var sprint_speed := 8.0
@export var jump_velocity := 4.5
@export var look_sensitivity := 0.0035
@export var aim_fov := 48.0

var model_root: Node3D
var camera_pivot: Node3D
var camera: Camera3D
var animation_player: AnimationPlayer
var left_finger := -1
var right_finger := -1
var move_origin := Vector2.ZERO
var move_value := Vector2.ZERO
var last_look := Vector2.ZERO
var sprint_touch := false
var aim_touch := false
var hud_layer: CanvasLayer
var joystick_knob: Panel
var joystick_base: Panel
var gravity := float(ProjectSettings.get_setting("physics/3d/default_gravity"))

func _ready() -> void:
	_add_keyboard_actions()
	_create_camera()
	_create_touch_hud()
	_find_animation_player()

func _add_keyboard_actions() -> void:
	var keys := {"move_left": KEY_A, "move_right": KEY_D, "move_forward": KEY_W, "move_back": KEY_S, "jump": KEY_SPACE, "sprint": KEY_SHIFT, "aim": KEY_CTRL}
	for action in keys:
		if not InputMap.has_action(action):
			InputMap.add_action(action)
		var key_event := InputEventKey.new()
		key_event.physical_keycode = keys[action]
		InputMap.action_add_event(action, key_event)

func _create_camera() -> void:
	camera_pivot = Node3D.new()
	camera_pivot.position = Vector3(0, 1.55, 0)
	add_child(camera_pivot)
	var arm := SpringArm3D.new()
	arm.spring_length = 5.0
	camera_pivot.add_child(arm)
	camera = Camera3D.new()
	camera.current = true
	camera.fov = 76
	arm.add_child(camera)

func _create_touch_hud() -> void:
	hud_layer = CanvasLayer.new()
	hud_layer.layer = 5
	add_child(hud_layer)
	var root := Control.new()
	root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	root.mouse_filter = Control.MOUSE_FILTER_IGNORE
	hud_layer.add_child(root)

	joystick_base = Panel.new()
	joystick_base.position = Vector2(42, -205)
	joystick_base.size = Vector2(150, 150)
	joystick_base.set_anchors_preset(Control.PRESET_BOTTOM_LEFT)
	joystick_base.mouse_filter = Control.MOUSE_FILTER_IGNORE
	joystick_base.add_theme_stylebox_override("panel", _panel_style(Color(0.08, 0.12, 0.12, 0.38), 75))
	root.add_child(joystick_base)
	joystick_knob = Panel.new()
	joystick_knob.position = Vector2(48, 48)
	joystick_knob.size = Vector2(54, 54)
	joystick_knob.mouse_filter = Control.MOUSE_FILTER_IGNORE
	joystick_knob.add_theme_stylebox_override("panel", _panel_style(Color(0.72, 0.82, 0.76, 0.72), 27))
	joystick_base.add_child(joystick_knob)

	_add_hud_button(root, "JUMP", Vector2(-112, -112), Vector2(88, 72), "jump")
	_add_hud_button(root, "SPRINT", Vector2(-220, -100), Vector2(92, 62), "sprint")
	_add_hud_button(root, "AIM", Vector2(-112, -202), Vector2(88, 62), "aim")

func _panel_style(color: Color, radius: int) -> StyleBoxFlat:
	var style := StyleBoxFlat.new()
	style.bg_color = color
	style.corner_radius_top_left = radius
	style.corner_radius_top_right = radius
	style.corner_radius_bottom_left = radius
	style.corner_radius_bottom_right = radius
	style.border_width_left = 2
	style.border_width_top = 2
	style.border_width_right = 2
	style.border_width_bottom = 2
	style.border_color = Color(0.8, 0.9, 0.82, 0.55)
	return style

func _add_hud_button(root: Control, caption: String, offset: Vector2, dimensions: Vector2, action: String) -> void:
	var button := Button.new()
	button.text = caption
	button.size = dimensions
	button.position = offset
	button.set_anchors_preset(Control.PRESET_BOTTOM_RIGHT)
	button.add_theme_font_size_override("font_size", 17)
	button.add_theme_color_override("font_color", Color.WHITE)
	button.add_theme_stylebox_override("normal", _panel_style(Color(0.08, 0.16, 0.13, 0.72), 14))
	button.add_theme_stylebox_override("pressed", _panel_style(Color(0.2, 0.42, 0.28, 0.92), 14))
	button.button_down.connect(func(): _set_touch_action(action, true))
	button.button_up.connect(func(): _set_touch_action(action, false))
	root.add_child(button)

func _set_touch_action(action: String, pressed: bool) -> void:
	if action == "jump":
		if pressed:
			Input.action_press("jump")
		else:
			Input.action_release("jump")
	elif action == "sprint":
		sprint_touch = pressed
	elif action == "aim":
		aim_touch = pressed

func _find_animation_player() -> void:
	model_root = get_node_or_null("SoldierVisual") as Node3D
	if model_root == null:
		return
	var pending: Array[Node] = [model_root]
	while not pending.is_empty():
		var n: Node = pending.pop_back()
		if n is AnimationPlayer:
			animation_player = n
			break
		for child in n.get_children():
			pending.append(child)
	if animation_player and animation_player.has_animation("Idle"):
		animation_player.play("Idle")

func _unhandled_input(event: InputEvent) -> void:
	var screen_width := get_viewport().get_visible_rect().size.x
	if event is InputEventScreenTouch:
		if event.pressed:
			if event.position.x < screen_width * 0.45 and left_finger == -1:
				left_finger = event.index
				move_origin = event.position
				move_value = Vector2.ZERO
			elif right_finger == -1:
				right_finger = event.index
				last_look = event.position
		else:
			if event.index == left_finger:
				left_finger = -1
				move_value = Vector2.ZERO
			if event.index == right_finger:
				right_finger = -1
	elif event is InputEventScreenDrag:
		if event.index == left_finger:
			move_value = ((event.position - move_origin) / 90.0).limit_length(1.0)
		elif event.index == right_finger:
			var d := event.position - last_look
			camera_pivot.rotation.y -= d.x * look_sensitivity
			camera_pivot.rotation.x = clampf(camera_pivot.rotation.x - d.y * look_sensitivity, -0.85, 0.35)
			last_look = event.position
	elif event is InputEventMouseMotion and Input.is_mouse_button_pressed(MOUSE_BUTTON_RIGHT):
		camera_pivot.rotation.y -= event.relative.x * look_sensitivity
		camera_pivot.rotation.x = clampf(camera_pivot.rotation.x - event.relative.y * look_sensitivity, -0.85, 0.35)

func _process(_delta: float) -> void:
	if joystick_knob:
		var offset := move_value * 42.0
		joystick_knob.position = Vector2(48, 48) + offset
	if camera:
		var target_fov := aim_fov if (aim_touch or Input.is_action_pressed("aim")) else 76.0
		camera.fov = lerpf(camera.fov, target_fov, 0.18)

func _physics_process(delta: float) -> void:
	if not is_on_floor():
		velocity.y -= gravity * delta
	if Input.is_action_just_pressed("jump") and is_on_floor():
		velocity.y = jump_velocity
	var keys := Input.get_vector("move_left", "move_right", "move_forward", "move_back")
	var axes := keys if keys.length() > 0.05 else move_value
	var b := camera_pivot.global_transform.basis
	var direction := b.x * axes.x - b.z * axes.y
	direction.y = 0
	direction = direction.normalized()
	var sprinting := sprint_touch or Input.is_action_pressed("sprint")
	var speed := sprint_speed if sprinting else walk_speed
	velocity.x = direction.x * speed
	velocity.z = direction.z * speed
	move_and_slide()
	if direction.length() > 0.1:
		rotation.y = lerp_angle(rotation.y, atan2(-direction.x, -direction.z), delta * 9.0)
		_play_clip("Run" if sprinting else "Walk")
	else:
		_play_clip("Idle")

func _play_clip(clip: String) -> void:
	if animation_player and animation_player.has_animation(clip) and animation_player.current_animation != clip:
		animation_player.play(clip)

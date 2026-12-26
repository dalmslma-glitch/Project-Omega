extends CharacterBody3D

@export var walk_speed := 5.2
@export var sprint_speed := 8.0
@export var jump_velocity := 4.5
@export var look_sensitivity := 0.0035
@export var aim_fov := 48.0
@export var magazine_size := 30
@export var fire_interval := 0.12
@export var reload_duration := 1.8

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
var ammo_in_magazine := 30
var is_reloading := false
var fire_cooldown := 0.0
var ammo_label: Label
var reload_timer: Timer
var hud_layer: CanvasLayer
var joystick_knob: Panel
var joystick_base: Panel
var gravity := float(ProjectSettings.get_setting("physics/3d/default_gravity"))

var max_player_health := 100.0
var player_health := 100.0
var health_label: Label
var vehicle_health_label: Label
var is_down := false
var active_vehicle: Node3D
var vehicle_button: Button
var heli_up_button: Button
var heli_down_button: Button
var heli_up_touch := false
var heli_down_touch := false
var heli_rocket_ammo := 8

func _ready() -> void:
	_add_keyboard_actions()
	_create_camera()
	_create_touch_hud()
	_find_animation_player()

func _add_keyboard_actions() -> void:
	var keys := {"move_left": KEY_A, "move_right": KEY_D, "move_forward": KEY_W, "move_back": KEY_S, "jump": KEY_SPACE, "sprint": KEY_SHIFT, "aim": KEY_CTRL, "fire": KEY_F, "reload": KEY_R, "interact": KEY_E}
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
	_create_training_weapon()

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

	_add_hud_button(root, "قفز", Vector2(-112, -112), Vector2(88, 72), "jump")
	_add_hud_button(root, "ركض", Vector2(-220, -100), Vector2(92, 62), "sprint")
	_add_hud_button(root, "تصويب", Vector2(-112, -202), Vector2(88, 62), "aim")
	_add_hud_button(root, "إطلاق", Vector2(-222, -205), Vector2(96, 78), "fire")
	_add_hud_button(root, "تلقيم", Vector2(-222, -292), Vector2(96, 62), "reload")
	vehicle_button = _add_hud_button(root, "قيادة", Vector2(-112, -292), Vector2(96, 62), "vehicle")
	heli_up_button = _add_hud_button(root, "ارتفاع ▲", Vector2(-330, -205), Vector2(98, 62), "heli_up")
	heli_down_button = _add_hud_button(root, "هبوط ▼", Vector2(-330, -132), Vector2(98, 62), "heli_down")
	heli_up_button.visible = false
	heli_down_button.visible = false
	health_label = Label.new()
	health_label.name = "PlayerHealth"
	health_label.text = "الصحة: 100 / 100"
	health_label.position = Vector2(18, 184)
	health_label.set_anchors_preset(Control.PRESET_TOP_LEFT)
	health_label.add_theme_font_size_override("font_size", 21)
	health_label.add_theme_color_override("font_color", Color(0.45, 1.0, 0.62))
	root.add_child(health_label)
	vehicle_health_label = Label.new()
	vehicle_health_label.name = "VehicleHealth"
	vehicle_health_label.text = "سلامة المركبة: 100%"
	vehicle_health_label.position = Vector2(18, 214)
	vehicle_health_label.set_anchors_preset(Control.PRESET_TOP_LEFT)
	vehicle_health_label.add_theme_font_size_override("font_size", 19)
	vehicle_health_label.add_theme_color_override("font_color", Color(0.45, 1.0, 0.62))
	vehicle_health_label.visible = false
	root.add_child(vehicle_health_label)
	ammo_label = Label.new()
	ammo_label.text = "30 / 30"
	ammo_label.position = Vector2(-150, -365)
	ammo_label.set_anchors_preset(Control.PRESET_BOTTOM_RIGHT)
	ammo_label.add_theme_font_size_override("font_size", 23)
	ammo_label.text_direction = Control.TEXT_DIRECTION_RTL
	ammo_label.horizontal_alignment = HORIZONTAL_ALIGNMENT_RIGHT
	ammo_label.add_theme_color_override("font_color", Color.WHITE)
	root.add_child(ammo_label)
	reload_timer = Timer.new()
	reload_timer.one_shot = true
	reload_timer.wait_time = reload_duration
	reload_timer.timeout.connect(_finish_reload)
	add_child(reload_timer)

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

func _add_hud_button(root: Control, caption: String, offset: Vector2, dimensions: Vector2, action: String) -> Button:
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
	return button

func _set_touch_action(action: String, pressed: bool) -> void:
	if action == "fire":
		if pressed:
			_fire_weapon()
	elif action == "reload":
		if pressed:
			_start_reload()
	elif action == "vehicle":
		if pressed:
			_toggle_vehicle()
	elif action == "jump":
		if pressed:
			Input.action_press("jump")
		else:
			Input.action_release("jump")
	elif action == "sprint":
		sprint_touch = pressed
	elif action == "aim":
		aim_touch = pressed
	elif action == "heli_up":
		heli_up_touch = pressed
	elif action == "heli_down":
		heli_down_touch = pressed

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
			var d: Vector2 = event.position - last_look
			camera_pivot.rotation.y -= d.x * look_sensitivity
			camera_pivot.rotation.x = clampf(camera_pivot.rotation.x - d.y * look_sensitivity, -0.85, 0.35)
			last_look = event.position
	elif event is InputEventMouseMotion and Input.is_mouse_button_pressed(MOUSE_BUTTON_RIGHT):
		camera_pivot.rotation.y -= event.relative.x * look_sensitivity
		camera_pivot.rotation.x = clampf(camera_pivot.rotation.x - event.relative.y * look_sensitivity, -0.85, 0.35)

func _process(delta: float) -> void:
	if health_label:
		health_label.text = "الصحة: %d / %d" % [int(player_health), int(max_player_health)]
		health_label.add_theme_color_override("font_color", Color(1.0, 0.38, 0.32) if player_health <= 30.0 else Color(0.45, 1.0, 0.62))
	if vehicle_health_label:
		var vehicle_has_integrity := is_instance_valid(active_vehicle) and active_vehicle.has_method("get_health_ratio")
		vehicle_health_label.visible = vehicle_has_integrity
		if vehicle_has_integrity:
			var ratio := float(active_vehicle.call("get_health_ratio"))
			var disabled_vehicle := bool(active_vehicle.call("is_vehicle_disabled"))
			vehicle_health_label.text = "المركبة معطلة — انزل" if disabled_vehicle else "سلامة المركبة: %d%%" % roundi(ratio * 100.0)
			var status_color := Color(1.0, 0.32, 0.24) if disabled_vehicle or ratio <= 0.25 else (Color(1.0, 0.72, 0.25) if ratio <= 0.55 else Color(0.45, 1.0, 0.62))
			vehicle_health_label.add_theme_color_override("font_color", status_color)
	fire_cooldown = maxf(0.0, fire_cooldown - delta)
	if ammo_label:
		if is_reloading:
			ammo_label.text = "جارٍ إعادة التسليح..."
		elif is_instance_valid(active_vehicle) and bool(active_vehicle.get_meta("is_helicopter", false)):
			ammo_label.text = "صواريخ: %d / 8" % heli_rocket_ammo
		elif is_instance_valid(active_vehicle) and bool(active_vehicle.get_meta("is_tank", false)):
			ammo_label.text = "مدفع الدبابة جاهز"
		elif is_instance_valid(active_vehicle) and bool(active_vehicle.get_meta("is_armored_transport", false)):
			ammo_label.text = "سلاح المدرعة جاهز"
		else:
			ammo_label.text = "%d / %d" % [ammo_in_magazine, magazine_size]
	if joystick_knob:
		var offset := move_value * 42.0
		joystick_knob.position = Vector2(48, 48) + offset
	var flying := is_instance_valid(active_vehicle) and bool(active_vehicle.get_meta("is_helicopter", false))
	if is_instance_valid(active_vehicle) and vehicle_button:
		var disabled_vehicle := active_vehicle.has_method("is_vehicle_disabled") and bool(active_vehicle.call("is_vehicle_disabled"))
		if disabled_vehicle:
			vehicle_button.text = "انزل من المركبة"
	if heli_up_button:
		heli_up_button.visible = flying
	if heli_down_button:
		heli_down_button.visible = flying
	if flying:
		if vehicle_button:
			var disabled_helicopter := active_vehicle.has_method("is_vehicle_disabled") and bool(active_vehicle.call("is_vehicle_disabled"))
			if disabled_helicopter:
				vehicle_button.text = "هبوط اضطراري..." if active_vehicle.global_position.y > 2.5 else "انزل من المروحية"
			else:
				vehicle_button.text = "هبط للخروج" if active_vehicle.global_position.y > 2.5 else "نزول المروحية"
		var helicopter_visual := active_vehicle.get_node_or_null("HelicopterVisual") as Node3D
		if helicopter_visual:
			var rotor := helicopter_visual.find_child("Main_Rotor", true, false) as Node3D
			if rotor == null:
				rotor = helicopter_visual.get_node_or_null("MainRotorPivot") as Node3D
			if rotor:
				rotor.rotate_y(delta * 30.0)
			var tail_rotor := helicopter_visual.find_child("Tail_Rotor", true, false) as Node3D
			if tail_rotor == null:
				tail_rotor = helicopter_visual.get_node_or_null("TailRotorPivot") as Node3D
			if tail_rotor:
				tail_rotor.rotate_z(delta * 42.0)
	if is_instance_valid(active_vehicle) and bool(active_vehicle.get_meta("is_armored_transport", false)):
		_update_armored_transport_turret(active_vehicle, delta)
	if camera:
		var target_fov := aim_fov if (aim_touch or Input.is_action_pressed("aim")) else 76.0
		camera.fov = lerpf(camera.fov, target_fov, 0.18)

func _physics_process(delta: float) -> void:
	if is_down:
		velocity = Vector3.ZERO
		return
	if is_instance_valid(active_vehicle):
		_drive_active_vehicle(delta)
		return
	if not is_on_floor():
		velocity.y -= gravity * delta
	if Input.is_action_just_pressed("jump") and is_on_floor():
		velocity.y = jump_velocity
	if Input.is_action_just_pressed("fire"):
		_fire_weapon()
	if Input.is_action_just_pressed("reload"):
		_start_reload()
	if Input.is_action_just_pressed("interact"):
		_toggle_vehicle()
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

func _drive_active_vehicle(delta: float) -> void:
	var vehicle := active_vehicle as CharacterBody3D
	if vehicle == null:
		active_vehicle = null
		return
	if vehicle.has_method("is_vehicle_disabled") and bool(vehicle.call("is_vehicle_disabled")):
		if bool(vehicle.get_meta("is_helicopter", false)) and vehicle.global_position.y > 1.2:
			vehicle.velocity = Vector3(0.0, -3.0, 0.0)
			vehicle.move_and_slide()
		else:
			vehicle.velocity = Vector3.ZERO
		return
	var keys := Input.get_vector("move_left", "move_right", "move_forward", "move_back")
	var axes := keys if keys.length() > 0.05 else move_value
	var is_tank := bool(vehicle.get_meta("is_tank", false))
	var is_helicopter := bool(vehicle.get_meta("is_helicopter", false))
	if is_helicopter:
		_drive_helicopter(vehicle, axes, delta)
		return
	var throttle := -axes.y
	var forward := -vehicle.global_transform.basis.z
	var current_speed := Vector2(vehicle.velocity.x, vehicle.velocity.z).dot(Vector2(forward.x, forward.z))
	var is_armored_transport := bool(vehicle.get_meta("is_armored_transport", false))
	var forward_limit := 8.5
	var reverse_limit := -4.0
	var acceleration := 3.8
	if not is_tank:
		forward_limit = 11.0 if is_armored_transport else 14.0
		reverse_limit = -4.5 if is_armored_transport else -5.0
		acceleration = 4.8 if is_armored_transport and absf(throttle) > 0.05 else (7.0 if is_armored_transport else (5.5 if absf(throttle) > 0.05 else 8.0))
	var target_speed := forward_limit if throttle > 0.05 else (reverse_limit if throttle < -0.05 else 0.0)
	current_speed = move_toward(current_speed, target_speed, acceleration * delta)
	if is_tank:
		if absf(axes.x) > 0.05:
			var turn_rate := 0.82 if absf(current_speed) > 0.35 else 0.62
			vehicle.rotation.y -= axes.x * turn_rate * (signf(current_speed) if absf(current_speed) > 0.35 else 1.0) * delta
	else:
		if absf(axes.x) > 0.05 and absf(current_speed) > 0.35:
			var steering_rate := 1.15 if is_armored_transport else 1.45
			var steering := steering_rate * clampf(absf(current_speed) / 5.0, 0.25, 1.0)
			vehicle.rotation.y -= axes.x * steering * signf(current_speed) * delta
	forward = -vehicle.global_transform.basis.z
	vehicle.velocity.x = forward.x * current_speed
	vehicle.velocity.z = forward.z * current_speed
	if not vehicle.is_on_floor():
		vehicle.velocity.y -= gravity * delta
	else:
		vehicle.velocity.y = minf(vehicle.velocity.y, 0.0)
	vehicle.move_and_slide()
	for part in vehicle.find_children("*", "Node3D", true, false):
		if part.is_in_group("vehicle_wheels"):
			part.rotate_object_local(Vector3.RIGHT, current_speed * delta / 0.42)
	if is_tank:
		_update_tank_turret(vehicle, delta)
	rotation.y = vehicle.rotation.y


func _drive_helicopter(vehicle: CharacterBody3D, axes: Vector2, delta: float) -> void:
	# Arcade flight model: responsive mobile controls with a stable hover.
	var forward := -vehicle.global_transform.basis.z
	var right := vehicle.global_transform.basis.x
	var horizontal_input := forward * (-axes.y) + right * axes.x
	horizontal_input.y = 0.0
	if horizontal_input.length() > 1.0:
		horizontal_input = horizontal_input.normalized()
	var desired_speed := 10.5
	var desired_horizontal := horizontal_input * desired_speed
	vehicle.velocity.x = move_toward(vehicle.velocity.x, desired_horizontal.x, 7.0 * delta)
	vehicle.velocity.z = move_toward(vehicle.velocity.z, desired_horizontal.z, 7.0 * delta)
	var vertical_input := 0.0
	if heli_up_touch or Input.is_action_pressed("jump"):
		vertical_input += 1.0
	if heli_down_touch or Input.is_action_pressed("aim"):
		vertical_input -= 1.0
	var desired_vertical := vertical_input * 5.0
	vehicle.velocity.y = move_toward(vehicle.velocity.y, desired_vertical, 8.5 * delta)
	if absf(axes.x) > 0.08:
		vehicle.rotation.y -= axes.x * 0.9 * delta
	var body := vehicle.get_node_or_null("HelicopterVisual") as Node3D
	if body:
		var bank := clampf(-axes.x * 0.16, -0.2, 0.2)
		var nose := clampf(axes.y * 0.12, -0.16, 0.16)
		body.rotation.z = lerpf(body.rotation.z, bank, minf(1.0, delta * 3.5))
		body.rotation.x = lerpf(body.rotation.x, nose, minf(1.0, delta * 3.5))
	vehicle.move_and_slide()
	rotation.y = vehicle.rotation.y

func _update_tank_turret(vehicle: CharacterBody3D, delta: float) -> void:
	var tank_visual := vehicle.get_node_or_null("TankVisual") as Node3D
	if tank_visual == null:
		return
	var turret := tank_visual.find_child("Turret", true, false) as Node3D
	if turret == null:
		return
	var target_yaw := camera_pivot.rotation.y
	turret.rotation.y = lerp_angle(turret.rotation.y, target_yaw, minf(1.0, delta * 5.5))
	var gun := turret.find_child("Gun", true, false) as Node3D
	if gun != null:
		gun.rotation.x = lerpf(gun.rotation.x, clampf(-camera_pivot.rotation.x * 0.25, -0.16, 0.16), minf(1.0, delta * 4.0))

func _fire_tank_cannon() -> void:
	if fire_cooldown > 0.0 or not is_instance_valid(active_vehicle):
		return
	var tank_visual := active_vehicle.get_node_or_null("TankVisual") as Node3D
	if tank_visual == null:
		return
	var turret := tank_visual.find_child("Turret", true, false) as Node3D
	if turret == null:
		return
	fire_cooldown = 1.15
	# The imported tank model faces local +Z; its visual root is rotated to face world -Z.
	var forward := turret.global_transform.basis.z.normalized()
	var gun := turret.find_child("Gun", true, false) as Node3D
	var origin := (gun.global_position + forward * 2.4) if gun != null else (turret.global_position + forward * 4.0)
	var endpoint := origin + forward * 180.0
	var query := PhysicsRayQueryParameters3D.create(origin, endpoint)
	query.exclude = [self, active_vehicle]
	var hit := get_world_3d().direct_space_state.intersect_ray(query)
	var tracer_end: Vector3 = hit.get("position", origin + forward * 130.0)
	_spawn_weapon_tracer(origin, tracer_end, Color(1.0, 0.52, 0.2), 0.075)
	if not hit.is_empty():
		var target: Object = hit.get("collider")
		if target and target.has_method("apply_damage"):
			target.apply_damage(100.0)



func _update_armored_transport_turret(vehicle: CharacterBody3D, delta: float) -> void:
	var vehicle_visual := vehicle.get_node_or_null("VehicleVisual") as Node3D
	if vehicle_visual == null:
		return
	var model := vehicle_visual.get_node_or_null("ImportedVehicleModel") as Node3D
	if model == null:
		return
	var turret := model.find_child("Turret", true, false) as Node3D
	if turret == null:
		return
	# Keep the APC/MRAP turret aligned with the player's look direction while driving.
	turret.rotation.y = lerp_angle(turret.rotation.y, camera_pivot.rotation.y, minf(1.0, delta * 5.0))
	var gun := turret.find_child("Gun", true, false) as Node3D
	if gun != null:
		gun.rotation.x = lerpf(gun.rotation.x, clampf(-camera_pivot.rotation.x * 0.22, -0.14, 0.14), minf(1.0, delta * 3.5))


func _fire_armored_transport_weapon() -> void:
	if fire_cooldown > 0.0 or not is_instance_valid(active_vehicle):
		return
	var vehicle_visual := active_vehicle.get_node_or_null("VehicleVisual") as Node3D
	if vehicle_visual == null:
		return
	var model := vehicle_visual.get_node_or_null("ImportedVehicleModel") as Node3D
	if model == null:
		return
	var turret := model.find_child("Turret", true, false) as Node3D
	if turret == null:
		return
	var gun := turret.find_child("Gun", true, false) as Node3D
	var forward := turret.global_transform.basis.z.normalized()
	var origin := gun.global_position + forward * 1.7 if gun != null else turret.global_position + forward * 2.8
	var endpoint := origin + forward * 120.0
	var query := PhysicsRayQueryParameters3D.create(origin, endpoint)
	query.exclude = [self, active_vehicle]
	var hit := get_world_3d().direct_space_state.intersect_ray(query)
	fire_cooldown = 0.38
	var tracer_end: Vector3 = hit.get("position", origin + forward * 82.0)
	_spawn_weapon_tracer(origin, tracer_end, Color(1.0, 0.76, 0.32), 0.038)
	if not hit.is_empty():
		var target: Object = hit.get("collider")
		if target and target.has_method("apply_damage"):
			target.apply_damage(42.0)


func _spawn_weapon_tracer(start_point: Vector3, end_point: Vector3, tint: Color, thickness: float) -> void:
	var scene := get_tree().current_scene
	if scene == null:
		return
	var distance := start_point.distance_to(end_point)
	if distance <= 0.1:
		return
	var tracer := MeshInstance3D.new()
	tracer.name = "PlayerWeaponTracer"
	var beam := BoxMesh.new()
	beam.size = Vector3(thickness, thickness, distance)
	tracer.mesh = beam
	var material := StandardMaterial3D.new()
	material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	material.albedo_color = Color(tint.r, tint.g, tint.b, 0.88)
	material.emission_enabled = true
	material.emission = tint
	material.emission_energy_multiplier = 1.8
	material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
	tracer.material_override = material
	scene.add_child(tracer)
	tracer.global_position = (start_point + end_point) * 0.5
	tracer.look_at(end_point, Vector3.UP)
	var tracer_tween := tracer.create_tween()
	tracer_tween.tween_property(material, "albedo_color:a", 0.0, 0.105)
	tracer_tween.tween_callback(tracer.queue_free)

	var flash := OmniLight3D.new()
	flash.name = "WeaponMuzzleFlash"
	flash.light_color = tint
	flash.light_energy = 1.35
	flash.omni_range = 2.4
	scene.add_child(flash)
	flash.global_position = start_point
	var flash_tween := flash.create_tween()
	flash_tween.tween_property(flash, "light_energy", 0.0, 0.07)
	flash_tween.finished.connect(flash.queue_free)


func _play_clip(clip: String) -> void:
	if animation_player and animation_player.has_animation(clip) and animation_player.current_animation != clip:
		animation_player.play(clip)


func _create_training_weapon() -> void:
	# Temporary 3D weapon silhouette; replace with detailed weapon art later.
	var weapon := Node3D.new()
	weapon.name = "Temporary3DWeapon"
	weapon.position = Vector3(0.34, -0.28, -0.62)
	camera.add_child(weapon)
	var receiver := MeshInstance3D.new()
	var receiver_mesh := BoxMesh.new()
	receiver_mesh.size = Vector3(0.13, 0.16, 0.52)
	receiver.mesh = receiver_mesh
	var metal := StandardMaterial3D.new()
	metal.albedo_color = Color(0.12, 0.15, 0.13)
	metal.metallic = 0.72
	metal.roughness = 0.38
	receiver.material_override = metal
	weapon.add_child(receiver)
	var barrel := MeshInstance3D.new()
	var barrel_mesh := CylinderMesh.new()
	barrel_mesh.top_radius = 0.025
	barrel_mesh.bottom_radius = 0.025
	barrel_mesh.height = 0.48
	barrel.mesh = barrel_mesh
	barrel.rotation_degrees.x = 90
	barrel.position.z = -0.43
	barrel.material_override = metal
	weapon.add_child(barrel)

func _fire_weapon() -> void:
	if is_instance_valid(active_vehicle):
		if active_vehicle.has_method("is_vehicle_disabled") and bool(active_vehicle.call("is_vehicle_disabled")):
			return
		if bool(active_vehicle.get_meta("is_tank", false)):
			_fire_tank_cannon()
		elif bool(active_vehicle.get_meta("is_helicopter", false)):
			_fire_helicopter_rocket()
		elif bool(active_vehicle.get_meta("is_armored_transport", false)):
			_fire_armored_transport_weapon()
		return
	if is_reloading or fire_cooldown > 0.0:
		return
	if ammo_in_magazine <= 0:
		_start_reload()
		return
	ammo_in_magazine -= 1
	fire_cooldown = fire_interval
	var origin := camera.global_position
	var endpoint := origin - camera.global_transform.basis.z * 250.0
	var query := PhysicsRayQueryParameters3D.create(origin, endpoint)
	query.exclude = [self]
	var hit := get_world_3d().direct_space_state.intersect_ray(query)
	var muzzle := camera.global_position + camera.global_transform.basis.x * 0.36 - camera.global_transform.basis.y * 0.24 - camera.global_transform.basis.z * 0.62
	var tracer_end: Vector3 = hit.get("position", origin - camera.global_transform.basis.z * 60.0)
	_spawn_weapon_tracer(muzzle, tracer_end, Color(1.0, 0.78, 0.34), 0.022)
	if not hit.is_empty():
		var target: Object = hit.get("collider")
		if target and target.has_method("apply_damage"):
			target.apply_damage(25.0)


func _fire_helicopter_rocket() -> void:
	if is_reloading or fire_cooldown > 0.0:
		return
	if heli_rocket_ammo <= 0:
		_start_reload()
		return
	if not is_instance_valid(active_vehicle):
		return
	var projectile_script := load("res://Scripts/rocket_projectile.gd")
	if projectile_script == null:
		return
	var forward := -active_vehicle.global_transform.basis.z
	var rocket := Node3D.new()
	rocket.name = "HelicopterRocketProjectile"
	rocket.set_script(projectile_script)
	rocket.call("configure", forward, active_vehicle, 80.0)
	get_tree().current_scene.add_child(rocket)
	rocket.global_position = active_vehicle.global_position + Vector3.UP * 1.45 + forward * 3.0
	heli_rocket_ammo -= 1
	fire_cooldown = 0.85

func _start_reload() -> void:
	if is_reloading:
		return
	if is_instance_valid(active_vehicle) and bool(active_vehicle.get_meta("is_helicopter", false)):
		if heli_rocket_ammo >= 8:
			return
		is_reloading = true
		if reload_timer:
			reload_timer.start(3.5)
		return
	if ammo_in_magazine >= magazine_size:
		return
	is_reloading = true
	if reload_timer:
		reload_timer.start(reload_duration)

func _finish_reload() -> void:
	if is_instance_valid(active_vehicle) and bool(active_vehicle.get_meta("is_helicopter", false)):
		heli_rocket_ammo = 8
	else:
		ammo_in_magazine = magazine_size
	is_reloading = false

func take_damage(amount: float) -> void:
	if is_down or amount <= 0.0:
		return
	player_health = maxf(0.0, player_health - amount)
	if player_health <= 0.0:
		is_down = true
		velocity = Vector3.ZERO
		_respawn_after_delay()

func _respawn_after_delay() -> void:
	await get_tree().create_timer(3.0).timeout
	if not is_inside_tree():
		return
	global_position = Vector3(0.0, 0.15, 8.0)
	velocity = Vector3.ZERO
	player_health = max_player_health
	is_down = false

func _toggle_vehicle() -> void:
	if is_instance_valid(active_vehicle):
		var vehicle := active_vehicle
		var disabled_helicopter := vehicle.has_method("is_vehicle_disabled") and bool(vehicle.call("is_vehicle_disabled"))
		if bool(vehicle.get_meta("is_helicopter", false)) and vehicle.global_position.y > 2.5 and not disabled_helicopter:
			return
		global_position = vehicle.global_position + vehicle.global_transform.basis.x * 2.5 + Vector3(0.0, 0.12, 0.0)
		rotation.y = vehicle.global_rotation.y
		vehicle.velocity.x *= 0.35
		vehicle.velocity.z *= 0.35
		camera_pivot.reparent(self, true)
		camera_pivot.position = Vector3(0.0, 1.55, 0.0)
		# The pivot is parented to the player again; keep its local yaw neutral.
		camera_pivot.rotation.y = 0.0
		active_vehicle = null
		collision_layer = 1
		collision_mask = 1
		if model_root:
			model_root.visible = true
		var arm := camera_pivot.get_child(0) as SpringArm3D if camera_pivot.get_child_count() > 0 else null
		if arm:
			arm.spring_length = 5.0
		if vehicle_button:
			vehicle_button.text = "قيادة"
		heli_up_touch = false
		heli_down_touch = false
		return
	var nearest: CharacterBody3D = null
	var nearest_distance := 5.5
	for candidate in get_tree().get_nodes_in_group("drivable_vehicles"):
		if not is_instance_valid(candidate) or not (candidate is CharacterBody3D):
			continue
		var vehicle := candidate as CharacterBody3D
		var distance := global_position.distance_to(vehicle.global_position)
		if distance < nearest_distance:
			nearest = vehicle
			nearest_distance = distance
	if nearest == null:
		return
	active_vehicle = nearest
	global_position = active_vehicle.global_position
	rotation.y = active_vehicle.global_rotation.y
	collision_layer = 0
	collision_mask = 0
	if model_root:
		model_root.visible = false
	camera_pivot.reparent(active_vehicle, true)
	camera_pivot.position = Vector3(0.0, 2.45, 0.0)
	# The vehicle already supplies the world heading to this child camera.
	# A second copy of the vehicle yaw would rotate the view twice.
	camera_pivot.rotation.y = 0.0
	var arm := camera_pivot.get_child(0) as SpringArm3D if camera_pivot.get_child_count() > 0 else null
	if arm:
		arm.spring_length = 7.5
	if vehicle_button:
		if bool(active_vehicle.get_meta("is_helicopter", false)):
			vehicle_button.text = "نزول المروحية"
		elif bool(active_vehicle.get_meta("is_tank", false)):
			vehicle_button.text = "نزول الدبابة"
		else:
			vehicle_button.text = "نزول"

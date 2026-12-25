extends CharacterBody3D

@export var walk_speed := 5.2
@export var sprint_speed := 8.0
@export var jump_velocity := 4.5
@export var look_sensitivity := 0.0035

var model_root: Node3D
var camera_pivot: Node3D
var animation_player: AnimationPlayer
var left_finger := -1
var right_finger := -1
var move_origin := Vector2.ZERO
var move_value := Vector2.ZERO
var last_look := Vector2.ZERO
var gravity := float(ProjectSettings.get_setting("physics/3d/default_gravity"))

func _ready() -> void:
	_add_keyboard_actions()
	_create_camera()
	_find_animation_player()

func _add_keyboard_actions() -> void:
	var keys := {"move_left": KEY_A, "move_right": KEY_D, "move_forward": KEY_W, "move_back": KEY_S, "jump": KEY_SPACE, "sprint": KEY_SHIFT}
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
	var camera := Camera3D.new()
	camera.current = true
	camera.fov = 76
	arm.add_child(camera)

func _find_animation_player() -> void:
	model_root = get_node_or_null("SoldierVisual")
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
	var speed := sprint_speed if Input.is_action_pressed("sprint") else walk_speed
	velocity.x = direction.x * speed
	velocity.z = direction.z * speed
	move_and_slide()
	if direction.length() > 0.1:
		rotation.y = lerp_angle(rotation.y, atan2(-direction.x, -direction.z), delta * 9.0)
		_play_clip("Run" if speed == sprint_speed else "Walk")
	else:
		_play_clip("Idle")

func _play_clip(clip: String) -> void:
	if animation_player and animation_player.has_animation(clip) and animation_player.current_animation != clip:
		animation_player.play(clip)

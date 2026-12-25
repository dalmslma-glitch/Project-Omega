extends CharacterBody3D
## Temporary squad partner controller.
## Uses a separate GLB character and available imported clips; procedural idle is a fallback.
@export var follow_distance := 2.4
@export var follow_speed := 3.8
@export var sprint_speed := 5.8
@export var stop_distance := 1.55
@export var idle_breath_amount := 0.018
@export var assist_range := 22.0
@export var assist_damage := 12.0
@export var assist_interval := 0.9
var assist_timer := 0.0

var follow_target: Node3D
var visual_root: Node3D
var animation_player: AnimationPlayer
var clips := {}
var idle_phase := 0.0
var base_visual_position := Vector3.ZERO

func _ready() -> void:
	_find_animation_player()
	_play_best_clip(["idle", "stand", "breath"])

func _physics_process(delta: float) -> void:
	idle_phase += delta
	assist_timer = maxf(0.0, assist_timer - delta)
	if assist_timer <= 0.0:
		_assist_nearby_enemies()
		assist_timer = assist_interval
	# Keep the companion grounded even when its leader is temporarily unavailable.
	if not is_on_floor():
		velocity.y -= 9.8 * delta
	else:
		velocity.y = 0.0
	if not is_instance_valid(follow_target):
		velocity.x = move_toward(velocity.x, 0.0, follow_speed * delta * 2.0)
		velocity.z = move_toward(velocity.z, 0.0, follow_speed * delta * 2.0)
		_play_best_clip(["idle", "stand", "breath"])
		_apply_idle_motion()
		move_and_slide()
		return
	var offset := global_position - follow_target.global_position
	offset.y = 0.0
	var distance := offset.length()
	if distance > follow_distance:
		var desired := follow_target.global_position + follow_target.global_transform.basis.x * 1.25 + follow_target.global_transform.basis.z * 1.9
		var direction := desired - global_position
		direction.y = 0.0
		if direction.length() > stop_distance:
			direction = direction.normalized()
			velocity.x = direction.x * (sprint_speed if distance > 6.0 else follow_speed)
			velocity.z = direction.z * (sprint_speed if distance > 6.0 else follow_speed)
			rotation.y = lerp_angle(rotation.y, atan2(-direction.x, -direction.z), delta * 6.0)
			_play_best_clip(["run", "jog"] if distance > 6.0 else ["walk", "move"])
		else:
			velocity.x = move_toward(velocity.x, 0.0, follow_speed * delta * 2.0)
			velocity.z = move_toward(velocity.z, 0.0, follow_speed * delta * 2.0)
			_play_best_clip(["idle", "stand", "breath"])
	else:
		velocity.x = move_toward(velocity.x, 0.0, follow_speed * delta * 2.0)
		velocity.z = move_toward(velocity.z, 0.0, follow_speed * delta * 2.0)
		_play_best_clip(["idle", "stand", "breath"])
	_apply_idle_motion()
	move_and_slide()

func _find_animation_player() -> void:
	if visual_root == null:
		return
	var pending: Array[Node] = [visual_root]
	while not pending.is_empty():
		var node: Node = pending.pop_back()
		if node is AnimationPlayer and animation_player == null:
			animation_player = node
			for clip_name in animation_player.get_animation_list():
				clips[str(clip_name).to_lower()] = str(clip_name)
		for child in node.get_children():
			pending.append(child)

func _play_best_clip(keywords: Array) -> void:
	if animation_player == null:
		return
	for keyword in keywords:
		for key in clips.keys():
			if str(key).contains(str(keyword)):
				var clip_name: String = clips[key]
				if animation_player.current_animation != clip_name:
					animation_player.play(clip_name)
				return

func _apply_idle_motion() -> void:
	if visual_root == null:
		return
	if animation_player == null or animation_player.current_animation.is_empty():
		visual_root.position = base_visual_position + Vector3(0.0, sin(idle_phase * 2.0) * idle_breath_amount, 0.0)

func _assist_nearby_enemies() -> void:
	if not is_inside_tree():
		return
	var enemies := get_tree().get_nodes_in_group("enemies")
	var nearest: Node3D = null
	var nearest_distance := assist_range
	for candidate in enemies:
		if not is_instance_valid(candidate) or not (candidate is Node3D):
			continue
		var enemy := candidate as Node3D
		var distance := global_position.distance_to(enemy.global_position)
		if distance < nearest_distance and enemy.has_method("apply_damage"):
			nearest = enemy
			nearest_distance = distance
	if nearest == null:
		return
	var origin := global_position + Vector3(0.0, 1.45, 0.0)
	var target_point := nearest.global_position + Vector3(0.0, 1.0, 0.0)
	var query := PhysicsRayQueryParameters3D.create(origin, target_point)
	query.exclude = [self]
	var hit := get_world_3d().direct_space_state.intersect_ray(query)
	if not hit.is_empty() and hit.get("collider") == nearest:
		nearest.call("apply_damage", assist_damage)

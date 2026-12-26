extends CharacterBody3D

@export var move_speed := 2.8
@export var detection_range := 64.0
@export var max_health := 100.0
@export var attack_range := 26.0
@export var attack_damage := 7.0
@export var attack_cooldown := 1.45

var health := 100.0
var player: Node3D
var gravity := float(ProjectSettings.get_setting("physics/3d/default_gravity"))
var wander_direction := Vector3.ZERO
var wander_time := 0.0
var attack_timer := 0.0

func _ready() -> void:
	health = max_health
	player = get_tree().get_first_node_in_group("player") as Node3D

func _physics_process(delta: float) -> void:
	attack_timer = maxf(0.0, attack_timer - delta)
	if not is_on_floor():
		velocity.y -= gravity * delta

	var target := _get_engagement_target()
	var direction := Vector3.ZERO
	var attacking := false
	if is_instance_valid(target):
		var offset: Vector3 = target.global_position - global_position
		offset.y = 0.0
		if offset.length() <= attack_range:
			attacking = true
			if attack_timer <= 0.0:
				_fire_at_target(target)
				attack_timer = attack_cooldown
		elif offset.length() <= detection_range:
			direction = offset.normalized()
			wander_time = 0.0
		else:
			wander_time -= delta
	else:
		wander_time -= delta

	if direction == Vector3.ZERO and not attacking and wander_time <= 0.0:
		var angle := randf_range(-PI, PI)
		wander_direction = Vector3(sin(angle), 0.0, cos(angle))
		wander_time = randf_range(1.5, 3.5)
	if direction == Vector3.ZERO and not attacking:
		direction = wander_direction * 0.35

	velocity.x = direction.x * move_speed
	velocity.z = direction.z * move_speed
	if attacking and is_instance_valid(target):
		var aim_direction: Vector3 = target.global_position - global_position
		aim_direction.y = 0.0
		if aim_direction.length() > 0.1:
			look_at(global_position + aim_direction, Vector3.UP)
	elif direction.length() > 0.1:
		look_at(global_position + direction, Vector3.UP)
	move_and_slide()

func _get_engagement_target() -> Node3D:
	if not is_instance_valid(player):
		return null
	var active_vehicle := player.get("active_vehicle") as Node3D
	if is_instance_valid(active_vehicle) and active_vehicle.has_method("apply_vehicle_damage"):
		if not bool(active_vehicle.call("is_vehicle_disabled")):
			return active_vehicle
	return player

func _fire_at_target(target: Node3D) -> void:
	if not is_instance_valid(target):
		return
	var target_is_player := target == player
	if target_is_player and not target.has_method("take_damage"):
		return
	if not target_is_player and not target.has_method("apply_vehicle_damage"):
		return
	var muzzle := global_position + Vector3(0.0, 1.28, 0.0)
	var target_height := 1.15 if target_is_player else 1.35
	var target_point := target.global_position + Vector3(0.0, target_height, 0.0)
	var query := PhysicsRayQueryParameters3D.create(muzzle, target_point)
	query.collision_mask = 1
	query.exclude = [self]
	var hit := get_world_3d().direct_space_state.intersect_ray(query)
	if hit.is_empty() or hit.get("collider") != target:
		return
	if target_is_player:
		target.call("take_damage", attack_damage)
	else:
		target.call("apply_vehicle_damage", attack_damage)
	_spawn_shot_tracer(muzzle, hit.get("position", target_point))

func _spawn_shot_tracer(start_point: Vector3, end_point: Vector3) -> void:
	var scene := get_tree().current_scene
	if scene == null:
		return
	var distance := start_point.distance_to(end_point)
	if distance <= 0.1:
		return
	var tracer := MeshInstance3D.new()
	tracer.name = "EnemyShotTracer"
	var beam := BoxMesh.new()
	beam.size = Vector3(0.025, 0.025, distance)
	tracer.mesh = beam
	var material := StandardMaterial3D.new()
	material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	material.albedo_color = Color(1.0, 0.78, 0.3, 0.9)
	material.emission_enabled = true
	material.emission = Color(1.0, 0.55, 0.12)
	material.emission_energy_multiplier = 1.7
	material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
	tracer.material_override = material
	scene.add_child(tracer)
	tracer.global_position = (start_point + end_point) * 0.5
	tracer.look_at(end_point, Vector3.UP)
	var tween := tracer.create_tween()
	tween.tween_property(material, "albedo_color:a", 0.0, 0.11)
	tween.tween_callback(tracer.queue_free)

func apply_damage(amount: float) -> void:
	health = maxf(0.0, health - amount)
	if health <= 0.0:
		queue_free()

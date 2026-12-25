extends CharacterBody3D

@export var move_speed := 2.4
@export var detection_range := 32.0
@export var max_health := 100.0
@export var attack_range := 2.1
@export var attack_damage := 8.0
@export var attack_cooldown := 1.25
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
	var direction := Vector3.ZERO
	var attacking := false
	if is_instance_valid(player):
		var offset: Vector3 = player.global_position - global_position
		offset.y = 0.0
		if offset.length() <= attack_range:
			attacking = true
			if attack_timer <= 0.0 and player.has_method("take_damage"):
				player.take_damage(attack_damage)
				attack_timer = attack_cooldown
		elif offset.length() <= detection_range:
			direction = offset.normalized()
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
	if direction.length() > 0.1:
		look_at(global_position + direction, Vector3.UP)
	move_and_slide()

func apply_damage(amount: float) -> void:
	health = maxf(0.0, health - amount)
	if health <= 0.0:
		queue_free()

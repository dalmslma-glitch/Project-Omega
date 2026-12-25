extends Node3D

@export var speed := 42.0
@export var damage := 80.0
@export var splash_radius := 4.5
@export var lifetime := 5.0

var travel_direction := Vector3.FORWARD
var owner_node: Node3D
var age := 0.0
var spent := false

func configure(direction: Vector3, owner: Node3D, rocket_damage: float = 80.0) -> void:
	travel_direction = direction.normalized()
	owner_node = owner
	damage = rocket_damage

func _ready() -> void:
	var body := MeshInstance3D.new()
	body.name = "RocketBody"
	var mesh := CapsuleMesh.new()
	mesh.radius = 0.12
	mesh.height = 0.95
	body.mesh = mesh
	body.rotation_degrees.x = 90.0
	var metal := StandardMaterial3D.new()
	metal.albedo_color = Color(0.22, 0.24, 0.21)
	metal.metallic = 0.72
	metal.roughness = 0.38
	body.material_override = metal
	add_child(body)

	var nose := MeshInstance3D.new()
	nose.name = "RocketNose"
	var nose_mesh := SphereMesh.new()
	nose_mesh.radius = 0.13
	nose_mesh.height = 0.24
	nose.mesh = nose_mesh
	nose.position.z = -0.48
	var glow := StandardMaterial3D.new()
	glow.albedo_color = Color(1.0, 0.42, 0.12)
	glow.emission_enabled = true
	glow.emission = Color(1.0, 0.24, 0.04)
	glow.emission_energy_multiplier = 2.2
	nose.material_override = glow
	add_child(nose)

	var exhaust := MeshInstance3D.new()
	exhaust.name = "RocketExhaust"
	var exhaust_mesh := SphereMesh.new()
	exhaust_mesh.radius = 0.10
	exhaust_mesh.height = 0.20
	exhaust.mesh = exhaust_mesh
	exhaust.position.z = 0.58
	exhaust.material_override = glow
	add_child(exhaust)
	if travel_direction.length() > 0.01:
		look_at(global_position + travel_direction, Vector3.UP)

func _physics_process(delta: float) -> void:
	if spent:
		return
	age += delta
	if age >= lifetime:
		_detonate(global_position, null)
		return
	var step := travel_direction * speed * delta
	var query := PhysicsRayQueryParameters3D.create(global_position, global_position + step)
	query.collision_mask = 1
	if is_instance_valid(owner_node):
		query.exclude = [owner_node]
	var hit := get_world_3d().direct_space_state.intersect_ray(query)
	if not hit.is_empty():
		_detonate(hit.position, hit.get("collider"))
	else:
		global_position += step

func _detonate(point: Vector3, direct_target: Object) -> void:
	if spent:
		return
	spent = true
	global_position = point
	if direct_target and direct_target.has_method("apply_damage"):
		direct_target.apply_damage(damage)
	for enemy in get_tree().get_nodes_in_group("enemies"):
		if not is_instance_valid(enemy) or enemy == direct_target:
			continue
		if enemy is Node3D and (enemy as Node3D).global_position.distance_to(point) <= splash_radius:
			if enemy.has_method("apply_damage"):
				enemy.apply_damage(damage * 0.65)
	_create_blast_visual()
	var timer := get_tree().create_timer(0.42)
	timer.timeout.connect(queue_free)

func _create_blast_visual() -> void:
	var blast := MeshInstance3D.new()
	blast.name = "RocketBlast"
	var sphere := SphereMesh.new()
	sphere.radius = 0.35
	sphere.height = 0.7
	blast.mesh = sphere
	var material := StandardMaterial3D.new()
	material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	material.albedo_color = Color(1.0, 0.34, 0.06, 0.82)
	material.emission_enabled = true
	material.emission = Color(1.0, 0.16, 0.02)
	material.emission_energy_multiplier = 2.5
	material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
	blast.material_override = material
	add_child(blast)
	var tween := create_tween()
	tween.tween_property(blast, "scale", Vector3.ONE * 5.0, 0.32)
	tween.parallel().tween_property(material, "albedo_color:a", 0.0, 0.32)

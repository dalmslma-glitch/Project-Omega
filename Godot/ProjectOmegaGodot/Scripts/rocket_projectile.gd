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

	var smoke := CPUParticles3D.new()
	smoke.name = "RocketSmokeTrail"
	smoke.position.z = 0.62
	smoke.amount = 28
	smoke.lifetime = 0.55
	smoke.emitting = true
	smoke.direction = Vector3(0.0, 0.0, 1.0)
	smoke.spread = 16.0
	smoke.initial_velocity_min = 0.8
	smoke.initial_velocity_max = 2.2
	smoke.gravity = Vector3(0.0, 0.35, 0.0)
	smoke.scale_amount_min = 0.08
	smoke.scale_amount_max = 0.2
	smoke.color = Color(0.34, 0.34, 0.31, 0.58)
	var smoke_mesh := SphereMesh.new()
	smoke_mesh.radius = 0.12
	smoke_mesh.height = 0.24
	smoke.mesh = smoke_mesh
	var smoke_material := StandardMaterial3D.new()
	smoke_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	smoke_material.albedo_color = Color(0.34, 0.34, 0.31, 0.58)
	smoke_material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
	smoke_material.billboard_mode = BaseMaterial3D.BILLBOARD_PARTICLES
	smoke_material.roughness = 1.0
	smoke_mesh.material = smoke_material
	add_child(smoke)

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
	# Stop rocket-only visuals so the impact effects remain clear.
	for rocket_part_name in ["RocketBody", "RocketNose", "RocketExhaust"]:
		var rocket_part := get_node_or_null(rocket_part_name) as Node3D
		if rocket_part:
			rocket_part.visible = false
	var trail := get_node_or_null("RocketSmokeTrail") as CPUParticles3D
	if trail:
		trail.emitting = false
	if direct_target and direct_target.has_method("apply_damage"):
		direct_target.apply_damage(damage)
	for enemy in get_tree().get_nodes_in_group("enemies"):
		if not is_instance_valid(enemy) or enemy == direct_target:
			continue
		if enemy is Node3D and (enemy as Node3D).global_position.distance_to(point) <= splash_radius:
			if enemy.has_method("apply_damage"):
				enemy.apply_damage(damage * 0.65)
	_create_blast_visual()
	# Keep the parent alive until the longer impact-smoke burst has completed.
	var timer := get_tree().create_timer(1.65)
	timer.timeout.connect(queue_free)

func _create_blast_visual() -> void:
	# Expanding hot core.
	var blast := MeshInstance3D.new()
	blast.name = "RocketBlast"
	var sphere := SphereMesh.new()
	sphere.radius = 0.35
	sphere.height = 0.7
	blast.mesh = sphere
	var material := StandardMaterial3D.new()
	material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	material.albedo_color = Color(1.0, 0.34, 0.06, 0.88)
	material.emission_enabled = true
	material.emission = Color(1.0, 0.16, 0.02)
	material.emission_energy_multiplier = 3.0
	material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
	blast.material_override = material
	add_child(blast)

	# Ground-level expanding shock ring.
	var shockwave := MeshInstance3D.new()
	shockwave.name = "BlastShockwave"
	var ring := TorusMesh.new()
	ring.inner_radius = 0.62
	ring.outer_radius = 1.0
	shockwave.mesh = ring
	shockwave.position.y = -0.12
	shockwave.scale = Vector3.ONE * 0.18
	var ring_material := StandardMaterial3D.new()
	ring_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	ring_material.albedo_color = Color(1.0, 0.48, 0.16, 0.9)
	ring_material.emission_enabled = true
	ring_material.emission = Color(1.0, 0.22, 0.04)
	ring_material.emission_energy_multiplier = 1.8
	ring_material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
	shockwave.material_override = ring_material
	add_child(shockwave)

	# Dark, temporary impact mark that fades instead of remaining in the world.
	var scorch := MeshInstance3D.new()
	scorch.name = "ImpactScorch"
	var scorch_mesh := CylinderMesh.new()
	scorch_mesh.top_radius = 0.92
	scorch_mesh.bottom_radius = 1.08
	scorch_mesh.height = 0.025
	scorch.mesh = scorch_mesh
	scorch.position.y = -0.18
	scorch.scale = Vector3(0.65, 1.0, 0.65)
	var scorch_material := StandardMaterial3D.new()
	scorch_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	scorch_material.albedo_color = Color(0.055, 0.045, 0.035, 0.72)
	scorch_material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
	scorch.material_override = scorch_material
	add_child(scorch)

	# Outward sparks.
	var sparks := CPUParticles3D.new()
	sparks.name = "BlastSparks"
	sparks.amount = 42
	sparks.one_shot = true
	sparks.explosiveness = 1.0
	sparks.lifetime = 0.72
	sparks.direction = Vector3.UP
	sparks.spread = 180.0
	sparks.initial_velocity_min = 3.0
	sparks.initial_velocity_max = 9.0
	sparks.gravity = Vector3(0.0, -8.5, 0.0)
	sparks.scale_amount_min = 0.035
	sparks.scale_amount_max = 0.13
	sparks.color = Color(1.0, 0.48, 0.12, 0.96)
	var spark_mesh := SphereMesh.new()
	spark_mesh.radius = 0.065
	spark_mesh.height = 0.13
	sparks.mesh = spark_mesh
	var spark_material := StandardMaterial3D.new()
	spark_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	spark_material.albedo_color = Color(1.0, 0.42, 0.08)
	spark_material.emission_enabled = true
	spark_material.emission = Color(1.0, 0.22, 0.02)
	spark_material.emission_energy_multiplier = 2.2
	spark_mesh.material = spark_material
	add_child(sparks)
	sparks.finished.connect(sparks.queue_free)

	# Rising charcoal smoke, independent from the short-lived rocket body.
	var smoke := CPUParticles3D.new()
	smoke.name = "BlastSmoke"
	smoke.amount = 30
	smoke.one_shot = true
	smoke.explosiveness = 0.22
	smoke.lifetime = 1.45
	smoke.direction = Vector3.UP
	smoke.spread = 24.0
	smoke.initial_velocity_min = 1.6
	smoke.initial_velocity_max = 3.8
	smoke.gravity = Vector3(0.0, 1.1, 0.0)
	smoke.scale_amount_min = 0.18
	smoke.scale_amount_max = 0.42
	smoke.color = Color(0.16, 0.15, 0.13, 0.72)
	var smoke_mesh := SphereMesh.new()
	smoke_mesh.radius = 0.34
	smoke_mesh.height = 0.68
	smoke.mesh = smoke_mesh
	var smoke_material := StandardMaterial3D.new()
	smoke_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	smoke_material.albedo_color = Color(0.18, 0.17, 0.15, 0.72)
	smoke_material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
	smoke_material.billboard_mode = BaseMaterial3D.BILLBOARD_PARTICLES
	smoke_mesh.material = smoke_material
	add_child(smoke)
	smoke.finished.connect(smoke.queue_free)

	# Brief light flash for nearby geometry.
	var flash := OmniLight3D.new()
	flash.name = "BlastFlash"
	flash.light_color = Color(1.0, 0.36, 0.08)
	flash.light_energy = 4.2
	flash.omni_range = 12.0
	add_child(flash)
	var light_tween := create_tween()
	light_tween.tween_property(flash, "light_energy", 0.0, 0.34)
	light_tween.parallel().tween_property(flash, "omni_range", 2.0, 0.34)
	light_tween.finished.connect(flash.queue_free)

	var blast_tween := create_tween()
	blast_tween.tween_property(blast, "scale", Vector3.ONE * 5.2, 0.34)
	blast_tween.parallel().tween_property(material, "albedo_color:a", 0.0, 0.34)
	var ring_tween := create_tween()
	ring_tween.tween_property(shockwave, "scale", Vector3(4.8, 0.16, 4.8), 0.42)
	ring_tween.parallel().tween_property(ring_material, "albedo_color:a", 0.0, 0.42)
	ring_tween.finished.connect(shockwave.queue_free)
	var scorch_tween := create_tween()
	scorch_tween.tween_property(scorch, "scale", Vector3(1.25, 1.0, 1.25), 0.35)
	scorch_tween.tween_property(scorch_material, "albedo_color:a", 0.0, 1.1)
	scorch_tween.finished.connect(scorch.queue_free)

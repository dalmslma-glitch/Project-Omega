extends CharacterBody3D

@export var max_health := 300.0

var current_health := 300.0
var disabled := false
var damage_smoke: CPUParticles3D

func _ready() -> void:
	current_health = max_health
	_create_damage_smoke()

func apply_vehicle_damage(amount: float) -> void:
	if disabled or amount <= 0.0:
		return
	current_health = maxf(0.0, current_health - amount)
	if current_health <= 0.0:
		_disable_vehicle()

func get_health_ratio() -> float:
	if max_health <= 0.0:
		return 0.0
	return clampf(current_health / max_health, 0.0, 1.0)

func is_vehicle_disabled() -> bool:
	return disabled

func _disable_vehicle() -> void:
	if disabled:
		return
	disabled = true
	velocity = Vector3.ZERO
	set_meta("vehicle_disabled", true)
	if damage_smoke:
		damage_smoke.emitting = true
	var warning_light := OmniLight3D.new()
	warning_light.name = "VehicleDamageWarning"
	warning_light.light_color = Color(1.0, 0.18, 0.035)
	warning_light.light_energy = 0.65
	warning_light.omni_range = 5.0
	warning_light.position = Vector3(0.0, 2.1, 0.0)
	add_child(warning_light)

func _create_damage_smoke() -> void:
	damage_smoke = CPUParticles3D.new()
	damage_smoke.name = "VehicleDamageSmoke"
	damage_smoke.position = Vector3(0.0, 2.0, 0.0)
	damage_smoke.amount = 26
	damage_smoke.lifetime = 1.25
	damage_smoke.emitting = false
	damage_smoke.direction = Vector3.UP
	damage_smoke.spread = 20.0
	damage_smoke.initial_velocity_min = 0.55
	damage_smoke.initial_velocity_max = 1.7
	damage_smoke.gravity = Vector3(0.0, 0.65, 0.0)
	damage_smoke.scale_amount_min = 0.16
	damage_smoke.scale_amount_max = 0.38
	damage_smoke.color = Color(0.18, 0.17, 0.15, 0.76)
	var smoke_mesh := SphereMesh.new()
	smoke_mesh.radius = 0.34
	smoke_mesh.height = 0.68
	damage_smoke.mesh = smoke_mesh
	var smoke_material := StandardMaterial3D.new()
	smoke_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	smoke_material.albedo_color = Color(0.18, 0.17, 0.15, 0.76)
	smoke_material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
	smoke_material.billboard_mode = BaseMaterial3D.BILLBOARD_PARTICLES
	smoke_mesh.material = smoke_material
	add_child(damage_smoke)

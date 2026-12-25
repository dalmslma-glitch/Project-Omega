extends StaticBody3D

@export var max_health := 100.0
var health := 100.0
var body_mesh: MeshInstance3D

func _ready() -> void:
	health = max_health
	body_mesh = get_node_or_null("BodyMesh") as MeshInstance3D

func apply_damage(amount: float) -> void:
	health = maxf(0.0, health - amount)
	if body_mesh:
		var material := StandardMaterial3D.new()
		material.albedo_color = Color(0.75, 0.12, 0.08) if health <= 0.0 else Color(0.75, 0.48, 0.12)
		material.roughness = 0.85
		body_mesh.material_override = material
	if health <= 0.0:
		queue_free()

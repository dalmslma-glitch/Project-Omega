extends Node3D

const SOLDIER = preload("res://Assets/infantry-soldier.glb")
const ENEMY_SOLDIER = preload("res://Assets/desert-soldier.glb")

func _ready() -> void:
	var env := WorldEnvironment.new()
	var e := Environment.new()
	e.background_mode = Environment.BG_SKY
	e.sky = Sky.new()
	e.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
	e.ambient_light_color = Color(0.48, 0.52, 0.58)
	e.ambient_light_energy = 0.7
	env.environment = e
	add_child(env)

	var sun := DirectionalLight3D.new()
	sun.rotation_degrees = Vector3(-48, -32, 0)
	sun.shadow_enabled = true
	add_child(sun)

	var floor := StaticBody3D.new()
	floor.name = "3D_Terrain"
	var floor_mesh := MeshInstance3D.new()
	var plane := PlaneMesh.new()
	plane.size = Vector2(240, 240)
	floor_mesh.mesh = plane
	var floor_mat := StandardMaterial3D.new()
	floor_mat.albedo_color = Color(0.24, 0.29, 0.22)
	floor_mat.roughness = 1.0
	floor_mesh.material_override = floor_mat
	floor.add_child(floor_mesh)
	var floor_collision := CollisionShape3D.new()
	var floor_shape := BoxShape3D.new()
	floor_shape.size = Vector3(240, 0.2, 240)
	floor_collision.shape = floor_shape
	floor_collision.position.y = -0.1
	floor.add_child(floor_collision)
	add_child(floor)

	# Temporary Damascus 3D blockout buildings; replace with detailed city assets later.
	for i in range(8):
		var building := StaticBody3D.new()
		var mesh := MeshInstance3D.new()
		var box := BoxMesh.new()
		box.size = Vector3(8 + (i % 3) * 2, 6, 8)
		mesh.mesh = box
		var mat := StandardMaterial3D.new()
		mat.albedo_color = Color(0.32, 0.34, 0.32)
		mat.roughness = 0.95
		mesh.material_override = mat
		building.add_child(mesh)
		var collision := CollisionShape3D.new()
		var shape := BoxShape3D.new()
		shape.size = box.size
		collision.shape = shape
		building.add_child(collision)
		building.position = Vector3(float((i % 4) - 2) * 24, 3, -35 - float(i / 4) * 42)
		add_child(building)

	var player := CharacterBody3D.new()
	player.name = "PlayerSoldier"
	player.add_to_group("player")
	player.set_script(load("res://Scripts/player_controller.gd"))
	var hitbox := CollisionShape3D.new()
	var capsule := CapsuleShape3D.new()
	capsule.radius = 0.42
	capsule.height = 1.9
	hitbox.shape = capsule
	hitbox.position.y = 0.95
	player.add_child(hitbox)
	var visual := Node3D.new()
	visual.name = "SoldierVisual"
	visual.add_child(SOLDIER.instantiate())
	player.add_child(visual)
	player.set("model_root", visual)
	add_child(player)
	player.position = Vector3(0, 0.15, 8)
	_spawn_training_targets()
	_spawn_enemies()
	var mission_director := Node.new()
	mission_director.name = "SyriaDamascusMission"
	mission_director.set_script(load("res://Scripts/mission_director.gd"))
	add_child(mission_director)
	mission_director.call_deferred("setup", self)


func _spawn_training_targets() -> void:
	var target_script := load("res://Scripts/target_dummy.gd")
	for i in range(5):
		var target := StaticBody3D.new()
		target.name = "TrainingTarget_%02d" % i
		target.set_script(target_script)
		var body := MeshInstance3D.new()
		body.name = "BodyMesh"
		var capsule_mesh := CapsuleMesh.new()
		capsule_mesh.radius = 0.42
		capsule_mesh.height = 1.8
		body.mesh = capsule_mesh
		body.position.y = 1.0
		var material := StandardMaterial3D.new()
		material.albedo_color = Color(0.55, 0.48, 0.32)
		material.roughness = 0.9
		body.material_override = material
		target.add_child(body)
		var head := MeshInstance3D.new()
		var head_mesh := SphereMesh.new()
		head_mesh.radius = 0.25
		head_mesh.height = 0.5
		head.mesh = head_mesh
		head.position.y = 2.05
		head.material_override = material
		target.add_child(head)
		var collision := CollisionShape3D.new()
		var shape := CapsuleShape3D.new()
		shape.radius = 0.48
		shape.height = 2.1
		collision.shape = shape
		collision.position.y = 1.05
		target.add_child(collision)
		target.position = Vector3(float(i - 2) * 3.0, 0.0, -24.0 - float(i % 2) * 5.0)
		add_child(target)


func _spawn_enemies() -> void:
	var enemy_script := load("res://Scripts/enemy_ai.gd")
	for i in range(3):
		var enemy := CharacterBody3D.new()
		enemy.name = "EnemySoldier_%02d" % i
		enemy.set_script(enemy_script)
		var hitbox := CollisionShape3D.new()
		var capsule := CapsuleShape3D.new()
		capsule.radius = 0.42
		capsule.height = 1.9
		hitbox.shape = capsule
		hitbox.position.y = 0.95
		enemy.add_child(hitbox)
		var visual := ENEMY_SOLDIER.instantiate()
		visual.scale = Vector3.ONE * 0.95
		enemy.add_child(visual)
		enemy.position = Vector3(float(i - 1) * 10.0, 0.15, -48.0)
		add_child(enemy)

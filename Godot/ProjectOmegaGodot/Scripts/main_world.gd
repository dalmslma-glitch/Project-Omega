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

	_spawn_rural_damascus_settlement()
	_spawn_aleppo_old_city()
	_spawn_governorate_locations()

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
	mission_director.name = "SyriaMissionDirector"
	mission_director.set_script(load("res://Scripts/mission_director.gd"))
	add_child(mission_director)
	mission_director.call_deferred("setup", self)



func _spawn_aleppo_old_city() -> void:
	var street := MeshInstance3D.new()
	street.name = "AleppoOldMarketStreet"
	var street_mesh := PlaneMesh.new()
	street_mesh.size = Vector2(7.0, 92.0)
	street.mesh = street_mesh
	street.position = Vector3(-48, 0.03, -12)
	var street_material := StandardMaterial3D.new()
	street_material.albedo_color = Color(0.22, 0.20, 0.17)
	street_material.roughness = 1.0
	street.material_override = street_material
	add_child(street)

	var building_positions := [
		Vector3(-59, 2.4, -28), Vector3(-37, 2.4, -28),
		Vector3(-59, 2.4, -5), Vector3(-37, 2.4, -5),
		Vector3(-59, 2.4, 18), Vector3(-37, 2.4, 18)
	]
	for i in range(building_positions.size()):
		var building := StaticBody3D.new()
		building.name = "AleppoStoneBuilding_%02d" % i
		var shell := MeshInstance3D.new()
		var shell_mesh := BoxMesh.new()
		shell_mesh.size = Vector3(7.0, 4.8, 8.0)
		shell.mesh = shell_mesh
		var stone := StandardMaterial3D.new()
		stone.albedo_color = Color(0.52, 0.46, 0.36) if i % 2 == 0 else Color(0.43, 0.40, 0.34)
		stone.roughness = 0.98
		shell.material_override = stone
		building.add_child(shell)
		var collision := CollisionShape3D.new()
		var shape := BoxShape3D.new()
		shape.size = shell_mesh.size
		collision.shape = shape
		building.add_child(collision)
		building.position = building_positions[i]
		add_child(building)

	# Broken wall segments create a readable ruined-market silhouette.
	for i in range(4):
		var rubble_wall := MeshInstance3D.new()
		rubble_wall.name = "AleppoRubbleWall_%02d" % i
		var wall_mesh := BoxMesh.new()
		wall_mesh.size = Vector3(4.0, 1.2 + float(i % 2) * 0.8, 0.55)
		rubble_wall.mesh = wall_mesh
		rubble_wall.position = Vector3(-54 + float(i) * 4.0, 0.7, -43)
		var rubble_material := StandardMaterial3D.new()
		rubble_material.albedo_color = Color(0.38, 0.34, 0.29)
		rubble_material.roughness = 1.0
		rubble_wall.material_override = rubble_material
		add_child(rubble_wall)

	# Command-post mast at the second objective.
	var command_mast := MeshInstance3D.new()
	command_mast.name = "AleppoCommandMast"
	var mast_mesh := CylinderMesh.new()
	mast_mesh.top_radius = 0.07
	mast_mesh.bottom_radius = 0.13
	mast_mesh.height = 7.0
	command_mast.mesh = mast_mesh
	command_mast.position = Vector3(-64, 3.5, -36)
	var mast_material := StandardMaterial3D.new()
	mast_material.albedo_color = Color(0.18, 0.20, 0.18)
	command_mast.material_override = mast_material
	add_child(command_mast)

func _spawn_rural_damascus_settlement() -> void:
	var road := MeshInstance3D.new()
	road.name = "RuralReliefRoad"
	var road_mesh := PlaneMesh.new()
	road_mesh.size = Vector2(7.0, 92.0)
	road.mesh = road_mesh
	road.position = Vector3(32, 0.025, -13)
	var road_material := StandardMaterial3D.new()
	road_material.albedo_color = Color(0.16, 0.17, 0.16)
	road_material.roughness = 1.0
	road.material_override = road_material
	add_child(road)

	var house_positions := [
		Vector3(23, 2.0, -27), Vector3(42, 2.0, -25),
		Vector3(22, 2.0, -5), Vector3(43, 2.0, -3),
		Vector3(22, 2.0, 15), Vector3(43, 2.0, 17)
	]
	for i in range(house_positions.size()):
		var house := StaticBody3D.new()
		house.name = "RuralHouse_%02d" % i
		var house_mesh := MeshInstance3D.new()
		var house_box := BoxMesh.new()
		house_box.size = Vector3(7.0, 4.0, 7.0)
		house_mesh.mesh = house_box
		var house_material := StandardMaterial3D.new()
		house_material.albedo_color = Color(0.48, 0.40, 0.30) if i % 2 == 0 else Color(0.40, 0.39, 0.34)
		house_material.roughness = 0.98
		house_mesh.material_override = house_material
		house.add_child(house_mesh)
		var roof := MeshInstance3D.new()
		var roof_mesh := BoxMesh.new()
		roof_mesh.size = Vector3(7.5, 0.45, 7.5)
		roof.mesh = roof_mesh
		roof.position.y = 2.15
		roof.material_override = house_material
		house.add_child(roof)
		var house_collision := CollisionShape3D.new()
		var house_shape := BoxShape3D.new()
		house_shape.size = house_box.size
		house_collision.shape = house_shape
		house.add_child(house_collision)
		house.position = house_positions[i]
		add_child(house)

	# A simple 3D radio mast marks the second objective on the ridge.
	var hill := MeshInstance3D.new()
	hill.name = "RadioRidge"
	var hill_mesh := SphereMesh.new()
	hill_mesh.radius = 1.0
	hill_mesh.height = 2.0
	hill.mesh = hill_mesh
	hill.scale = Vector3(11, 3.0, 8)
	hill.position = Vector3(48, 1.0, -36)
	var hill_material := StandardMaterial3D.new()
	hill_material.albedo_color = Color(0.30, 0.34, 0.25)
	hill_material.roughness = 1.0
	hill.material_override = hill_material
	add_child(hill)

	var mast := MeshInstance3D.new()
	mast.name = "RadioMast"
	var mast_mesh := CylinderMesh.new()
	mast_mesh.top_radius = 0.08
	mast_mesh.bottom_radius = 0.16
	mast_mesh.height = 8.0
	mast.mesh = mast_mesh
	mast.position = Vector3(48, 5.0, -36)
	var mast_material := StandardMaterial3D.new()
	mast_material.albedo_color = Color(0.20, 0.22, 0.20)
	mast.material_override = mast_material
	add_child(mast)

	# Low-detail convoy vehicle blockout, kept lightweight for Android.
	_create_convoy_vehicle(Vector3(29, 0.0, -18), "ReliefTruck")
	_create_convoy_vehicle(Vector3(35, 0.0, -22), "EscortTruck")


func _create_convoy_vehicle(vehicle_position: Vector3, vehicle_name: String) -> void:
	var vehicle := Node3D.new()
	vehicle.name = vehicle_name
	var chassis := MeshInstance3D.new()
	var chassis_mesh := BoxMesh.new()
	chassis_mesh.size = Vector3(2.4, 1.0, 4.4)
	chassis.mesh = chassis_mesh
	chassis.position.y = 1.0
	var paint := StandardMaterial3D.new()
	paint.albedo_color = Color(0.42, 0.40, 0.30)
	paint.roughness = 0.85
	chassis.material_override = paint
	vehicle.add_child(chassis)
	var cabin := MeshInstance3D.new()
	var cabin_mesh := BoxMesh.new()
	cabin_mesh.size = Vector3(2.2, 1.1, 1.8)
	cabin.mesh = cabin_mesh
	cabin.position = Vector3(0, 2.0, 1.0)
	cabin.material_override = paint
	vehicle.add_child(cabin)
	for x in [-1.15, 1.15]:
		for z in [-1.35, 1.35]:
			var wheel := MeshInstance3D.new()
			var wheel_mesh := CylinderMesh.new()
			wheel_mesh.top_radius = 0.42
			wheel_mesh.bottom_radius = 0.42
			wheel_mesh.height = 0.28
			wheel.mesh = wheel_mesh
			wheel.rotation_degrees.z = 90
			wheel.position = Vector3(x, 0.55, z)
			var rubber := StandardMaterial3D.new()
			rubber.albedo_color = Color(0.06, 0.06, 0.055)
			rubber.roughness = 1.0
			wheel.material_override = rubber
			vehicle.add_child(wheel)
	vehicle.position = vehicle_position
	add_child(vehicle)



func _spawn_governorate_locations() -> void:
	var locations := [
		{"id": "SYR_HOMS", "center": Vector3(-90, 0, -90), "landmark": "HomsClinicMarker", "color": Color(0.52, 0.43, 0.34)},
		{"id": "SYR_HAMA", "center": Vector3(-30, 0, -90), "landmark": "HamaWaterTower", "color": Color(0.45, 0.49, 0.37)},
		{"id": "SYR_LATakia", "center": Vector3(30, 0, -90), "landmark": "LatakiaBeacon", "color": Color(0.25, 0.42, 0.49)},
		{"id": "SYR_TARTUS", "center": Vector3(90, 0, -90), "landmark": "TartusHarborTower", "color": Color(0.3, 0.43, 0.49)},
		{"id": "SYR_IDLIB", "center": Vector3(-90, 0, 90), "landmark": "IdlibOrchardSilo", "color": Color(0.4, 0.48, 0.31)},
		{"id": "SYR_DEIR_EZ_ZOR", "center": Vector3(-30, 0, 90), "landmark": "EuphratesCrossingBeacon", "color": Color(0.48, 0.39, 0.27)},
		{"id": "SYR_RAQAA", "center": Vector3(30, 0, 90), "landmark": "RaqqaWaterSilo", "color": Color(0.45, 0.42, 0.31)},
		{"id": "SYR_HASAKAH", "center": Vector3(90, 0, 90), "landmark": "HasakahFieldTower", "color": Color(0.43, 0.48, 0.34)},
		{"id": "SYR_DARAA", "center": Vector3(-90, 0, 0), "landmark": "DaraaClinicBeacon", "color": Color(0.49, 0.42, 0.34)},
		{"id": "SYR_SUWAYDA", "center": Vector3(30, 0, 0), "landmark": "SuwaydaMountainRelay", "color": Color(0.42, 0.39, 0.34)},
		{"id": "SYR_QUNEITRA", "center": Vector3(90, 0, 0), "landmark": "QuneitraObservationPost", "color": Color(0.39, 0.45, 0.35)}
	]
	for region in locations:
		var center: Vector3 = region["center"]
		var road := MeshInstance3D.new()
		road.name = str(region["id"]) + "_Road"
		var road_mesh := PlaneMesh.new()
		road_mesh.size = Vector2(7.0, 54.0)
		road.mesh = road_mesh
		road.position = center + Vector3(0, 0.025, -4)
		var road_material := StandardMaterial3D.new()
		road_material.albedo_color = Color(0.17, 0.18, 0.17)
		road_material.roughness = 1.0
		road.material_override = road_material
		add_child(road)

		for i in range(4):
			var building := StaticBody3D.new()
			building.name = str(region["id"]) + "_Building_%02d" % i
			var shell := MeshInstance3D.new()
			var shell_mesh := BoxMesh.new()
			shell_mesh.size = Vector3(7.0, 5.0 + float(i % 2), 8.0)
			shell.mesh = shell_mesh
			var wall_material := StandardMaterial3D.new()
			wall_material.albedo_color = region["color"]
			wall_material.roughness = 0.96
			shell.material_override = wall_material
			building.add_child(shell)
			var collision := CollisionShape3D.new()
			var shape := BoxShape3D.new()
			shape.size = shell_mesh.size
			collision.shape = shape
			building.add_child(collision)
			var offset_x := -11.0 if i % 2 == 0 else 11.0
			var offset_z := -18.0 if i < 2 else 10.0
			building.position = center + Vector3(offset_x, shell_mesh.size.y * 0.5, offset_z)
			add_child(building)

		var landmark := MeshInstance3D.new()
		landmark.name = str(region["landmark"])
		var landmark_mesh := CylinderMesh.new()
		landmark_mesh.top_radius = 0.35
		landmark_mesh.bottom_radius = 0.8
		landmark_mesh.height = 7.0
		landmark.mesh = landmark_mesh
		landmark.position = center + Vector3(0, 3.5, -30)
		var landmark_material := StandardMaterial3D.new()
		landmark_material.albedo_color = region["color"]
		landmark_material.emission_enabled = true
		landmark_material.emission = region["color"]
		landmark_material.emission_energy_multiplier = 0.25
		landmark.material_override = landmark_material
		add_child(landmark)

		var sign := Label3D.new()
		sign.name = str(region["id"]) + "_RegionSign"
		sign.text = str(region["id"]).replace("SYR_", "").replace("_", " ")
		sign.position = center + Vector3(0, 5.5, -30)
		sign.billboard = BaseMaterial3D.BILLBOARD_ENABLED
		sign.font_size = 32
		add_child(sign)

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

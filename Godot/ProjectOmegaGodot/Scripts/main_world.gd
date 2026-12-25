extends Node3D

const SOLDIER = preload("res://Assets/infantry-soldier.glb")
const ENEMY_SOLDIER = preload("res://Assets/desert-soldier.glb")
const SQUAD_PARTNER = preload("res://Assets/field-officer.glb")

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

	# Arabic OMEGA commander voice sample: plays once when the mission world starts.
	var commander_voice := AudioStreamPlayer.new()
	commander_voice.name = "OmegaCommanderArabicVoice"
	commander_voice.stream = load("res://Audio/omega_commander_ar.mp3")
	commander_voice.volume_db = -3.0
	add_child(commander_voice)
	var radio_voice := AudioStreamPlayer.new()
	radio_voice.name = "OmegaRadioOperationsArabicVoice"
	radio_voice.stream = load("res://Audio/omega_radio_ops_ar.mp3")
	radio_voice.volume_db = -2.0
	add_child(radio_voice)
	commander_voice.finished.connect(radio_voice.play)
	commander_voice.play()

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
		building.name = "DamascusBlockBuilding_%02d" % i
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
	_build_city_detail_pass()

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
	_add_squad_nameplate(player, "الصقر", "قائد الفريق", Color(0.96, 0.78, 0.34))
	player.set("model_root", visual)
	add_child(player)
	player.position = Vector3(0, 0.15, 8)
	_spawn_training_targets()
	_spawn_enemies()
	_spawn_squad_companion(player)
	var mission_director := Node.new()
	mission_director.name = "SyriaMissionDirector"
	mission_director.set_script(load("res://Scripts/mission_director.gd"))
	add_child(mission_director)
	mission_director.call_deferred("setup", self)
	var lobby := CanvasLayer.new()
	lobby.set_script(load("res://Scripts/pre_match_lobby.gd"))
	add_child(lobby)


func _spawn_squad_companion(player: CharacterBody3D) -> void:
	var companion := CharacterBody3D.new()
	companion.name = "SquadPartnerAvatar"
	companion.set_script(load("res://Scripts/squad_companion.gd"))
	var hitbox := CollisionShape3D.new()
	var capsule := CapsuleShape3D.new()
	capsule.radius = 0.40
	capsule.height = 1.85
	hitbox.shape = capsule
	hitbox.position.y = 0.92
	companion.add_child(hitbox)
	var visual := Node3D.new()
	visual.name = "SquadPartnerVisual"
	var model := SQUAD_PARTNER.instantiate()
	model.scale = Vector3.ONE * 0.96
	visual.add_child(model)
	companion.add_child(visual)
	_add_squad_nameplate(companion, "البرق", "مساعد القائد", Color(0.48, 0.82, 0.96))
	companion.set("visual_root", visual)
	companion.set("follow_target", player)
	companion.position = player.position + Vector3(1.25, 0.15, 2.0)
	add_child(companion)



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
	_create_drivable_tank(Vector3(43, 0.0, -18))
	_create_drivable_helicopter(Vector3(53, 0.0, -24))


func _create_drivable_helicopter(helicopter_position: Vector3) -> void:
	var helicopter := CharacterBody3D.new()
	helicopter.name = "OmegaAttackHelicopter"
	helicopter.add_to_group("drivable_vehicles")
	helicopter.set_meta("is_helicopter", true)
	helicopter.collision_layer = 1
	helicopter.collision_mask = 1
	var collision := CollisionShape3D.new()
	var collision_shape := BoxShape3D.new()
	collision_shape.size = Vector3(3.2, 2.1, 7.2)
	collision.shape = collision_shape
	collision.position.y = 1.15
	helicopter.add_child(collision)
	var visual := Node3D.new()
	visual.name = "HelicopterVisual"
	helicopter.add_child(visual)
	var armor := StandardMaterial3D.new()
	armor.albedo_color = Color(0.20, 0.25, 0.20)
	armor.metallic = 0.42
	armor.roughness = 0.68
	var glass := StandardMaterial3D.new()
	glass.albedo_color = Color(0.08, 0.20, 0.25, 0.78)
	glass.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
	glass.metallic = 0.28
	glass.roughness = 0.18
	var dark := StandardMaterial3D.new()
	dark.albedo_color = Color(0.055, 0.065, 0.06)
	dark.metallic = 0.3
	var cabin := MeshInstance3D.new()
	cabin.name = "ArmoredFuselage"
	var cabin_mesh := SphereMesh.new()
	cabin_mesh.radius = 1.0
	cabin_mesh.height = 2.15
	cabin.mesh = cabin_mesh
	cabin.scale = Vector3(1.15, 0.82, 2.45)
	cabin.position.y = 1.25
	cabin.material_override = armor
	visual.add_child(cabin)
	var cockpit := MeshInstance3D.new()
	cockpit.name = "CockpitGlass"
	var cockpit_mesh := SphereMesh.new()
	cockpit_mesh.radius = 0.78
	cockpit_mesh.height = 1.45
	cockpit.mesh = cockpit_mesh
	cockpit.scale = Vector3(1.12, 0.72, 1.05)
	cockpit.position = Vector3(0, 1.48, -1.42)
	cockpit.material_override = glass
	visual.add_child(cockpit)
	var tail := MeshInstance3D.new()
	var tail_mesh := CylinderMesh.new()
	tail_mesh.top_radius = 0.16
	tail_mesh.bottom_radius = 0.27
	tail_mesh.height = 4.0
	tail.mesh = tail_mesh
	tail.rotation_degrees.x = 90
	tail.position = Vector3(0, 1.35, 3.05)
	tail.material_override = armor
	visual.add_child(tail)
	var tail_fin := MeshInstance3D.new()
	var fin_mesh := BoxMesh.new()
	fin_mesh.size = Vector3(0.12, 1.25, 0.72)
	tail_fin.mesh = fin_mesh
	tail_fin.position = Vector3(0, 1.65, 4.72)
	tail_fin.material_override = armor
	visual.add_child(tail_fin)
	var main_rotor := Node3D.new()
	main_rotor.name = "MainRotorPivot"
	main_rotor.position = Vector3(0, 2.48, 0.0)
	visual.add_child(main_rotor)
	for blade_index in range(4):
		var blade := MeshInstance3D.new()
		var blade_mesh := BoxMesh.new()
		blade_mesh.size = Vector3(0.28, 0.055, 5.4)
		blade.mesh = blade_mesh
		blade.rotation.y = TAU * float(blade_index) / 4.0
		blade.material_override = dark
		main_rotor.add_child(blade)
	var rotor_hub := MeshInstance3D.new()
	var hub_mesh := CylinderMesh.new()
	hub_mesh.top_radius = 0.22
	hub_mesh.bottom_radius = 0.28
	hub_mesh.height = 0.32
	rotor_hub.mesh = hub_mesh
	rotor_hub.material_override = dark
	main_rotor.add_child(rotor_hub)
	var tail_rotor := Node3D.new()
	tail_rotor.name = "TailRotorPivot"
	tail_rotor.position = Vector3(0.0, 1.72, 4.8)
	visual.add_child(tail_rotor)
	for blade_index in range(4):
		var blade := MeshInstance3D.new()
		var blade_mesh := BoxMesh.new()
		blade_mesh.size = Vector3(0.12, 1.45, 0.09)
		blade.mesh = blade_mesh
		blade.rotation.z = TAU * float(blade_index) / 4.0
		blade.material_override = dark
		tail_rotor.add_child(blade)
	for side in [-1.0, 1.0]:
		var skid := MeshInstance3D.new()
		var skid_mesh := CylinderMesh.new()
		skid_mesh.top_radius = 0.075
		skid_mesh.bottom_radius = 0.075
		skid_mesh.height = 5.0
		skid.mesh = skid_mesh
		skid.rotation_degrees.x = 90
		skid.position = Vector3(side * 1.15, 0.28, 0.25)
		skid.material_override = dark
		visual.add_child(skid)
		var strut := MeshInstance3D.new()
		var strut_mesh := CylinderMesh.new()
		strut_mesh.top_radius = 0.055
		strut_mesh.bottom_radius = 0.055
		strut_mesh.height = 1.0
		strut.mesh = strut_mesh
		strut.position = Vector3(side * 0.82, 0.55, 0.15)
		strut.material_override = dark
		visual.add_child(strut)
	for side in [-1.0, 1.0]:
		var rocket_pod := MeshInstance3D.new()
		rocket_pod.name = "HelicopterRocketPod"
		var pod_mesh := CylinderMesh.new()
		pod_mesh.top_radius = 0.18
		pod_mesh.bottom_radius = 0.22
		pod_mesh.height = 2.0
		rocket_pod.mesh = pod_mesh
		rocket_pod.rotation_degrees.x = 90
		rocket_pod.position = Vector3(side * 1.22, 0.78, -1.0)
		rocket_pod.material_override = dark
		visual.add_child(rocket_pod)
	var beacon := MeshInstance3D.new()
	var beacon_mesh := SphereMesh.new()
	beacon_mesh.radius = 0.12
	beacon.mesh = beacon_mesh
	beacon.position = Vector3(0, 2.72, 0.0)
	var beacon_material := StandardMaterial3D.new()
	beacon_material.albedo_color = Color(0.95, 0.25, 0.12)
	beacon_material.emission_enabled = true
	beacon_material.emission = Color(0.95, 0.12, 0.06)
	beacon.material_override = beacon_material
	visual.add_child(beacon)
	helicopter.position = helicopter_position
	add_child(helicopter)


func _create_drivable_tank(tank_position: Vector3) -> void:
	var tank := CharacterBody3D.new()
	tank.name = "OmegaBattleTank"
	tank.add_to_group("drivable_vehicles")
	tank.set_meta("is_tank", true)
	tank.collision_layer = 1
	tank.collision_mask = 1
	var hull_collision := CollisionShape3D.new()
	var hull_shape := BoxShape3D.new()
	hull_shape.size = Vector3(3.1, 1.55, 5.0)
	hull_collision.shape = hull_shape
	hull_collision.position.y = 1.0
	tank.add_child(hull_collision)
	var armor := StandardMaterial3D.new()
	armor.albedo_color = Color(0.22, 0.27, 0.21)
	armor.metallic = 0.48
	armor.roughness = 0.72
	var dark_track := StandardMaterial3D.new()
	dark_track.albedo_color = Color(0.075, 0.085, 0.075)
	dark_track.metallic = 0.32
	dark_track.roughness = 0.92
	var hull := MeshInstance3D.new()
	hull.name = "TankArmoredHull"
	var hull_mesh := BoxMesh.new()
	hull_mesh.size = Vector3(3.0, 1.05, 4.8)
	hull.mesh = hull_mesh
	hull.position.y = 1.0
	hull.material_override = armor
	tank.add_child(hull)
	var upper := MeshInstance3D.new()
	upper.name = "TankUpperArmor"
	var upper_mesh := BoxMesh.new()
	upper_mesh.size = Vector3(2.65, 0.55, 3.0)
	upper.mesh = upper_mesh
	upper.position = Vector3(0, 1.72, 0.15)
	upper.material_override = armor
	tank.add_child(upper)
	for side in [-1.0, 1.0]:
		var track := MeshInstance3D.new()
		track.name = "TankTrack"
		var track_mesh := BoxMesh.new()
		track_mesh.size = Vector3(0.48, 1.05, 4.9)
		track.mesh = track_mesh
		track.position = Vector3(side * 1.62, 0.72, 0)
		track.material_override = dark_track
		tank.add_child(track)
		for wheel_index in range(5):
			var road_wheel := MeshInstance3D.new()
			road_wheel.name = "TankRoadWheel_%s_%d" % [str(side), wheel_index]
			road_wheel.add_to_group("vehicle_wheels")
			var wheel_mesh := CylinderMesh.new()
			wheel_mesh.top_radius = 0.37
			wheel_mesh.bottom_radius = 0.37
			wheel_mesh.height = 0.22
			road_wheel.mesh = wheel_mesh
			road_wheel.rotation_degrees.z = 90
			road_wheel.position = Vector3(side * 1.72, 0.58, -1.75 + float(wheel_index) * 0.88)
			road_wheel.material_override = dark_track
			tank.add_child(road_wheel)
	var turret := Node3D.new()
	turret.name = "TankTurretPivot"
	turret.position = Vector3(0, 2.0, -0.1)
	tank.add_child(turret)
	var turret_mesh := MeshInstance3D.new()
	var turret_shape := BoxMesh.new()
	turret_shape.size = Vector3(1.95, 0.72, 1.85)
	turret_mesh.mesh = turret_shape
	turret_mesh.material_override = armor
	turret.add_child(turret_mesh)
	var cannon := MeshInstance3D.new()
	cannon.name = "TankMainCannon"
	var cannon_mesh := CylinderMesh.new()
	cannon_mesh.top_radius = 0.105
	cannon_mesh.bottom_radius = 0.15
	cannon_mesh.height = 3.1
	cannon.mesh = cannon_mesh
	cannon.rotation_degrees.x = 90
	cannon.position = Vector3(0, 0.02, -2.0)
	cannon.material_override = dark_track
	turret.add_child(cannon)
	var muzzle := MeshInstance3D.new()
	var muzzle_mesh := CylinderMesh.new()
	muzzle_mesh.top_radius = 0.17
	muzzle_mesh.bottom_radius = 0.17
	muzzle_mesh.height = 0.22
	muzzle.mesh = muzzle_mesh
	muzzle.rotation_degrees.x = 90
	muzzle.position = Vector3(0, 0.02, -3.55)
	muzzle.material_override = armor
	turret.add_child(muzzle)
	tank.position = tank_position
	add_child(tank)


func _create_convoy_vehicle(vehicle_position: Vector3, vehicle_name: String) -> void:
	var vehicle := CharacterBody3D.new()
	vehicle.name = vehicle_name
	vehicle.add_to_group("drivable_vehicles")
	vehicle.collision_layer = 1
	vehicle.collision_mask = 1
	var body_collision := CollisionShape3D.new()
	var body_shape := BoxShape3D.new()
	body_shape.size = Vector3(2.25, 1.75, 4.1)
	body_collision.shape = body_shape
	body_collision.position.y = 1.0
	vehicle.add_child(body_collision)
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
			wheel.add_to_group("vehicle_wheels")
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
		var arabic_region_names := {
			"SYR_HOMS": "حمص", "SYR_HAMA": "حماة", "SYR_LATakia": "اللاذقية",
			"SYR_TARTUS": "طرطوس", "SYR_IDLIB": "إدلب", "SYR_DEIR_EZ_ZOR": "دير الزور",
			"SYR_RAQAA": "الرقة", "SYR_HASAKAH": "الحسكة", "SYR_DARAA": "درعا",
			"SYR_SUWAYDA": "السويداء", "SYR_QUNEITRA": "القنيطرة"
		}
		sign.text = arabic_region_names.get(str(region["id"]), "سورية")
		sign.position = center + Vector3(0, 5.5, -30)
		sign.billboard = BaseMaterial3D.BILLBOARD_ENABLED
		sign.font_size = 32
		add_child(sign)


func _detail_box(parent: Node3D, node_name: String, size: Vector3, local_position: Vector3, color: Color) -> MeshInstance3D:
	var part := MeshInstance3D.new()
	part.name = node_name
	var shape := BoxMesh.new()
	shape.size = size
	part.mesh = shape
	part.position = local_position
	var material := StandardMaterial3D.new()
	material.albedo_color = color
	material.roughness = 0.88
	part.material_override = material
	parent.add_child(part)
	return part


func _build_city_detail_pass() -> void:
	# Procedural facade pass: window recesses, frames, doors, roof parapets and rooftop equipment.
	var facade_material := Color(0.10, 0.17, 0.20)
	var frame_material := Color(0.62, 0.57, 0.46)
	var door_material := Color(0.22, 0.16, 0.11)
	var buildings := 0
	for child in get_children():
		if not (child is StaticBody3D):
			continue
		var building_name := str(child.name)
		if not (building_name.contains("Building") or building_name.contains("House")):
			continue
		var shell: MeshInstance3D = null
		for part in child.get_children():
			if part is MeshInstance3D and part.mesh is BoxMesh:
				shell = part
				break
		if shell == null:
			continue
		var dimensions: Vector3 = (shell.mesh as BoxMesh).size
		var half_x := dimensions.x * 0.5
		var half_y := dimensions.y * 0.5
		var half_z := dimensions.z * 0.5
		var window_width := minf(1.15, dimensions.x * 0.19)
		var window_height := minf(1.05, dimensions.y * 0.24)
		for side in [-1.0, 1.0]:
			for row in range(2):
				var y := -half_y * 0.12 + float(row) * minf(1.8, dimensions.y * 0.34)
				for col in [-1.0, 1.0]:
					var x := col * half_x * 0.48
					_detail_box(child, "FacadeWindowGlass", Vector3(window_width, window_height, 0.09), Vector3(x, y, side * (half_z + 0.055)), facade_material)
					_detail_box(child, "FacadeWindowSill", Vector3(window_width + 0.18, 0.10, 0.16), Vector3(x, y - window_height * 0.55, side * (half_z + 0.10)), frame_material)
		_detail_box(child, "FrontDoor", Vector3(minf(1.2, dimensions.x * 0.22), minf(2.0, dimensions.y * 0.48), 0.12), Vector3(0, -half_y + minf(1.0, dimensions.y * 0.24), half_z + 0.07), door_material)
		var parapet_height := 0.28
		_detail_box(child, "RoofParapetFront", Vector3(dimensions.x + 0.12, parapet_height, 0.18), Vector3(0, half_y + 0.10, half_z), frame_material)
		_detail_box(child, "RoofParapetBack", Vector3(dimensions.x + 0.12, parapet_height, 0.18), Vector3(0, half_y + 0.10, -half_z), frame_material)
		_detail_box(child, "RoofParapetLeft", Vector3(0.18, parapet_height, dimensions.z), Vector3(-half_x, half_y + 0.10, 0), frame_material)
		_detail_box(child, "RoofParapetRight", Vector3(0.18, parapet_height, dimensions.z), Vector3(half_x, half_y + 0.10, 0), frame_material)
		if buildings % 3 == 0:
			var tank := MeshInstance3D.new()
			tank.name = "RooftopWaterTank"
			var tank_mesh := CylinderMesh.new()
			tank_mesh.top_radius = 0.48
			tank_mesh.bottom_radius = 0.48
			tank_mesh.height = 0.9
			tank.mesh = tank_mesh
			tank.position = Vector3(half_x * 0.48, half_y + 0.72, -half_z * 0.35)
			var tank_mat := StandardMaterial3D.new()
			tank_mat.albedo_color = Color(0.34, 0.39, 0.40)
			tank_mat.metallic = 0.38
			tank_mat.roughness = 0.5
			tank.material_override = tank_mat
			child.add_child(tank)
		buildings += 1

	# Street furniture and roadside greenery give each Syrian location a distinct urban rhythm.
	var centers := [
		Vector3(0, 0, -35), Vector3(32, 0, -13), Vector3(-48, 0, -12),
		Vector3(-90, 0, -90), Vector3(-30, 0, -90), Vector3(30, 0, -90),
		Vector3(90, 0, -90), Vector3(-90, 0, 90), Vector3(-30, 0, 90),
		Vector3(30, 0, 90), Vector3(90, 0, 90), Vector3(-90, 0, 0),
		Vector3(30, 0, 0), Vector3(90, 0, 0)
	]
	for center_index in range(centers.size()):
		var center: Vector3 = centers[center_index]
		for side in [-1.0, 1.0]:
			var lamp := Node3D.new()
			lamp.name = "StreetLamp_%02d_%s" % [center_index, str(side)]
			lamp.position = center + Vector3(side * 6.0, 0, -18.0)
			var pole := MeshInstance3D.new()
			var pole_mesh := CylinderMesh.new()
			pole_mesh.top_radius = 0.055
			pole_mesh.bottom_radius = 0.09
			pole_mesh.height = 5.2
			pole.mesh = pole_mesh
			pole.position.y = 2.6
			var metal := StandardMaterial3D.new()
			metal.albedo_color = Color(0.16, 0.18, 0.18)
			metal.metallic = 0.62
			pole.material_override = metal
			lamp.add_child(pole)
			var arm := MeshInstance3D.new()
			var arm_mesh := BoxMesh.new()
			arm_mesh.size = Vector3(0.9, 0.08, 0.08)
			arm.mesh = arm_mesh
			arm.position = Vector3(-0.38, 5.05, 0)
			arm.material_override = metal
			lamp.add_child(arm)
			var fixture := MeshInstance3D.new()
			var fixture_mesh := BoxMesh.new()
			fixture_mesh.size = Vector3(0.42, 0.16, 0.28)
			fixture.mesh = fixture_mesh
			fixture.position = Vector3(-0.78, 4.98, 0)
			var glow := StandardMaterial3D.new()
			glow.albedo_color = Color(0.82, 0.70, 0.42)
			glow.emission_enabled = true
			glow.emission = Color(0.82, 0.62, 0.30)
			glow.emission_energy_multiplier = 0.35
			fixture.material_override = glow
			lamp.add_child(fixture)
			add_child(lamp)
		for tree_index in range(3):
			var tree := Node3D.new()
			tree.name = "RoadsideTree_%02d_%02d" % [center_index, tree_index]
			tree.position = center + Vector3(-10.5 if tree_index % 2 == 0 else 10.5, 0, -8.0 + float(tree_index) * 12.0)
			var trunk := MeshInstance3D.new()
			var trunk_mesh := CylinderMesh.new()
			trunk_mesh.top_radius = 0.16
			trunk_mesh.bottom_radius = 0.22
			trunk_mesh.height = 1.8
			trunk.mesh = trunk_mesh
			trunk.position.y = 0.9
			var bark := StandardMaterial3D.new()
			bark.albedo_color = Color(0.25, 0.18, 0.12)
			trunk.material_override = bark
			tree.add_child(trunk)
			var crown := MeshInstance3D.new()
			var crown_mesh := SphereMesh.new()
			crown_mesh.radius = 1.05
			crown_mesh.height = 2.0
			crown.mesh = crown_mesh
			crown.position.y = 2.15
			var leaves := StandardMaterial3D.new()
			leaves.albedo_color = Color(0.16, 0.27, 0.16) if center_index % 2 == 0 else Color(0.25, 0.31, 0.18)
			leaves.roughness = 1.0
			crown.material_override = leaves
			tree.add_child(crown)
			add_child(tree)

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
		enemy.add_to_group("enemies")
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


func _add_squad_nameplate(member: Node3D, member_name: String, member_role: String, accent: Color) -> void:
	member.add_to_group("omega_squad")
	member.set_meta("squad_name", member_name)
	member.set_meta("squad_role", member_role)
	var plate := Label3D.new()
	plate.name = "SquadNameplate"
	plate.text = member_name + "  •  " + member_role
	plate.position = Vector3(0.0, 2.65, 0.0)
	plate.billboard = BaseMaterial3D.BILLBOARD_ENABLED
	plate.font_size = 48
	plate.pixel_size = 0.004
	plate.outline_size = 8
	plate.modulate = accent
	plate.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	member.add_child(plate)

# Run with Blender 3.6+ / 4.x in a clean scene.
# Converts the existing MRAP GLB into one weighted skeletal FBX for Chaos wheel bones.
# It deliberately stops if the source does not contain four separately named wheel meshes.
import bpy
import os
from mathutils import Vector

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
SOURCE = os.path.join(ROOT, "Godot", "ProjectOmegaGodot", "Assets", "mrap-4x4.glb")
OUTPUT = os.path.join(ROOT, "AssetsSource", "Vehicles", "omega_mrap_4x4", "OmegaMRAP4x4_Chaos_Skeletal.fbx")
WHEEL_NAMES = {
    "Wheel_FL": "wheel_fl",
    "Wheel_FR": "wheel_fr",
    "Wheel_BL": "wheel_rl",
    "Wheel_BR": "wheel_rr",
}


def fail(message):
    raise RuntimeError("OMEGA MRAP RIG: " + message)


def normalized(name):
    return name.split(".")[0].casefold()


def main():
    if not os.path.isfile(SOURCE):
        fail("source GLB not found: " + SOURCE)

    # Use a dedicated empty scene so this conversion cannot alter a user's existing work.
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.object.delete(use_global=False)

    bpy.ops.import_scene.gltf(filepath=SOURCE)
    meshes = [obj for obj in bpy.context.scene.objects if obj.type == "MESH"]
    if not meshes:
        fail("GLB imported without mesh objects")

    by_name = {normalized(obj.name): obj for obj in meshes}
    wheels = {}
    missing = []
    for source_name, bone_name in WHEEL_NAMES.items():
        obj = by_name.get(source_name.casefold())
        if obj is None:
            missing.append(source_name)
        else:
            wheels[bone_name] = obj

    if missing:
        names = ", ".join(sorted(obj.name for obj in meshes))
        fail("separate wheel mesh nodes are missing: " + ", ".join(missing)
             + ". Imported mesh objects: " + names
             + ". Do not auto-slice the merged body; inspect and split the wheels first.")

    wheel_centers = {bone: obj.matrix_world.translation.copy() for bone, obj in wheels.items()}
    all_corners = [obj.matrix_world @ Vector(corner) for obj in meshes for corner in obj.bound_box]
    bounds_min = Vector((min(v.x for v in all_corners), min(v.y for v in all_corners), min(v.z for v in all_corners)))
    bounds_max = Vector((max(v.x for v in all_corners), max(v.y for v in all_corners), max(v.z for v in all_corners)))
    root_center = (bounds_min + bounds_max) * 0.5

    # GLB wheel nodes may instance one shared mesh datablock. Make each object
    # single-user before applying its distinct node transform; otherwise Blender
    # refuses transform_apply on multi-user mesh data.
    for obj in meshes:
        if obj.data.users > 1:
            obj.data = obj.data.copy()

    # Weight each rigid source part to its corresponding wheel bone or the chassis root.
    for obj in meshes:
        bone_name = next((bone for bone, wheel_obj in wheels.items() if wheel_obj == obj), "root")
        group = obj.vertex_groups.new(name=bone_name)
        if obj.data.vertices:
            group.add([vertex.index for vertex in obj.data.vertices], 1.0, "REPLACE")
        bpy.context.view_layer.objects.active = obj
        obj.select_set(True)
        bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
        obj.select_set(False)

    bpy.ops.object.select_all(action="DESELECT")
    for obj in meshes:
        obj.select_set(True)
    body = meshes[0]
    bpy.context.view_layer.objects.active = body
    bpy.ops.object.join()
    body = bpy.context.object
    body.name = "SK_OmegaMRAP4x4_Chaos"

    arm_data = bpy.data.armatures.new("SKEL_OmegaMRAP4x4")
    arm = bpy.data.objects.new("SKEL_OmegaMRAP4x4", arm_data)
    bpy.context.collection.objects.link(arm)
    bpy.context.view_layer.objects.active = arm
    arm.select_set(True)
    bpy.ops.object.mode_set(mode="EDIT")

    root = arm_data.edit_bones.new("root")
    root.head = root_center
    root.tail = root_center + Vector((0.0, 0.0, 30.0))

    for bone_name, center in wheel_centers.items():
        bone = arm_data.edit_bones.new(bone_name)
        bone.head = center
        # GLB source places left/right wheels on +/-X; Blender glTF import keeps
        # that lateral axle direction on X while converting the up axis to Z.
        bone.tail = center + Vector((20.0, 0.0, 0.0))
        bone.parent = root

    bpy.ops.object.mode_set(mode="OBJECT")
    modifier = body.modifiers.new(name="OmegaChaosArmature", type="ARMATURE")
    modifier.object = arm
    body.parent = arm

    bpy.ops.object.select_all(action="DESELECT")
    arm.select_set(True)
    body.select_set(True)
    bpy.context.view_layer.objects.active = arm

    os.makedirs(os.path.dirname(OUTPUT), exist_ok=True)
    bpy.ops.export_scene.fbx(
        filepath=OUTPUT,
        use_selection=True,
        object_types={"ARMATURE", "MESH"},
        add_leaf_bones=False,
        bake_anim=False,
        apply_scale_options="FBX_SCALE_ALL",
        path_mode="COPY",
    )

    print("PASS: exported weighted MRAP skeletal FBX:", OUTPUT)
    print("Wheel bones:", ", ".join(sorted(wheels)))
    print("Bounds (source units):", tuple(bounds_min), tuple(bounds_max))
    print("NEXT: import as Skeletal Mesh in Unreal; create/inspect Physics Asset and Wheel Controller Anim Blueprint.")
    print("LIMIT: rigid object-to-bone weighting only; inspect wheel pivots, axle orientation, collision and suspension in Blender/Unreal before use.")


if __name__ == "__main__":
    main()

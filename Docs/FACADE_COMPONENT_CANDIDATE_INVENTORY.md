# Facade component candidate inventory

Run:

```bash
python3 Tools/World/ExtractFacadeComponentCandidates.py --output /tmp/omega_facade_components.json
```

The tool inventories individual near-vertical OBJ faces assigned to the Glass, Wood,
or Metal materials. It records source line, face orientation, plane offset, projected
bounds, and whether the face is a four-corner quad. This gives reviewers traceable
source geometry for the four current procedural building meshes.

Interpretation limits:

- A Glass face is evidence of a glazing component, not proof of a hole in the wall.
- A Wood face is not automatically a door.
- A Metal face is not automatically a window/door frame.
- Separate faces may overlap or be duplicated on layered geometry.
- No collision, traversal, room connectivity, or Unreal import is tested.
- Automatic opening detection and automatic door/window placement remain disabled.

Use this inventory together with the facade surface survey and a mesh viewer/Unreal
visual inspection before authoring final facade assemblies.

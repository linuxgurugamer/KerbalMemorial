# Memorial wall model source

The original wall model, anchor coordinates, OBJ/MTL and generator are retained here. The installed model and both textures are in `../../GameData/KerbalMemorial/Parts/MemorialWall/ThreeRows/`. The generator uses Python, Pillow and NumPy, and writes assets into `Package/` beside the script. The generated part config now includes `ModuleMemorialWall`; build the Kerbal Memorial plugin before using the part. The native binary layout was referenced from https://github.com/taniwha/io_object_mu/blob/master/mu.py. The model generator is independently implemented. The model is Y-up with its front at local -Z in KSP; the OBJ is +Z front. See `PlaqueTransforms.json` for exact usable slot sizes.

## Curved outdoor model
Run `python make_curved_wall.py` with NumPy to regenerate `modelCurved.mu`, `MemorialWallCurved.obj` and `CurvedPlaqueTransforms.json`. The six planar sections follow a shallow concave profile, with individual anchors and 18 segmented box colliders. Both models share the installed texture atlases. The generator does not modify the original flat model or textures.

Run `python make_curved_wall.py --shallow` to generate `modelShallowCurved.mu`, `MemorialWallShallowCurved.obj` and `ShallowCurvedPlaqueTransforms.json` with half the depth of the original curve. The original curved files are not overwritten.

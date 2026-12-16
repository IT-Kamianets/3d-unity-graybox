# 3d-unity-graybox

Building a game's first playable from Unity primitives, on the IT Kamianets 3D Engine.

## Install

In Unity open Window > Package Manager > + > Add package from git URL and enter the URL with the version tag:

```text
https://github.com/IT-Kamianets/3d-unity-graybox.git#v<version>
```

or add it to `Packages/manifest.json` of the game (pin a tag, never a branch):

```json
{
  "dependencies": {
    "com.itkamianets.3d-unity-graybox": "https://github.com/IT-Kamianets/3d-unity-graybox.git#v0.2.0"
  }
}
```

The versions are the tags `v0.2.0`, `v0.3.0` and so on, listed on the [releases page](https://github.com/IT-Kamianets/3d-unity-graybox/releases) with their changelog. Unity needs 6000.6 or newer.

### Logic

- `AssetIdTag` (runtime) puts a stable id such as `monsters/goblin` or `props/chest` on anything that will later get a real model. Whatever shape draws it today, the id says what it is, so a model can replace the primitive without touching the gameplay.
- `GrayboxBuilder` (Editor) holds the three helpers every scene builder needs: `Prim` (a primitive in a place and size, with no collider unless asked), `Box` (a cube that keeps its collider, for floors and walls) and `Mat` (a plain URP Lit material of one colour, saved as an asset and updated on the next run).

- `GrayboxBuilder.Text` (Editor) puts a line of text in the world (a sign, a plaque) with the depth-tested `ITKP/WorldText` shader from this package, because the built-in font shader draws text through walls.

Scene builders written with these stay short and can be run again at any time to rebuild a level from scratch.

### Status

v0.1.1: `AssetIdTag`, `GrayboxBuilder` (with world text). Used by every Temnorid game with a built scene.

### Roadmap

- A catalog that maps asset ids to model files, and a swapper that replaces tagged primitives with them (together with `3d-unity-assets`).

# AI.md: 3d-unity-graybox (for coding agents)

`com.itkamianets.3d-unity-graybox` is for building a game's first playable from Unity primitives: a stable
asset id on everything that will later get a real model, and Editor helpers that make primitives, plain
materials and world text, so scene builders stay short and can be run again to rebuild a level. Namespaces
`ITKamianets.Engine.Graybox` (Runtime) and `ITKamianets.Engine.Graybox.EditorTools` (Editor); assemblies
`ITKamianets.Engine.Graybox` and `ITKamianets.Engine.Graybox.Editor` (Editor only, no references). No
dependencies, no tests yet. Unity 6000.6. Version in `package.json`.

## Public API by file

| File | Public API |
| --- | --- |
| `Runtime/AssetIdTag.cs` | `sealed class AssetIdTag : MonoBehaviour` with one field, `Id` (`monsters/goblin`, `props/chest`): what the object stands for, whatever draws it today. |
| `Editor/GrayboxBuilder.cs` | static `GrayboxBuilder` (Editor only): `Prim(type, name, parent, position, scale, material, keepCollider = false)`, `Box(parent, name, position, scale, material)` (a cube that keeps its collider), `Mat(name, colour, directory = "Assets/Materials", smoothness = 0.12)` (URP Lit asset, created once, colour updated on rerun), `Text(parent, name, text, localPosition, rotation, size, colour, materialDirectory)` (a `TextMesh` sign), `WorldTextShader`, `WorldTextMaterial(font, directory)`, `EnsureFolder(directory)`; const `DefaultMaterialDirectory`. |
| `Runtime/Shaders/WorldText.shader` | `ITKP/WorldText`: depth-tested, alpha-blended text shader for `TextMesh` (the built-in font shader draws through walls). |
| `Runtime/*.asmdef`, `Editor/*.asmdef` | Runtime assembly, and the Editor-only assembly. |

## Usage rules

- Tag every primitive that stands for a real thing with `AssetIdTag` and a path-like id, so a model can replace
  it later without touching gameplay. Gameplay reads the id, never the primitive's shape.
- Scene builders call `Prim`, `Box`, `Mat` and `Text` from an Editor script and must be safe to run again:
  `Mat` updates the same asset by name, `EnsureFolder` creates every missing parent through the AssetDatabase.
- Use `Box` for floors and walls (collider kept); `Prim` removes the collider unless `keepCollider` is true.
- Get the world text shader through `GrayboxBuilder.WorldTextShader`, not by a hard-coded shader name.
- Keep it game-neutral: game or scene specifics belong in the game's own builder. This package depends on
  nothing; `Editor/` code must not leak into Runtime.

## Traps

- `GrayboxBuilder` is Editor code (`UnityEditor`): never call it at runtime or from a Runtime assembly.
- `Mat` uses the shader `Universal Render Pipeline/Lit`, so the project must use URP.
- `WorldTextMaterial` keeps one material per font and path (a font has its own atlas) in a static cache;
  `Text` uses the built-in font unless the mesh font is changed.
- Directory arguments are asset paths under `Assets/` (for example `Assets/Graybox/Materials`).
- Every visible file or folder in this package needs its `.meta` with a unique guid, committed. Create C# files
  in Unity (it writes the `.meta`), or copy the guid format by hand and check with
  `node .release/check-package.mjs`. Never rename a file without its `.meta`: references use the guid, and
  materials point at the shader file by guid.

## Verification honesty

CI does not run Unity (no license): C# and the shader are not compiled and no tests run there. CI checks the
changeset, `package.json`, the `.meta` pairs and the release step. Compile and test in Unity 6000.6 before
opening a pull request and say so in it.

## Releasing

Not by hand. Add `.changeset/<topic>.md`; the owner merges; the "chore(release): publish" pull request bumps
`package.json` and writes `CHANGELOG.md`; merging it creates the tag `v<version>` and a GitHub release.
See `AGENTS.md` and `CONTRIBUTING.md`.

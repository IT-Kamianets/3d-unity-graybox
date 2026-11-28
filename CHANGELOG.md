# Changelog

## 0.2.0

Fixes from the November 2026 code review:

- One world text material per font. Folders are created through the AssetDatabase, parents included.
- The world text shader is now `ITKP/WorldText` (`GrayboxBuilder.WorldTextShader`). Materials keep working: they point at the shader file, not its name.
- Engine dependencies are declared in `package.json`, so a registry resolves the whole tree.

## 0.1.0

- `AssetIdTag`, `GrayboxBuilder`.

## 0.1.1

- `GrayboxBuilder.Text` and the depth-tested `Temnorid/WorldText` shader, moved here from Escape, Detective and Master.

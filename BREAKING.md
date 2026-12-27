# Breaking changes

What games must change when they move to a new version of this package. Newest first. While the package is
`0.x`, a breaking change is a `minor` bump; list it here in the same pull request.

## 0.3.0

Needs Unity 6000.7 or newer. Upgrade the project first, or stay on the previous tag. No API was removed.

## 0.2.0

The world text shader is now `ITKP/WorldText` (it was `Temnorid/WorldText`). Materials made before keep working,
because they point at the shader file, not its name. Code that looked the shader up by name should use
`GrayboxBuilder.WorldTextShader`. Engine dependencies are now declared in `package.json`.

## 0.1.1

No breaking change. Adds `GrayboxBuilder.Text` and the world text shader.

## 0.1.0

First release; nothing to migrate.

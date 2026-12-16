# Changelog

All notable changes to this package are documented in this file. The entries after 0.2.0 are written by
[Changesets](https://github.com/changesets/changesets) when the release pull request is merged; do not edit
the new sections by hand. The format follows [Keep a Changelog](https://keepachangelog.com/en/1.0.0/) and
the package adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## 0.2.0

Fixes from the November 2026 code review:

- One world text material per font. Folders are created through the AssetDatabase, parents included.
- The world text shader is now `ITKP/WorldText` (`GrayboxBuilder.WorldTextShader`). Materials keep working: they point at the shader file, not its name.
- Engine dependencies are declared in `package.json`, so a registry resolves the whole tree.

## 0.1.1

- `GrayboxBuilder.Text` and the depth-tested `Temnorid/WorldText` shader, moved here from Escape, Detective and Master.

## 0.1.0

- `AssetIdTag`, `GrayboxBuilder`.

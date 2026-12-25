# Changelog

## [1.1.0] - 2026-12-25

### feat
- `LocalDataManager` is created as soon as the container is built (`NonLazy`) and implements `IDisposable`.
- The installer is marked `[Preserve]`.
- `Initialize` and `Dispose` write a log message.

### docs
- README describes the manager lifecycle.

## [1.0.2] - 2026-12-25

### Changed

- Relicensed from `GPL-3.0-or-later` to `MPL-2.0`.
- Publish to `https://upm.wtfgames.com.ua/`.

### docs
- README describes installation, usage and behaviour.

### ci
- Added the publish workflow, run on the GitHub release `published` event.

## [1.0.1] - 2023-08-31

### Changed

+ Updated `dependencies` and `publishConfig`;


## [1.0.0] - 2021-05-22

### Changed

+ Made `LocalDataManager` non `MonoBehaviour`;
+ Modified package dependencies;

### Removed

+ Removed unused Editor assembly;

## [0.0.1] - 2021-02-18
+ Created HephaestusCore Local Data as UnityPackage.

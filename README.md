# Hephaestus Local Data

Part of the Hephaestus Core framework. A small Zenject-bound service for saving and reading
local data, so gameplay code depends on `ILocalDataManager` instead of calling Unity's
`PlayerPrefs` directly.

## Dependencies

- Unity `2019.2` or newer.
- `com.svermeulen.extenject` `9.2.0-stcf3` (from OpenUPM).

## Installation

Add the scoped registries to `Packages/manifest.json`, then add the package:

```json
{
  "scopedRegistries": [
    {
      "name": "WTFGames",
      "url": "https://upm.wtfgames.com.ua/",
      "scopes": ["com.wtfgames.hephaestus"]
    },
    {
      "name": "package.openupm.com",
      "url": "https://package.openupm.com",
      "scopes": ["com.svermeulen.extenject"]
    }
  ],
  "dependencies": {
    "com.wtfgames.hephaestus.localdata": "1.0.2"
  }
}
```

If your code uses assembly definitions, reference `com.wtfgames.hephaestuslocaldata`.

Then install the manager in a Zenject installer, usually the project context one:

```csharp
public override void InstallBindings()
{
    HephaestusLocalDataManagerInstaller.Install(Container);
}
```

The installer binds a single `LocalDataManager` and creates it as soon as the container is built
(`NonLazy`), even if nothing has requested it yet. The installer is marked `[Preserve]`, so managed
code stripping doesn't remove it.

## Usage

```csharp
using HephaestusMobile.LocalData;
using Zenject;

public class PlayerWallet
{
    private const string CoinsKey = "wallet.coins";

    [Inject] private ILocalDataManager _localData;

    public int Coins => _localData.GetLocalDataInt(CoinsKey);

    public void Add(int amount)
    {
        _localData.SaveLocalDataInt(CoinsKey, Coins + amount);
    }
}
```

## API

| Type | Read | Write |
|---|---|---|
| `string` | `GetLocalData` | `SaveLocalData` |
| `int` | `GetLocalDataInt` | `SaveLocalDataInt` |
| `float` | `GetLocalDataFloat` | `SaveLocalDataFloat` |
| `bool` | `GetLocalDataBoolean` | `SaveLocalDataBoolean` |

`IsDataExists(key)` checks whether a key is stored, and `DeleteData(key)` removes it.

## Behaviour

- Data is stored in `PlayerPrefs`. It is not encrypted, so don't keep secrets in it, and don't
  trust values that the player must not be able to change.
- A missing key reads as `""`, `0`, `0f` or `false`. Use `IsDataExists` to tell it from a
  stored default.
- A `bool` is stored as the integer `1` or `0`.
- Every `Save...` call writes to disk with `PlayerPrefs.Save()`, so don't call it every frame.
- The optional `callback` of a `Save...` method runs synchronously, after the write.
- `DeleteData` does nothing when the key is missing.
- The manager logs `Initialize LocalDataManager` when Zenject initializes it and
  `Dispose LocalDataManager` when its container is disposed. Both messages also appear in release
  builds.

## License

Copyright (C) 2021-2026 Serhii Chechui (WTFGames).

Hephaestus Local Data is licensed under the [Mozilla Public License 2.0](https://mozilla.org/MPL/2.0/)
(`MPL-2.0`). See [LICENSE.md](LICENSE.md) for the full text.

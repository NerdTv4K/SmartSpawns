# Smart Spawns (Cities: Skylines)

Source code of **[Smart Spawns](https://steamcommunity.com/sharedfiles/filedetails/?id=3857041610)**, a Cities: Skylines mod by NerdTV4K.

> The code is published so you can see exactly what the mod does. See [LICENSE](LICENSE) – reading, building for yourself and reporting bugs is welcome; re-uploading the mod or reusing the code requires permission.

## What it does

In the game every new family starts at a road connection on the map edge and crosses the whole city to its home, on the same entry lanes as delivery trucks.

- **Hidden arrival** (`Przyjazd.cs`) – when a family that is moving in starts at an outside connection and its home is off screen, it simply lives there right away. If the home is on screen, the family starts from a nearby building (up to about 600 m) that is off screen. If nothing nearby is off screen, it lives in its home right away.
- **Separate lanes at the map edge** (`Wjazd.cs`) – on a road connection with at least two entry lanes, delivery trucks start on one half of them. People start on the pavement and their cars pull out from the side of the road; on roads without pavement they start on the other half of the lanes. Only the starting point changes, the route is still chosen by the game or TM:PE.
- **Options** (`Mod.cs`) – two switches, stored in the game's own settings file `NerdTVPrzyjazd.cgs`.
- **Languages** (`Tlumaczenia.cs`) – all 9 game languages, picked from the game's language setting.

Uses Harmony patches on `ResidentAI.SetSource / SetTarget / JoinTarget`, `OutsideConnectionAI.CalculateSpawnPosition` and `CitizenAI.StartPathFind`. Nothing is stored in the save. On an error the affected part turns itself off and logs it as `[Przyjazd]` in `output_log.txt`.

## Repository layout

| Folder | Contents |
|---|---|
| `mod/` | The mod itself |
| `shared/` | Code shared by all NerdTV mods (welcome window, options style) |

Comments and identifiers are mostly in Polish.

## Building

Requirements: .NET SDK (6 or newer) and Cities: Skylines.

```
dotnet build mod -c Release -p:SteamLibrary="D:\SteamLibrary\steamapps"
```

`SteamLibrary` defaults to `C:\Program Files (x86)\Steam\steamapps` (see `Directory.Build.props`). The built `Przyjazd.dll` (with `CitiesHarmony.API.dll`) goes to `wydanie/`: copy it into a folder in `%LOCALAPPDATA%\Colossal Order\Cities_Skylines\Addons\Mods\` to test locally (disable the Workshop version first).

## Reporting bugs

Open an issue here, comment on the Workshop page or write on [Discord](https://discord.gg/WgwxpsVKrb). Please include what happened, your list of enabled mods and `output_log.txt` from `Cities_Data`.

## Support

The mod is and will stay completely free. If you like it and want to support further development:

[![Buy Me a Coffee](assets/bmc_srodek.png)](https://buymeacoffee.com/NerdTV) (card, Apple/Google Pay)

[![Donate via Tipply](assets/tipply_en_c.png)](https://tipply.pl/@NerdowniaTV) (BLIK, Polish bank transfer)

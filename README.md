# Unit Spawn Prioritization For AI

A mod for Mount & Blade II: Bannerlord. The game lets you choose in which order your own troops enter a battle. This mod gives the same choice for AI parties: roster order, high tier first, low tier first, or homogeneous.

The mod saves nothing, so it can be added or removed anytime.

- **Download:** [Nexus Mods](https://www.nexusmods.com/mountandblade2bannerlord/mods/9153)
- **Game version:** 1.5.8
- **Required:** [Harmony](https://www.nexusmods.com/mountandblade2bannerlord/mods/2006)
- **Optional:** [Mod Configuration Menu](https://www.nexusmods.com/mountandblade2bannerlord/mods/612), for changing the settings in game

## Features

All features are described on the [Nexus page](https://www.nexusmods.com/mountandblade2bannerlord/mods/9153).

## Building

Create a file `supported-game-versions.txt` one folder above this one, with the single line `v1.5.8`. Then:

```
dotnet build UnitSpawnPrioritizationForAI.csproj -c Release
```

## License

MIT, see [LICENSE.txt](_Module/LICENSE.txt).

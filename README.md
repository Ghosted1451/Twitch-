# Vice City Trainer — Windows PC Story Mode companion

A Windows desktop companion prototype for a **native PC installation** of GTA 6 Story Mode. It is not intended for Xbox Cloud Gaming, Remote Play, or the Xbox console edition.

## Current status

The WPF app includes local player, vehicle build, loadout, world preference and location bookmark presets, plus a Native PC Setup page for choosing a PC launcher, input device and optional install-folder note.

**Important:** this is not yet a working in-game trainer. It does not attach to the game, inject code, read or write game memory, spawn vehicles or weapons, teleport the player, or change gameplay. A verified and legitimate GTA 6 Story Mode modding interface is required before those features can be implemented. Do not assume that GTA 5 trainer/mod-loader support works with GTA 6.

## Build

Install the .NET 8 SDK on Windows, then run:

```powershell
dotnet publish .\windows\ViceCityTrainer\ViceCityTrainer.csproj -c Release -r win-x64 --self-contained true -o .\artifacts\ViceCityTrainer
```

The executable will be `artifacts\ViceCityTrainer\ViceCityTrainer.exe`.

See [Windows build notes](windows/README.md) for details.

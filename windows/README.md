# Vice City Trainer — Windows PC companion

This is a native Windows WPF desktop app intended to accompany a **locally installed PC edition** of GTA 6 Story Mode. It is not a trainer for Xbox Cloud Gaming, Remote Play, or an Xbox console.

## Build on Windows

1. Install the .NET 8 SDK.
2. Clone this repository.
3. Open PowerShell in the repository root and run:

```powershell
dotnet publish .\windows\ViceCityTrainer\ViceCityTrainer.csproj -c Release -r win-x64 --self-contained true -o .\artifacts\ViceCityTrainer
```

The executable will be `artifacts\ViceCityTrainer\ViceCityTrainer.exe`.

## Current features

- Windows desktop navigation and local JSON settings
- Player profile name and notes
- Vehicle build presets and customisation notes
- Loadout, weather and time preference presets
- Named location bookmarks
- Native PC setup: launcher selection, preferred input and optional install-folder note
- Console profile page retained for companion configuration only

## Important limitations

The Native PC Setup page only stores configuration. The app does not currently detect, attach to, inject into, or modify GTA 6. God mode, vehicle spawning/upgrades, weapon spawning, weather/time changes and teleportation are not implemented as live gameplay features. A legitimate, documented and verified GTA 6 Story Mode modding interface is required before those features can be connected. No GTA 5 mod-loader compatibility is assumed.

## Automated build

GitHub Actions is configured to build the Windows x64 application. Download an artifact only from a successful workflow run in the repository's Actions tab.

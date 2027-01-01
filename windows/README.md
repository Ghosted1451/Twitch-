# Vice City Trainer — Windows desktop companion

This project contains a native Windows WPF desktop companion with local profile, vehicle preset, loadout, world preference and location bookmark management.

## Build on Windows

1. Install the .NET 8 SDK.
2. Clone this repository.
3. Open PowerShell in the repository root and run:

```powershell
dotnet publish .\windows\ViceCityTrainer\ViceCityTrainer.csproj -c Release -r win-x64 --self-contained true -o .\artifacts\ViceCityTrainer
```

The executable will be `artifacts\ViceCityTrainer\ViceCityTrainer.exe`.

## Automated build

GitHub Actions builds the Windows x64 application on pushes affecting the `windows/` folder. Open the repository's **Actions** tab, select the successful workflow run, and download the `ViceCityTrainer-win-x64` artifact.

## What works now

- Desktop navigation across all sections
- Local profile name and notes
- Vehicle preset selection and persistence
- Sample loadout and ammo-count storage
- Weather and hour preference storage
- Add/remove named location bookmarks
- Settings saved as JSON under the current Windows user's Local AppData folder
- Ctrl+S save shortcut (configurable)
- Open settings folder and reset local data

## Important limitations

This is a local desktop companion, not a live GTA 6 trainer. It does not attach to a game process, modify game memory, inject code, bypass anti-cheat, spawn vehicles or weapons, teleport a character, or change gameplay. Those features require a legitimate, supported and documented game modding interface. No compatibility with GTA 6 is claimed.

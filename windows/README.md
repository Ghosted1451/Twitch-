# Windows desktop prototype

This folder contains a native Windows Presentation Foundation (WPF) shell for the Vice City Trainer concept.

## Requirements

- Windows 10 or Windows 11
- .NET 8 SDK

## Run

From PowerShell in this directory:

```powershell
dotnet run --project .\ViceCityTrainer\ViceCityTrainer.csproj
```

To publish a self-contained Windows x64 build:

```powershell
dotnet publish .\ViceCityTrainer\ViceCityTrainer.csproj -c Release -r win-x64 --self-contained true
```

The published application will be under `ViceCityTrainer\bin\Release\net8.0-windows\win-x64\publish\`.

## Important

This is a desktop UI prototype only. It has no GTA 6 integration, game-memory access, injection, anti-cheat bypass, or proprietary game assets. A real game adapter can only be considered if an official or otherwise supported and documented modding interface becomes available.

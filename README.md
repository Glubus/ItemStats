# BetterLog

BetterLog is a client-side Risk of Rain 2 mod that enriches the native Logbook.
It is the successor to this repository's ItemStatsPlus prototype and is focused
exclusively on item and equipment encyclopedia entries.

The planned BetterLog interface adds exact hidden mechanics and formula-driven
stack-scaling graphs to Logbook tooltips. Detailed entry pages also show local,
per-profile statistics tracked from installation, including item copies,
equipment activations, kills and wins while held, per-run averages, and the top
three survivors by usage.

Personal history is stored in SQLite under
`BepInEx/config/BetterLog/betterlog.db`. It is never presented as retroactive
game history.

## Build

The project targets `netstandard2.1` and builds with the .NET 8 SDK:

```powershell
dotnet build BetterLog.sln -c Release
```

Run the automated suite with:

```powershell
dotnet test BetterLog.sln -c Release
```

The BepInEx plugin identity is `com.Glubus.BetterLog` and the primary artifact
is `BetterLog.dll`.

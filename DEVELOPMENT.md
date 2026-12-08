# Development

## Build and checks

Use PowerShell, the .NET 10 SDK, an installed copy of Valheim, and BepInEx 5 for Valheim. The plugin targets netstandard2.1 for Unity Mono.

```powershell
./format.ps1
./format.ps1 -Check
./analyze.ps1 -Check
./check.ps1
./build.ps1
```

The formatter restores the pinned CSharpier tool on first use. The analysis script checks SDK style diagnostics. The build writes `dist/ConfigurableNoSkillDrain.dll`. The `Version` property in `ConfigurableNoSkillDrain.csproj` supplies both assembly and plugin metadata.

`GameReferences.props` defaults to the standard Windows Steam installation and Thunderstore Mod Manager's Default Valheim profile. For other installations, override the paths:

```powershell
./build.ps1 -GamePath 'D:\SteamLibrary\steamapps\common\Valheim' -BepInExCore 'D:\Profiles\Default\BepInEx\core'
```

Copy the DLL to `BepInEx/plugins/ConfigurableNoSkillDrain/` in the active client profile. After starting the game, check `BepInEx/LogOutput.log` for the Configurable No Skill Drain loading entry.

## Valheim integration

Protection uses `Player.m_timeSinceDeath` and `m_hardDeathCooldown`. A postfix on `Player.SetLocalPlayer` applies the configured duration. The death prefix captures the elapsed timer plus the configured reduction only for a protected local death with timer reset disabled. The finalizer restores that value and returns the original death-handler exception unchanged; restoration failures are logged.

`noskilldrain reload` reads the configuration and applies duration to the current local character on the main thread. The death patch reads the other settings from memory. Reload requires the game console, but neither `devcommands` nor server administration.

See [Testing](TESTING.md) for manual checks and recorded verification status.

## Shared tooling

The local format.ps1, analyze.ps1, and check.ps1 delegate to ../scripts. Keep that folder next to the repository. Formatting uses this repository's pinned CSharpier and configuration. Analysis uses the shared diagnostics and discovers this repository's root C# projects and projects in folders ending in Checks. The check runner executes only those check projects; if none exist, it reports that no automated checks are available. Build scripts remain local to each repository.

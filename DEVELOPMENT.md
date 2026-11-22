# Development notes

## Build and checks

Requires a .NET 10 SDK, a local Valheim installation, and BepInExPack_Valheim. The plugin targets netstandard2.1 for Unity Mono.

```powershell
./build.ps1
./analyze.ps1 -Check
./format.ps1
./format.ps1 -Check
```

`build.ps1` compiles against the game framework references and writes `dist/ConfigurableNoSkillDrain.dll`. Override installation paths when necessary:

```powershell
./build.ps1 -GamePath 'D:\SteamLibrary\steamapps\common\Valheim' -BepInExCore 'D:\Profiles\Default\BepInEx\core'
```

`ConfigurableNoSkillDrain.csproj` is the single source of the plugin and assembly version. Increment it only when preparing a release. Generated files and tool caches live in `.build`.

CSharpier 1.4.0 is the sole formatter, with width 140, four-space indentation, and CRLF. `analyze.ps1 -Check` verifies SDK style diagnostics; omit `-Check` to apply supported fixes. The normal SDK build may report game/framework assembly-version conflicts; the direct build uses the game's references.

## Manual verification status

On 2026-11-23, the user reported completing all manual tests successfully with the current micromod build. The tested gameplay source corresponds to commit `7827eea`; later changes before this report were documentation-only. This records the user's in-game results, not an automated or agent-operated game run. Exact environment details and individual measurements were not recorded.

There is no automated gameplay test suite. Keep the short regression checklist below for future changes affecting timer behavior, configuration, or player lifecycle; it does not need to be repeated after documentation-only edits.

## Regression checklist

Use a disposable character. Save configuration changes and fully restart the game between configurations.

1. **Duration:** set a short DurationSeconds value, die without protection, and confirm the new window uses that duration.
2. **Reset:** with AllowTimerResetOnDeath=true, a protected death restarts the full window; LostOnDeathSeconds has no effect.
3. **Preserve:** with reset disabled and LostOnDeathSeconds=0, repeated protected deaths retain the existing expiry.
4. **Reduction and expiry:** with reset disabled and a positive loss, each protected death shortens the remainder. A loss greater than the remainder ends protection without retroactive skill loss; the next unprotected death starts a full window without immediately subtracting the loss.
5. **Re-entry and character switch:** after restarting or selecting another character, the configured duration applies. Changing duration also changes an existing window using the saved elapsed timer; shortening and then lengthening may end and reactivate protection without a new death.

When a check fails, retain the installed build/commit, effective config, reproduction steps, observed remainder, and relevant BepInEx log section.

## Console reload command

The noskilldrain reload command reads the config and immediately applies duration to the current local character on the main thread. Other settings are read from memory by the death patch. No filesystem reads were added to death handling. The command does not require devcommands or server administration. The game console must be enabled in the launch setup. This command was added after the user-reported manual pass and still needs in-game verification: test reloading while protected, with no active character, invalid usage, and changing each setting without leaving the world.

# Fixed No Skill Drain 0.1.0

A minimal client-side BepInEx micromod for Valheim that stops repeated protected deaths from restarting the existing No Skill Drain window.

## Behavior

Vanilla Player.OnDeath resets m_timeSinceDeath to zero on every death. A death during the existing protection window therefore starts that window again.

A narrow Harmony transpiler replaces only the single assignment to m_timeSinceDeath inside Player.OnDeath with a conditional setter. For the local player, when the current timer is less than or equal to m_hardDeathCooldown, that reset is skipped. Otherwise the original reset value is assigned. No timer value is captured or restored, and no per-death state is stored. An unprotected death starts a new vanilla protection window. The timer continues advancing normally between deaths; it is not frozen.

- No change to protection duration, skill loss, XP, items, tombstones, respawning, or character save data.
- No custom configuration or additional runtime update loop.
- Nonlocal player instances retain the original timer assignment.
- No prefix or finalizer wraps the death handler, and no death exceptions are caught or suppressed.
- An incompatible timer field, or an unexpected number of matching timer writes in Player.OnDeath, disables this plugin at startup and reports an error rather than installing a partial patch.
- Only that Player.OnDeath write is replaced. Other writes to m_timeSinceDeath are untouched. The replacement instruction preserves the original labels and exception blocks.

## Independence and compatibility

No SecondChance dependency exists. Each mod can be installed and used alone. Fixed No Skill Drain changes only protection refresh; SecondChance controls recoverable XP banks when installed separately. Their roles should remain independent.

Once SecondChance no longer restores the timer itself, the two mods do not require a relative Harmony patch order: SecondChance observes protection and handles banks, while this mod conditionally skips the vanilla timer reset inside the death handler. Installing a legacy SecondChance build that also restores the timer is redundant and should be avoided for a clean test.

Other mods that change m_timeSinceDeath, m_hardDeathCooldown, or replace Player.OnDeath can conflict. This plugin does not require server installation for its intended local-character behavior; actual multiplayer behavior still requires in-game verification. With vanilla full skill deletion, that deletion remains vanilla unless another mod changes it.

## Status

The plugin compiles against the locally installed game and BepInEx libraries. Static inspection of the installed Player.OnDeath IL found exactly one matching timer-field store. No in-game or multiplayer run has been performed. Compilation is not a Harmony runtime or gameplay test. There are no fake game-class tests in this project.

## Install

1. Close Valheim and select a test profile containing BepInExPack_Valheim in your mod manager.
2. Copy dist/FixedNoSkillDrain.dll into that profile's BepInEx/plugins/FixedNoSkillDrain/ directory.
3. Launch the modded game and check BepInEx/LogOutput.log for the plugin-loaded message and absence of patch errors.

Install only the plugin DLL. Do not distribute copies of game, Unity, Harmony, or BepInEx DLLs. To restore vanilla refresh behavior, remove the plugin and restart the game. No character-data migration is required.

## Build and formatting

Requires a .NET 10 SDK for the build/compiler tools, a local Valheim installation, and BepInExPack_Valheim. The plugin targets netstandard2.1 for Unity Mono.

~~~powershell
./build.ps1
./format.ps1
./format.ps1 -Check
~~~

The direct build uses the game's own framework references and writes dist/FixedNoSkillDrain.dll without downloading build dependencies. Paths can be overridden:

~~~powershell
./build.ps1 -GamePath 'D:\SteamLibrary\steamapps\common\Valheim' -BepInExCore 'D:\Profiles\Default\BepInEx\core'
~~~

FixedNoSkillDrain.csproj is the single source of plugin version 0.1.0; SDK and direct builds generate the BepInEx version constant from it. Local builds do not increment the version. The direct build also writes assembly version metadata.

CSharpier 1.4.0 is pinned locally with width 140, four-space indentation, and CRLF line endings. format.ps1 restores its tool into .build, using a local .build/feed cache when present or NuGet otherwise. GameReferences.props provides overridable IDE/SDK references. A normal SDK build may report game/framework assembly-version conflicts; build.ps1 uses the game's references directly.

## Manual test plan

Use a disposable character and world. Compare against an otherwise identical profile without this plugin.

1. Check the startup log: the plugin loads without missing-field or Harmony patch errors. An incompatible game version or another transpiler removing/duplicating the matching timer write must result in an explicit initialization error rather than a partial patch.
2. Wait until No Skill Drain has expired, then die. A new protection window must start exactly as in vanilla.
3. Spend a noticeable part of that window alive, then die again while protected. The timer must not be reset during the death handler, so remaining protection should match its pre-death remainder rather than the full duration.
4. Repeat protected deaths several times. The original expiry must not move farther away with each death.
5. Die after that original expiry. Normal vanilla skill loss applies, and a fresh protection window starts.
6. Confirm ordinary skill progression, item handling, tombstones, and respawn still behave as vanilla without SecondChance.
7. On multiplayer, have another player die. Your own protection timer must not change. Verify the local player's repeated-death case on the same server.
8. After SecondChance's timer logic has been removed, test the mods separately and together. Banks should work in all cases; protection should refresh with SecondChance alone and retain its original expiry when this micromod is present.
9. Repeat under strict vanilla death settings. This plugin must not prevent vanilla item deletion or full skill deletion on its own.

For failures, retain the relevant log section, installed-mod list, world settings, and observed remaining protection. The patch does not catch death exceptions. Runtime Harmony installation and multiplayer have not been tested in a running game.

# Configurable No Skill Drain 0.1.0

A client-side BepInEx micromod for Valheim that configures No Skill Drain duration and how repeated deaths affect the existing protection window.

Timer details and duration-change examples: [English](TIMER.md) | [Русский](TIMER.ru.md).

## Behavior

Vanilla Player.OnDeath resets m_timeSinceDeath to zero on every death. A death during the existing protection window therefore starts that window again.

A Harmony Prefix checks whether the local player is protected and timer reset is disabled. If so, it stores m_timeSinceDeath plus LostOnDeathSeconds in per-call __state. A Finalizer writes the stored value after the death handler. Increasing elapsed time shortens the remaining protection; a reduction exceeding the remaining duration expires it. Unprotected deaths retain the vanilla reset and start a new protection window. The timer continues advancing normally between deaths; it is not frozen.

- The configured duration is applied to m_hardDeathCooldown when Player.SetLocalPlayer selects the local character. No change to skill-loss amounts, XP, items, tombstones, respawning, or character save data.
- Configuration is loaded by BepInEx; there is no additional runtime update loop.
- Nonlocal player deaths are ignored.
- The Finalizer returns the original death exception unchanged. A restoration failure is logged without replacing that exception.
- A missing or incompatible timer field disables the plugin at startup and reports an error.
- No transpiler or instruction replacement is used.

## Configuration

BepInEx creates `BepInEx/config/zortnag.configurablenoskilldrain.cfg` on first load.

| Section | Key | Default | Meaning |
|---|---|---:|---|
| Protection | AllowTimerResetOnDeath | false | Allow vanilla reset; otherwise preserve the timer and subtract LostOnDeathSeconds |
| Protection | LostOnDeathSeconds | 0 | Remaining seconds lost on protected deaths when reset is disabled; zero preserves the window |
| Protection | DurationSeconds | 600 | Protection duration in seconds; nonnegative values only, 0 gives a zero-length window |

The options are independent. Restart the game after changing settings. The duration applies when selecting the local character, including after switching characters/worlds, and does not affect remote characters. No timer is added or stored in character custom data. A zero-length window follows the game's timer comparison; this is not a separate switch disabling every vanilla protection behavior.

## Independence and compatibility

No SecondChance dependency exists. Each mod can be installed and used alone. Configurable No Skill Drain changes protection timing; SecondChance controls recoverable XP banks when installed separately. Their roles should remain independent.

The current SecondChance build does not restore the timer itself. The two mods do not require a relative Harmony patch order: SecondChance observes protection and handles banks, while this mod applies the configured timer result after protected deaths. Installing a legacy SecondChance build that also restores the timer is redundant and should be avoided for a clean test.

Other mods that change m_timeSinceDeath, m_hardDeathCooldown, or replace Player.OnDeath can conflict. This plugin does not require server installation for its intended local-character behavior; actual multiplayer behavior still requires in-game verification. With vanilla full skill deletion, that deletion remains vanilla unless another mod changes it.

## Status

The plugin compiles against the locally installed game and BepInEx libraries. Manual testing has started and the profile log confirms successful plugin loading; the full test matrix and multiplayer behavior are not yet verified. Compilation is not a Harmony runtime or gameplay test. There are no fake game-class tests in this project.

## Install

1. Close Valheim and select a test profile containing BepInExPack_Valheim in your mod manager.
2. Copy dist/ConfigurableNoSkillDrain.dll into that profile's BepInEx/plugins/ConfigurableNoSkillDrain/ directory.
3. Launch the modded game and check BepInEx/LogOutput.log for the plugin-loaded message and absence of patch errors.

Install only the plugin DLL. Do not distribute copies of game, Unity, Harmony, or BepInEx DLLs. To restore vanilla protection timing, set AllowTimerResetOnDeath=true and DurationSeconds=600, then restart the game, or remove the plugin. No character-data migration is required.

## Build and formatting

Requires a .NET 10 SDK for the build/compiler tools, a local Valheim installation, and BepInExPack_Valheim. The plugin targets netstandard2.1 for Unity Mono.

~~~powershell
./build.ps1
./format.ps1
./format.ps1 -Check
~~~

The direct build uses the game's own framework references and writes dist/ConfigurableNoSkillDrain.dll without downloading build dependencies. Paths can be overridden:

~~~powershell
./build.ps1 -GamePath 'D:\SteamLibrary\steamapps\common\Valheim' -BepInExCore 'D:\Profiles\Default\BepInEx\core'
~~~

ConfigurableNoSkillDrain.csproj is the single source of plugin version 0.1.0; SDK and direct builds generate the BepInEx version constant from it. Local builds do not increment the version. The direct build also writes assembly version metadata.

CSharpier 1.4.0 is pinned locally with width 140, four-space indentation, and CRLF line endings. format.ps1 restores its tool into .build, using a local .build/feed cache when present or NuGet otherwise. GameReferences.props provides overridable IDE/SDK references. A normal SDK build may report game/framework assembly-version conflicts; build.ps1 uses the game's references directly.

## Manual test plan

Use a disposable character and world. Compare against an otherwise identical profile without this plugin.

1. Check the startup log: the plugin loads without missing-field or Harmony patch errors. An incompatible timer field must result in an explicit initialization error.
2. Wait until No Skill Drain has expired, then die. A new protection window must start exactly as in vanilla.
3. Spend a noticeable part of that window alive, then die again while protected. After the death handler, remaining protection should match its pre-death remainder rather than the full duration.
4. Repeat protected deaths several times. The original expiry must not move farther away with each death.
5. Die after that original expiry. Normal vanilla skill loss applies, and a fresh protection window starts.
6. Confirm ordinary skill progression, item handling, tombstones, and respawn still behave as vanilla without SecondChance.
7. On multiplayer, have another player die. Your own protection timer must not change. Verify the local player's repeated-death case on the same server.
8. After SecondChance's timer logic has been removed, test the mods separately and together. Banks should work in all cases; protection should refresh with SecondChance alone and retain its original expiry when this micromod is present.
9. Repeat under strict vanilla death settings. This plugin must not prevent vanilla item deletion or full skill deletion on its own.

For failures, retain the relevant log section, installed-mod list, world settings, and observed remaining protection. The patch does not suppress death exceptions. Successful plugin loading has been observed in the profile log; the complete gameplay matrix and multiplayer behavior remain unverified.

Additional configuration checks:

- With AllowTimerResetOnDeath=true and DurationSeconds=600, repeated deaths must refresh protection as in vanilla.
- With DurationSeconds=60, a new protection window must expire after approximately 60 seconds; test with both values of AllowTimerResetOnDeath.
- Restart and switch worlds/characters; the configured duration must apply to the newly selected local character.
- Confirm remote player durations are not modified locally. Test DurationSeconds=0 and restoration to 600 after a restart.
- With SecondChance, compare both reset settings and a custom duration; bank creation must follow the resulting protection state.
- With AllowTimerResetOnDeath=false, LostOnDeathSeconds=30 and 120 seconds remaining, a protected death should leave approximately 90 seconds. Repeated protected deaths should subtract the reduction each time.
- Test a zero reduction (preserves the timer), a reduction greater than the remaining window (protection expires), and an unprotected death (a fresh full window starts without an immediate reduction).

AllowTimerResetOnDeath replaces the old TimerResetOnDeath enum. The old key is no longer used; review the new settings after updating. Defaults are reset disabled and zero loss, matching the old Preserve mode. To retain the old ReduceRemaining behavior, set a positive LostOnDeathSeconds.

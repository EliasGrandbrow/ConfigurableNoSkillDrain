# Configurable No Skill Drain

Ever died to a boss, then died again, and again, and again—once a minute—and only lost skills on the first death?

Then you start getting better. You survive for ten minutes, die again, and lose skills a second time.

You improved. The game punished you for it. That's dumb.

This mod lets you change how No skill drain protection works: adjust its duration, stop repeated deaths from restarting the timer, or shorten the remaining protection with each protected death.

Or, if you're not looking to make things harder, you can simply change how long the protection lasts.

This is a client-side mod. It changes protection timing, not the amount of skill XP lost on an unprotected death, item loss, or tombstones.

## Settings

All settings are in the `Protection` section. Save configuration changes and fully restart the game for them to take effect.

| Setting | Default | Effect |
|---|---|---|
| `DurationSeconds` | `600` | Total protection duration in seconds. The default is ten minutes. Increasing it extends protection; decreasing it shortens protection. Negative values are not accepted. |
| `AllowTimerResetOnDeath` | `false` | `true`: every death restarts a full protection window, as in vanilla. `false`: a death during protection keeps the existing window, with the reduction below applied. |
| `LostOnDeathSeconds` | `0` | Seconds removed from remaining protection on each protected death when reset is disabled. `0` keeps the remainder unchanged. Ignored when `AllowTimerResetOnDeath` is `true`. |

A death after protection has expired starts a new full window in either reset mode. The time reduction is not applied to that newly started window.

`DurationSeconds = 0` gives a zero-length window. At the exact timer boundary, the game's normal protection comparison still applies.

## Examples

| Behavior | DurationSeconds | AllowTimerResetOnDeath | LostOnDeathSeconds |
|---|---:|---|---:|
| Vanilla timing | 600 | true | Ignored |
| Ten minutes without extensions on repeated deaths; the mod default | 600 | false | 0 |
| Three minutes, losing another 30 seconds on each protected death | 180 | false | 30 |

With 120 seconds remaining and a 30-second reduction, a protected death leaves approximately 90 seconds. If only 17 seconds remain, the same reduction ends protection. That death is still protected: skill loss is not applied retroactively. Excess reduction does not carry into the next window.

## Changing duration and removing the mod

Changing `DurationSeconds` also affects existing protection after a restart. It does not grant a fresh full window.

For example, if five minutes have elapsed in a ten-minute window:

- Changing the duration to three minutes ends protection.
- Changing it back to ten minutes can restore approximately five minutes of protection, provided there has been no new death or significant additional play.

The game keeps the elapsed timer after protection expires. This timer includes reductions already applied by the mod.

Removing the mod and restarting restores vanilla total duration and reset behavior. Previously applied timer reductions remain in the character's saved elapsed timer; removing the mod does not refund them.

## Compatibility

Works independently of SecondChance. Mods that alter the same death-protection timer, protection duration, or death handler may conflict. The mod does not prevent full skill deletion imposed by the strictest vanilla death settings.

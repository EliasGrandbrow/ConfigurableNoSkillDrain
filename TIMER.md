# Protection timer behavior

[Русская версия](TIMER.ru.md)

## Settings

The config belongs to the selected mod-manager profile: `BepInEx/config/zortnag.configurablenoskilldrain.cfg`. It is created on the first game launch with the mod installed. Edit it using the manager's Config editor or a text editor. Save your changes and fully restart Valheim; returning to the main menu and rejoining does not reload the file.

| Setting | Default | Behavior |
|---|---|---|
| AllowTimerResetOnDeath | false | Allows a fresh protection window on death; otherwise preserves the timer and applies LostOnDeathSeconds |
| LostOnDeathSeconds | 0 | Seconds lost on protected deaths if reset is disabled; zero preserves the remaining window |
| DurationSeconds | 600 | Total protection duration in seconds; negative values are rejected/clamped by the config range |

- `AllowTimerResetOnDeath = true`: every death restarts the full window; LostOnDeathSeconds is ignored.
- `AllowTimerResetOnDeath = false`: a protected death preserves the timer and reduces remaining protection by LostOnDeathSeconds. Zero preserves the remainder.

An unprotected death starts a fresh full window in every mode. It does not immediately receive the reduction. `DurationSeconds = 0` sets a zero-length window; the game's exact timer-boundary comparison still applies.

## What the timer stores

The mod uses the vanilla character field `Player.m_timeSinceDeath`, not a separate countdown. The game advances and saves this elapsed-time value with the character. The configured total duration is applied to `Player.m_hardDeathCooldown` when the local character is selected.

Conceptually:

```text
remaining protection = max(0, configured duration - stored elapsed timer)
```

When AllowTimerResetOnDeath is false the mod increases the elapsed timer by the configured loss. Therefore this stored value can include both actual elapsed play and reductions applied by the mod. The displayed status is synchronized by the game with these timer values. Expiry does not clear the elapsed timer.

The mod does not introduce its own offline timer or character custom-data record. World/character switches use the timer loaded by the vanilla game, not an independently maintained world-specific protection bank.

## Examples

1. With 120 seconds remaining and a 30-second reduction, a protected death leaves approximately 90 seconds.
2. With 17 seconds remaining and a 30-second reduction, protection expires after the death handler. This death was protected when it began; the reduction does not retroactively apply skill loss. The excess 13 seconds does not carry into the next protection window: the next unprotected death resets the elapsed timer normally.
3. A ten-minute window with five minutes remaining means the stored elapsed timer is about five minutes. Change DurationSeconds to 180, save, and restart: protection is expired because five minutes exceeds three.
4. Then change DurationSeconds back to 600 and restart, without another death and with negligible additional play: protection can reappear with approximately five minutes remaining. The previous expiry did not erase the elapsed timer. Extra play or a death between changes affects the result.
5. Changing duration affects an existing window, not only protection granted by future deaths. Increasing duration can make an expired window active again; decreasing it can end a current window.

## Verification status

The user has started manual testing, and the profile log confirms that the plugin loads. The documented duration-change and death-mode boundary cases are expected behavior derived from the implementation; they are not all recorded in-game passes. Test them on a disposable character. Keep the effective config, installed DLL/build, and relevant log section when reporting a mismatch.

AllowTimerResetOnDeath replaces the old TimerResetOnDeath enum. The old key is no longer used; review the new settings after updating. Defaults are reset disabled and zero loss, matching the old Preserve mode. To retain the old ReduceRemaining behavior, set a positive LostOnDeathSeconds.

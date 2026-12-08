# Manual in-game checks

Use a disposable character and world. Record the Valheim build, mod build or commit, other enabled mods, effective configuration, and actual results. Enable the game console for reload checks.

## Protection timing

Restart the game between configurations in this section to check startup loading independently of reload.

1. Set a short `DurationSeconds`, die without protection, and confirm the new window uses that duration. With `DurationSeconds = 0`, expect no protection period.
2. Set `AllowTimerResetOnDeath = true`. Expect a protected death to restart the full window, regardless of `LostOnDeathSeconds`.
3. Disable reset and set `LostOnDeathSeconds = 0`. Expect repeated protected deaths to retain the existing expiry.
4. With reset disabled, set a positive reduction. Expect each protected death to shorten the remainder. For example, 120 seconds remaining with a 30-second reduction leaves approximately 90 seconds.
5. Apply a reduction greater than the remainder. Expect protection to end without retroactive skill loss on that death. The next unprotected death must start a full window without immediately subtracting the reduction.

## Character lifecycle and duration changes

1. Rejoin or select another character. Expect the configured duration to apply.
2. After five minutes of a ten-minute window, shorten duration to three minutes and restart. Expect protection to end. Restore ten minutes and restart without another death or significant additional play. Expect approximately five minutes of protection to return from the saved elapsed timer.

## Console reload

1. While protected, edit each setting in `BepInEx/config/zortnag.configurablenoskilldrain.cfg`, save, and run `noskilldrain reload`. Expect a success message. Check duration changes immediately and reset/reduction changes on the next death without leaving the world.
2. Repeat the shortening and lengthening check above using reload instead of restarting. Expect the same elapsed-timer behavior, without a fresh window.
3. Run the command with missing or extra arguments. Expect usage text and no settings reload.
4. If the console is available without an active character, reload there, then enter a world. Expect no exception and the new settings to apply to the selected character.

For failures, retain reproduction steps, observed remaining time, and the relevant `BepInEx/LogOutput.log` section.

## Recorded verification

On 2026-11-23, the user reported passing the then-current manual checklist: duration, reset, preservation, reduction and expiry, re-entry, character switching, and duration changes. The tested gameplay source corresponds to commit `7827eea`. Exact environment details and individual measurements were not recorded. This was a user-reported in-game pass.

On 2026-12-09, the user confirmed that the console reload checks had also passed in a later in-game run. Exact build and environment details for that run were not recorded.

Mod removal was not tested in game. Returning to vanilla duration and reset behavior after removing the plugin and restarting is inferred from the implementation: those changes are applied by the plugin at runtime. Previously saved elapsed-timer reductions are not refunded. This is not a pending required manual check.

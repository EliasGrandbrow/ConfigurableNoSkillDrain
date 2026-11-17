# Project rules

- Keep this micromod independent of SecondChance and any recovery-bank implementation.
- Commit each completed logical change with a concise English message; exclude unrelated user changes.
- Write all code comments, XML documentation, and project documentation in English.
- Put each class, struct, or enum in a separate file. Keep auto-properties on one line.
- Use CSharpier 1.4.0 with width 140: run ./format.ps1 and ./format.ps1 -Check after C# edits.
- Mark deferred work with comments beginning with // [todo].
- Version is defined once in FixedNoSkillDrain.csproj. Increment only when preparing a release, not on ordinary edits, commits, or test builds. Do not edit generated version files.
- Never catch or replace death-handler exceptions. Intercept only the single m_timeSinceDeath store in Player.OnDeath; skip it for an already protected local player. Keep instruction labels/exception blocks, require exactly one matching store, and do not capture or restore a timer value.
- Do not claim in-game verification from a successful build. Run tests only for meaningful changes, not after every minor edit.

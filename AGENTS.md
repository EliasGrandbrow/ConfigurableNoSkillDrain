# Project rules

- Keep this micromod independent of Death Experience and any recovery-bank implementation.
- Commit each completed logical change with a concise English message; exclude unrelated user changes.
- Write all code comments, XML documentation, and project documentation in English.
- Put each class, struct, or enum in a separate file. Keep auto-properties on one line.
- Use CSharpier 1.4.0 with width 140: run ./format.ps1 and ./format.ps1 -Check after C# edits.
- Mark deferred work with comments beginning with // [todo].
- Version is defined once in ConfigurableNoSkillDrain.csproj. Increment only when preparing a release, not on ordinary edits, commits, or test builds. Do not edit generated version files.
- Keep the patch simple: capture the timer for a protected local death in a Harmony Prefix and restore it in a Finalizer. Return the original death-handler exception unchanged; any restoration failure must only be logged and must not replace it. Do not use a transpiler for this behavior.
- Do not claim in-game verification from a successful build. Run tests only for meaningful changes, not after every minor edit.

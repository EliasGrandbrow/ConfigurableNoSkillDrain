using BepInEx.Configuration;

namespace ConfigurableNoSkillDrain
{
    internal sealed class ModConfig
    {
        public ConfigEntry<TimerResetMode> TimerResetOnDeath { get; }
        public ConfigEntry<int> DeathReductionSeconds { get; }
        public ConfigEntry<int> ProtectionDurationSeconds { get; }

        public ModConfig(ConfigFile configFile)
        {
            TimerResetOnDeath = configFile.Bind(
                "Protection",
                "TimerResetOnDeath",
                TimerResetMode.Preserve,
                "Reset: restart protection on every death, as in vanilla. Preserve: keep the existing window on protected deaths. ReduceRemaining: subtract DeathReductionSeconds from its remaining duration."
            );
            DeathReductionSeconds = configFile.Bind(
                "Protection",
                "DeathReductionSeconds",
                30,
                new ConfigDescription(
                    "Seconds of remaining protection lost on each protected death in ReduceRemaining mode. Has no effect in other modes.",
                    new AcceptableValueRange<int>(0, int.MaxValue)
                )
            );
            ProtectionDurationSeconds = configFile.Bind(
                "Protection",
                "DurationSeconds",
                -1,
                new ConfigDescription(
                    "No Skill Drain duration in seconds. -1 keeps the game's duration. 0 gives a zero-length window. Restart the game after changing this setting.",
                    new AcceptableValueRange<int>(-1, int.MaxValue)
                )
            );
        }

        public void ApplyDuration(Player player)
        {
            if (ProtectionDurationSeconds.Value >= 0)
            {
                player.m_hardDeathCooldown = ProtectionDurationSeconds.Value;
            }
        }
    }
}

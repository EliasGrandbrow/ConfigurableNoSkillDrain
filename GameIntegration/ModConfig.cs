using BepInEx.Configuration;

namespace ConfigurableNoSkillDrain
{
    internal sealed class ModConfig
    {
        public ConfigEntry<TimerResetMode> TimerResetOnDeath { get; }
        public ConfigEntry<int> LostOnDeathSeconds { get; }
        public ConfigEntry<int> ProtectionDurationSeconds { get; }

        public ModConfig(ConfigFile configFile)
        {
            TimerResetOnDeath = configFile.Bind(
                "Protection",
                "TimerResetOnDeath",
                TimerResetMode.Preserve,
                "Reset: restart protection on every death, as in vanilla. Preserve: keep the existing window on protected deaths. ReduceRemaining: subtract LostOnDeathSeconds from its remaining duration."
            );
            LostOnDeathSeconds = configFile.Bind(
                "Protection",
                "LostOnDeathSeconds",
                30,
                new ConfigDescription(
                    "Seconds of remaining protection lost on each protected death in ReduceRemaining mode. Has no effect in other modes.",
                    new AcceptableValueRange<int>(0, int.MaxValue)
                )
            );
            ProtectionDurationSeconds = configFile.Bind(
                "Protection",
                "DurationSeconds",
                600,
                new ConfigDescription(
                    "No Skill Drain duration in seconds. Default: 600 (10 minutes). 0 gives a zero-length window. Negative values are not allowed. Restart the game after changing this setting.",
                    new AcceptableValueRange<int>(0, int.MaxValue)
                )
            );
        }

        public void ApplyDuration(Player player)
        {
            player.m_hardDeathCooldown = ProtectionDurationSeconds.Value;
        }
    }
}

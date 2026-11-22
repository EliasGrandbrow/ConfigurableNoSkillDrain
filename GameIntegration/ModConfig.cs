using BepInEx.Configuration;

namespace ConfigurableNoSkillDrain
{
    internal sealed class ModConfig
    {
        public ConfigEntry<bool> AllowTimerResetOnDeath { get; }
        public ConfigEntry<int> LostOnDeathSeconds { get; }
        public ConfigEntry<int> ProtectionDurationSeconds { get; }

        public ModConfig(ConfigFile configFile)
        {
            AllowTimerResetOnDeath = configFile.Bind(
                "Protection",
                "AllowTimerResetOnDeath",
                false,
                "Allow every death to restart protection, as in vanilla. When false, protected deaths preserve the timer and subtract LostOnDeathSeconds from remaining protection."
            );
            LostOnDeathSeconds = configFile.Bind(
                "Protection",
                "LostOnDeathSeconds",
                0,
                new ConfigDescription(
                    "Seconds of remaining protection lost on each protected death when AllowTimerResetOnDeath is false. Zero preserves the remaining window. Ignored when reset is allowed.",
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

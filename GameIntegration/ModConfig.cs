using BepInEx.Configuration;

namespace ConfigurableNoSkillDrain
{
    internal sealed class ModConfig
    {
        public ConfigEntry<bool> AllowTimerResetOnDeath { get; }
        public ConfigEntry<int> ProtectionDurationSeconds { get; }

        public ModConfig(ConfigFile configFile)
        {
            AllowTimerResetOnDeath = configFile.Bind(
                "Protection",
                "AllowTimerResetOnDeath",
                false,
                "Allow deaths to reset the No Skill Drain timer and restart its full duration, as in vanilla."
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

using BepInEx.Configuration;

namespace ConfigurableNoSkillDrain
{
    internal sealed class ModConfig
    {
        public ConfigEntry<bool> PreventRefresh { get; }
        public ConfigEntry<int> ProtectionDurationSeconds { get; }

        public ModConfig(ConfigFile configFile)
        {
            PreventRefresh = configFile.Bind(
                "Protection",
                "PreventRefresh",
                true,
                "Do not restart an existing No Skill Drain protection window after another protected death."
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

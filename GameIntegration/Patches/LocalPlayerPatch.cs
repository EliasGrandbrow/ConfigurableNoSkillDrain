using HarmonyLib;

namespace ConfigurableNoSkillDrain
{
    /// <summary>Applies the configured protection duration when the game selects the local character.</summary>
    [HarmonyPatch(typeof(Player), nameof(Player.SetLocalPlayer))]
    internal static class LocalPlayerPatch
    {
        private static void Postfix(Player __instance)
        {
            var modConfig = Plugin.ModConfig;
            if (__instance == Player.m_localPlayer && modConfig != null)
            {
                __instance.m_hardDeathCooldown = modConfig.ProtectionDurationSeconds.Value;
            }
        }
    }
}

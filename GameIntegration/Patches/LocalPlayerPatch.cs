using HarmonyLib;

namespace ConfigurableNoSkillDrain
{
    /// <summary>Applies the configured protection duration when the game selects the local character.</summary>
    [HarmonyPatch(typeof(Player), nameof(Player.SetLocalPlayer))]
    internal static class LocalPlayerPatch
    {
        private static void Postfix(Player __instance)
        {
            if (__instance == Player.m_localPlayer)
            {
                Plugin.ModConfig?.ApplyDuration(__instance);
            }
        }
    }
}

using System;
using HarmonyLib;
using UnityEngine;

namespace ConfigurableNoSkillDrain
{
    /// <summary>Applies the configured timer behavior after a protected local death.</summary>
    [HarmonyPatch(typeof(Player), nameof(Player.OnDeath))]
    internal static class DeathPatch
    {
        private static void Prefix(Player __instance, out float? __state)
        {
            __state = null;
            var modConfig = Plugin.ModConfig;
            if (__instance != Player.m_localPlayer || modConfig == null || modConfig.AllowTimerResetOnDeath.Value)
            {
                return;
            }

            float timeSinceDeath = __instance.GetTimeSinceDeath();
            if (timeSinceDeath <= __instance.m_hardDeathCooldown)
            {
                __state = timeSinceDeath + modConfig.LostOnDeathSeconds.Value;
            }
        }

        private static Exception? Finalizer(Player __instance, float? __state, Exception? __exception)
        {
            if (__state.HasValue)
            {
                try
                {
                    __instance.SetTimeSinceDeath(__state.Value);
                }
                catch (Exception exception)
                {
                    // A restoration failure must not replace an exception raised by the original death handler.
                    Debug.LogException(exception);
                }
            }

            return __exception;
        }
    }
}

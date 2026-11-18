using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace ConfigurableNoSkillDrain
{
    /// <summary>Applies the configured timer behavior after a protected local death.</summary>
    [HarmonyPatch(typeof(Player), nameof(Player.OnDeath))]
    internal static class DeathPatch
    {
        private static readonly FieldInfo _deathTime = AccessTools.Field(typeof(Player), "m_timeSinceDeath")
            ?? throw new MissingFieldException("Player.m_timeSinceDeath");

        /// <summary>Checks the expected timer field before installing the patch.</summary>
        /// <exception cref="InvalidOperationException">The installed game's timer field is not a float.</exception>
        internal static void ValidateGameApi()
        {
            if (_deathTime.FieldType != typeof(float))
            {
                throw new InvalidOperationException("Player.m_timeSinceDeath must be a float.");
            }
        }

        private static void Prefix(Player __instance, out float? __state)
        {
            __state = null;
            var modConfig = Plugin.ModConfig;
            if (__instance != Player.m_localPlayer || modConfig == null)
            {
                return;
            }

            float timeSinceDeath = (float)_deathTime.GetValue(__instance);
            if (timeSinceDeath <= __instance.m_hardDeathCooldown)
            {
                __state = modConfig.TimerResetOnDeath.Value switch
                {
                    TimerResetMode.Reset => null,
                    TimerResetMode.Preserve => timeSinceDeath,
                    TimerResetMode.ReduceRemaining => timeSinceDeath + modConfig.DeathReductionSeconds.Value,
                    _ => throw new ArgumentOutOfRangeException(nameof(modConfig.TimerResetOnDeath)),
                };
            }
        }

        private static Exception? Finalizer(Player __instance, float? __state, Exception? __exception)
        {
            if (__state.HasValue)
            {
                try
                {
                    _deathTime.SetValue(__instance, __state.Value);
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

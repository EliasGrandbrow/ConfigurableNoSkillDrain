using System;
using System.Reflection;
using HarmonyLib;

namespace ConfigurableNoSkillDrain
{
    internal static class PlayerExtensions
    {
        private static readonly FieldInfo _timeSinceDeathField = AccessTools.Field(typeof(Player), "m_timeSinceDeath")
            ?? throw new MissingFieldException("Player.m_timeSinceDeath");

        /// <summary>Checks timer-field compatibility before installing gameplay patches.</summary>
        public static void ValidateGameApi()
        {
            if (_timeSinceDeathField.FieldType != typeof(float))
            {
                throw new InvalidOperationException("Player.m_timeSinceDeath must be a float.");
            }
        }

        public static float GetTimeSinceDeath(this Player player)
        {
            return (float)_timeSinceDeathField.GetValue(player);
        }

        public static void SetTimeSinceDeath(this Player player, float value)
        {
            _timeSinceDeathField.SetValue(player, value);
        }
    }
}

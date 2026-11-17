using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;

namespace FixedNoSkillDrain
{
    /// <summary>Skips only the death-timer reset when the local player is already protected.</summary>
    [HarmonyPatch(typeof(Player), nameof(Player.OnDeath))]
    internal static class DeathPatch
    {
        private static readonly FieldInfo _deathTime = AccessTools.Field(typeof(Player), "m_timeSinceDeath")
            ?? throw new MissingFieldException("Player.m_timeSinceDeath");
        private static readonly AccessTools.FieldRef<Player, float> _timeSinceDeath = AccessTools.FieldRefAccess<Player, float>(
            _deathTime.Name
        );
        private static readonly MethodInfo _resetDeathTimer = AccessTools.Method(typeof(DeathPatch), nameof(ResetDeathTimer));

        /// <summary>Checks the expected timer field before installing the patch.</summary>
        /// <exception cref="InvalidOperationException">The installed game's timer field is not a float.</exception>
        internal static void ValidateGameApi()
        {
            if (_deathTime.FieldType != typeof(float))
            {
                throw new InvalidOperationException("Player.m_timeSinceDeath must be a float.");
            }
        }

        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            var code = new List<CodeInstruction>(instructions);
            CodeInstruction? reset = null;
            int resetCount = 0;
            foreach (var instruction in code)
            {
                if (instruction.opcode == OpCodes.Stfld && Equals(instruction.operand, _deathTime))
                {
                    reset = instruction;
                    resetCount++;
                }
            }

            if (resetCount != 1 || reset == null)
            {
                throw new InvalidOperationException($"Expected exactly one Player.OnDeath timer reset; found {resetCount}.");
            }

            // Keep the original instruction's labels and exception blocks. Both operations consume (Player, float).
            reset.opcode = OpCodes.Call;
            reset.operand = _resetDeathTimer;
            return code;
        }

        private static void ResetDeathTimer(Player player, float resetValue)
        {
            if (player == Player.m_localPlayer && _timeSinceDeath(player) <= player.m_hardDeathCooldown)
            {
                return;
            }

            _timeSinceDeath(player) = resetValue;
        }
    }
}

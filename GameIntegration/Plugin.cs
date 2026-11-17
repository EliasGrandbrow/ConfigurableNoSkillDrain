using System;
using BepInEx;
using HarmonyLib;

namespace NoNoSkillDrainReset
{
    /// <summary>Prevents protected deaths from restarting the existing No Skill Drain window.</summary>
    [BepInPlugin(Id, "No NoSkillDrain Reset", BuildInfo.Version)]
    public sealed class Plugin : BaseUnityPlugin
    {
        /// <summary>Stable BepInEx identifier and Harmony patch owner for this independent plugin.</summary>
        public const string Id = "zortnag.nonoskilldrainreset";
        private Harmony? _harmony;

        private void Awake()
        {
            try
            {
                DeathPatch.ValidateGameApi();
                _harmony = new Harmony(Id);
                _harmony.PatchAll(typeof(Plugin).Assembly);
                Logger.LogInfo($"No NoSkillDrain Reset {BuildInfo.Version} loaded.");
            }
            catch (Exception exception)
            {
                _harmony?.UnpatchSelf();
                enabled = false;
                Logger.LogError("No NoSkillDrain Reset could not initialize; vanilla behavior remains enabled. " + exception);
            }
        }

        private void OnDestroy()
        {
            _harmony?.UnpatchSelf();
        }
    }
}

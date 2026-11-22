using System;
using BepInEx;
using HarmonyLib;

namespace ConfigurableNoSkillDrain
{
    /// <summary>Configures No Skill Drain duration and whether protected deaths restart its timer.</summary>
    [BepInPlugin(Id, "Configurable No Skill Drain", BuildInfo.Version)]
    public sealed class Plugin : BaseUnityPlugin
    {
        /// <summary>Stable BepInEx identifier and Harmony patch owner for this independent plugin.</summary>
        public const string Id = "zortnag.configurablenoskilldrain";
        internal static ModConfig? ModConfig { get; private set; }
        private Harmony? _harmony;

        private void Awake()
        {
            try
            {
                ModConfig = new ModConfig(Config);
                PlayerExtensions.ValidateGameApi();
                _harmony = new Harmony(Id);
                _harmony.PatchAll(typeof(Plugin).Assembly);
                Logger.LogInfo($"Configurable No Skill Drain {BuildInfo.Version} loaded.");
            }
            catch (Exception exception)
            {
                _harmony?.UnpatchSelf();
                enabled = false;
                Logger.LogError("Configurable No Skill Drain could not initialize; vanilla behavior remains enabled. " + exception);
            }
        }

        private void OnDestroy()
        {
            _harmony?.UnpatchSelf();
        }
    }
}

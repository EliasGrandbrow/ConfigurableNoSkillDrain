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
                _ = new Terminal.ConsoleCommand(
                    "configurablenoskilldrain",
                    "reload - reload protection settings from disk",
                    ReloadSettings
                );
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

        private void ReloadSettings(Terminal.ConsoleEventArgs args)
        {
            if (args.Args.Length != 2 || !string.Equals(args.Args[1], "reload", StringComparison.OrdinalIgnoreCase))
            {
                args.Context.AddString("Usage: configurablenoskilldrain reload");
                return;
            }
            if (!enabled || ModConfig == null)
            {
                args.Context.AddString("Configurable No Skill Drain is not active.");
                return;
            }
            try
            {
                Config.Reload();
                if (Player.m_localPlayer)
                {
                    Player.m_localPlayer.m_hardDeathCooldown = ModConfig.ProtectionDurationSeconds.Value;
                }
                args.Context.AddString("No Skill Drain settings reloaded.");
            }
            catch (Exception exception)
            {
                Logger.LogError("Could not reload protection settings. " + exception);
                args.Context.AddString("Could not reload settings. See the BepInEx log.");
            }
        }
    }
}

using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace Cjayride.BiomeProgression
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PluginGuid = "cjayride.BiomeProgression";
        public const string PluginName = "Biome Progression";
        public const string PluginVersion = "1.0.0";

        internal static ManualLogSource Log;

        private void Awake()
        {
            Log = Logger;
            Settings.Bind(Config);
            var harmony = new Harmony(PluginGuid);
            harmony.PatchAll();
            Logger.LogInfo("Biome progression: personal boss keys gate Ashlands/Deep North ticks and portal destinations.");
        }

        private void Update()
        {
            HazardTick.Tick();
        }
    }
}

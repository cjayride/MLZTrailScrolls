using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace Cjayride.MLZTrailScrolls
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PluginGuid = "cjayride.MLZTrailScrolls";
        public const string PluginName = "MLZ Trail Scrolls";
        public const string PluginVersion = "1.2.5";

        internal static ManualLogSource Log;

        private void Awake()
        {
            Log = Logger;
            TrailRecipeCosts.Bind(Config);
            var harmony = new Harmony(PluginGuid);
            harmony.PatchAll();
            HaldorOfferSell.PatchTradersExtended(harmony);
            TrailRecipeCostRetry.Start(this);
            Logger.LogInfo("MLZ trail scrolls: craft offerings, sell to Haldor, use scroll to pin the nearest boss site.");
        }
    }
}
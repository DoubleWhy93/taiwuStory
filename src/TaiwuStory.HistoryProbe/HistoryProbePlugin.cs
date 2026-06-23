using HarmonyLib;
using TaiwuModdingLib.Core.Plugin;
using UnityEngine;

namespace TaiwuStory.HistoryProbe
{
    [PluginConfig("Taiwu Story", "taiwu-story", "0.2.0")]
    public sealed class HistoryProbePlugin : TaiwuRemakePlugin
    {
        private Harmony _harmony;

        public override void Initialize()
        {
            HistoryProbeRuntime.Initialize(ModIdStr);
            _harmony = new Harmony("taiwu-story.history-probe");
            _harmony.PatchAll(typeof(HistoryProbePlugin).Assembly);
            Debug.Log("[TaiwuStory] Initialized.");
        }

        public override void Dispose()
        {
            HistoryProbeRuntime.Dispose();
            _harmony?.UnpatchSelf();
            _harmony = null;
        }
    }
}

using System.Reflection;
using Game.Views.CharacterMenu;
using HarmonyLib;
using GameData.GameDataBridge;

namespace TaiwuStory.HistoryProbe
{
    internal static class HistoryProbeRuntime
    {
        private static StoryGenerationManager _manager;
        private static ModSettingsStore _settingsStore;

        internal static void Initialize(string modId)
        {
            FrameWork.ModSystem.ModInfoWithDisplayData modInfo = ModManager.GetModInfo(modId);
            _settingsStore = ModSettingsStore.FromPluginAssembly(modInfo?.DirectoryName);
            _manager = new StoryGenerationManager(_settingsStore);
        }

        internal static void Dispose()
        {
            _manager = null;
            _settingsStore = null;
        }

        internal static void Attach(ViewCharacterMenuLifeRecords view)
        {
            var panel = view.GetComponent<HistoryProbePanel>() ?? view.gameObject.AddComponent<HistoryProbePanel>();
            panel.Attach(view, _manager, _settingsStore);
            FieldInfo field = AccessTools.Field(typeof(UI_CharacterMenuSubPageBase), "_charId");
            if (field != null) panel.SetCharacter((int)field.GetValue(view));
        }

        internal static void SetCharacter(ViewCharacterMenuLifeRecords view, int characterId)
        {
            view.GetComponent<HistoryProbePanel>()?.SetCharacter(characterId);
        }

        internal static void Hide(ViewCharacterMenuLifeRecords view)
        {
            view.GetComponent<HistoryProbePanel>()?.CloseWindows();
        }
    }

    [HarmonyPatch(typeof(ViewCharacterMenuLifeRecords), "OnInit")]
    internal static class HistoryPageInitPatch
    {
        [HarmonyPostfix] private static void Postfix(ViewCharacterMenuLifeRecords __instance) => HistoryProbeRuntime.Attach(__instance);
    }

    [HarmonyPatch(typeof(GlobalOperations), nameof(GlobalOperations.EnterNewWorld))]
    internal static class EnterNewWorldArchivePatch
    {
        [HarmonyPrefix] private static void Prefix(sbyte archiveId) => TaiwuArchiveIdentity.Capture(archiveId);
    }

    [HarmonyPatch(typeof(GlobalOperations), nameof(GlobalOperations.LoadWorld))]
    internal static class LoadWorldArchivePatch
    {
        [HarmonyPrefix] private static void Prefix(sbyte archiveId) => TaiwuArchiveIdentity.Capture(archiveId);
    }

    [HarmonyPatch(typeof(UI_CharacterMenuSubPageBase), nameof(UI_CharacterMenuSubPageBase.SetCharId))]
    internal static class HistoryPageCharacterPatch
    {
        [HarmonyPostfix]
        private static void Postfix(UI_CharacterMenuSubPageBase __instance, int charId)
        {
            if (__instance is ViewCharacterMenuLifeRecords view) HistoryProbeRuntime.SetCharacter(view, charId);
        }
    }

    [HarmonyPatch(typeof(ViewCharacterMenuLifeRecords), "OnDisable")]
    internal static class HistoryPageDisablePatch
    {
        [HarmonyPostfix] private static void Postfix(ViewCharacterMenuLifeRecords __instance) => HistoryProbeRuntime.Hide(__instance);
    }
}

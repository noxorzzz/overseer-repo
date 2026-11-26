#region

using HarmonyLib;

#endregion

namespace Overseer.Patches.Systems;

[HarmonyPatch(typeof(LoadingUI))]
internal static class LoadingUIPatch
{
    [HarmonyPostfix]
    [HarmonyPatch("StartLoading")]
    private static void StartLoadingPatch(LoadingUI __instance)
    {
        Overseer.IsLevelLoaded.SetFalse();
        Overseer.GameManager.IsGameLoading = true;
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(LoadingUI), "StopLoading")]
    private static void StopLoadingPatch(LoadingUI __instance)
    {
        Overseer.IsLevelLoaded.SetTrue();
        Overseer.GameManager.IsGameLoading = false;
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(LoadingUI), "LevelAnimationStart")]
    private static void LevelAnimationStartPatch(LoadingUI __instance)
    {
        if (Overseer.Settings.Preferences.SkipLoading.Value) __instance.debugDisableLevelAnimation = true;
    }
}
#region

using HarmonyLib;

#endregion

namespace Overseer.Patches.Systems;

[HarmonyPatch(typeof(RunManager))]
internal static class RunManagerPatch
{
    [HarmonyPrefix]
    [HarmonyPatch("ChangeLevel")]
    private static bool ChangeLevelPrefixPatch(RunManager __instance, bool _levelFailed,
        RunManager.ChangeLevelType _changeLevelType)
    {
        return !_levelFailed || !Overseer.ArenaManager.DisableGameOver.Value;
    }

    [HarmonyPostfix]
    [HarmonyPatch("ChangeLevel")]
    private static void ChangeLevelPostfixPatch(
        RunManager __instance,
        bool _completedLevel,
        bool _levelFailed,
        RunManager.ChangeLevelType _changeLevelType
    )
    {
        Overseer.EventLog.GameEvents.ChangeLevel(_completedLevel, _levelFailed, _changeLevelType);

        if (Overseer.GameManager.NextLevelNumberOverride > 0)
        {
            __instance.levelsCompleted = Overseer.GameManager.NextLevelNumberOverride - 1;
            SemiFunc.StatSetRunLevel(__instance.levelsCompleted);

            Overseer.GameManager.NextLevelNumberOverride = 0;
        }
        else if (Overseer.GameManager.CustomLevelNumber.Value > 0)
        {
            __instance.levelsCompleted = Overseer.GameManager.CustomLevelNumber.Value - 1;
            SemiFunc.StatSetRunLevel(__instance.levelsCompleted);
        }
    }
}
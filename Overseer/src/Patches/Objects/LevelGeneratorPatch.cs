#region

using System.Linq;
using HarmonyLib;

#endregion

namespace Overseer.Patches.Objects;

[HarmonyPatch(typeof(LevelGenerator))]
internal static class LevelGeneratorPatch
{
    [HarmonyPrefix]
    [HarmonyPatch("Start")]
    private static void StartPatch(LevelGenerator __instance)
    {
        if (Overseer.GameManager.ModuleOverride.Value == "")
        {
            __instance.DebugModule = null;
        }
        else
        {
            var customModule = Overseer.ObjectManager.LoadedModules.Value.FirstOrDefault(module => module.PrefabName == Overseer.GameManager.ModuleOverride.Value);
            __instance.DebugModule = customModule;

            switch ((Module.Type)Overseer.GameManager.OverrideModuleType.Value)
            {
                case Module.Type.Normal:
                    LevelGenerator.Instance.DebugNormal = true;
                    break;
                case Module.Type.Passage:
                    LevelGenerator.Instance.DebugPassage = true;
                    break;
                case Module.Type.DeadEnd:
                case Module.Type.Extraction:
                    LevelGenerator.Instance.DebugDeadEnd = true;
                    break;
            }
        }

        if (Overseer.ArenaManager.DisableEnemies.Value) LevelGenerator.Instance.DebugNoEnemy = true;

        if (Overseer.GameManager.NextLevelOverride)
        {
            // The user manually switched to a level so we ignore the override here
            RunManager.instance.levelCurrent = Overseer.GameManager.NextLevelOverride;
            Overseer.GameManager.NextLevelOverride = null;
        }

        LevelGenerator.Instance.DebugLevelSize = Overseer.GameManager.CustomLevelSize.Value > 0
            ? Overseer.GameManager.CustomLevelSize.Value
            : 1;

        LevelGenerator.Instance.DebugAmount = Overseer.GameManager.CustomModuleAmount.Value;

        ValuableDirector.instance.valuableDebug =
            (ValuableDirector.ValuableDebug)Overseer.GameManager.CustomValuableSpawns.Value;
    }
}
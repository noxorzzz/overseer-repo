#region

using HarmonyLib;

#endregion

namespace Overseer.Patches.Systems;

[HarmonyPatch(typeof(LevelGenerator))]
internal static class LevelGeneratorPatch
{
    [HarmonyPostfix]
    [HarmonyPatch("EnemySetup")]
    private static void EnemySetupPatch(LevelGenerator __instance)
    {
        Overseer.ObjectManager.InvokeObjectsChanged();
    }
}
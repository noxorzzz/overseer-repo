#region

using HarmonyLib;

#endregion

namespace Overseer.Patches.Objects;

[HarmonyPatch(typeof(WorldSpaceUIValueLost))]
internal static class WorldSpaceUIValueLostPatch
{
    [HarmonyPostfix]
    [HarmonyPatch("Start")]
    private static void StartPatch(WorldSpaceUIValueLost __instance)
    {
        if (Overseer.GameManager.EnemyValueLostInstances.Contains(__instance))
        {
            __instance.text.text = $"-{__instance.value} HP";
            __instance.scale *= 2f;
            __instance.transform.localScale = __instance.scale;
        }
    }
}
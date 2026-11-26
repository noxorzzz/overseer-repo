#region

using HarmonyLib;
using UnityEngine;

#endregion

namespace Overseer.Patches.Objects;

[HarmonyPatch(typeof(EnemyStateInvestigate))]
internal static class EnemyStateInvestigatePatch
{
    [HarmonyPrefix]
    [HarmonyPatch("SetRPC")]
    private static void SetRPCPatch(EnemyStateInvestigate __instance, Vector3 position)
    {
        Overseer.Visualization.EnemyGizmos.NoiseVisualizerUpdate(__instance, position);
        Overseer.EventLog.EntityEvents.Investigating(__instance, position);
    }
}
#region

using HarmonyLib;
using UnityEngine.AI;

#endregion

namespace Overseer.Patches.Systems;

[HarmonyPatch(typeof(NavMeshBuilder))]
public class NavMeshBuilderPatch
{
    [HarmonyPostfix]
    [HarmonyPatch("UpdateNavMeshData")]
    private static void UpdateNavMeshDataPatch()
    {
        Overseer.Visualization.NavMeshVisualizer.Refresh();
    }

    [HarmonyPostfix]
    [HarmonyPatch("UpdateNavMeshDataAsync")]
    private static void UpdateNavMeshDataAsyncPatch()
    {
        Overseer.Visualization.NavMeshVisualizer.Refresh();
    }
}
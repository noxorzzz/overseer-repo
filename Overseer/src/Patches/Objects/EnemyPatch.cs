#region

using HarmonyLib;
using UnityEngine;

#endregion

namespace Overseer.Patches.Objects;

[HarmonyPatch(typeof(Enemy))]
internal static class EnemyPatch
{
    [HarmonyPostfix]
    [HarmonyPatch("EnemyTeleportedRPC")]
    private static void StartPatch(Enemy __instance, Vector3 teleportPosition)
    {
        Overseer.EventLog.EntityEvents.Teleport(__instance.EnemyParent, teleportPosition);
    }
}
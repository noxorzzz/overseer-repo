#region

using HarmonyLib;
using UnityEngine;

#endregion

namespace Overseer.Patches.Objects;

[HarmonyPatch(typeof(CursorManager))]
internal static class CursorManagerPatch
{
    [HarmonyPostfix]
    [HarmonyPatch("Unlock")]
    private static void UnlockPatch(CursorManager __instance, float _time)
    {
        if (Overseer.Interface.IsOpen()) Cursor.visible = true;
    }
}
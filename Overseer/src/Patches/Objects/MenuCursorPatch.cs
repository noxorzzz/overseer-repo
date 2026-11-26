#region

using HarmonyLib;

#endregion

namespace Overseer.Patches.Objects;

[HarmonyPatch(typeof(MenuCursor))]
internal static class MenuCursorPatch
{
    [HarmonyPostfix]
    [HarmonyPatch("Update")]
    private static void UpdatePatch(MenuCursor __instance)
    {
        if (Overseer.Interface.IsOpen()) __instance.mesh.SetActive(false);
    }
}
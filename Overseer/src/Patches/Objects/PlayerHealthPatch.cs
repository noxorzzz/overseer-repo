#region

using HarmonyLib;

#endregion

namespace Overseer.Patches.Objects;

[HarmonyPatch(typeof(PlayerHealth))]
internal static class PlayerHealthPatch
{
}
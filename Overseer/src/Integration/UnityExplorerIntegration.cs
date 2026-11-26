#region

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using BepInEx.Bootstrap;
using HarmonyLib;
using Overseer.Util;
using UnityExplorer;
using UniverseLib.UI;

#endregion

namespace Overseer.Integration;

public static class UnityExplorerIntegration
{
    internal static bool IsOpen;

    private static bool IsEnabled => Chainloader.PluginInfos.ContainsKey("com.sinai.unityexplorer");
    private static readonly UnityExplorerBlocker blocker = new();

    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
    internal static void CloseUI()
    {
        if (!IsEnabled) return;

        CloseUIInternal();
    }

    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
    internal static void PatchFunctions(Harmony harmony)
    {
        if (!IsEnabled) return;

        PatchFunctionsInternal(harmony);
    }

    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
    internal static void SetUIActivePatch(string id, bool active)
    {
        if (!IsEnabled) return;

        OnOpenUIInternal(id, active);
    }

    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
    private static void CloseUIInternal()
    {
        // If this is called before the UE window is registered it will throw an error
        try
        {
            UniversalUI.SetUIActive(ExplorerCore.GUID, false);
        }
        catch (ArgumentException)
        {
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
    private static void PatchFunctionsInternal(Harmony harmony)
    {
        harmony.Patch(
            typeof(UniversalUI).GetMethod("SetUIActive"),
            prefix: new HarmonyMethod(
                typeof(UnityExplorerIntegration)
                    .GetMethod(nameof(SetUIActivePatch), bindingAttr: BindingFlags.NonPublic | BindingFlags.Static)
            )
        );
    }

    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
    private static void OnOpenUIInternal(string id, bool active)
    {
        if (ExplorerCore.GUID == id)
        {
            if (Overseer.Settings.Preferences.UnityExplorerMouseFix.Value)
            {
                ImpUtils.Interface.ToggleCursorState(active);
            }

            if (active)
            {
                Overseer.Interface.Close(false);
                Overseer.InputBlocker.Block(blocker);

                Overseer.InputBindings.BaseMap.Freecam.Disable();
                Overseer.InputBindings.BaseMap.Minimap.Disable();
                Overseer.InputBindings.BaseMap.Minicam.Disable();
                Overseer.InputBindings.BaseMap.Teleport.Disable();
                Overseer.InputBindings.BaseMap.TapeMeasure.Disable();
            }
            else
            {
                Overseer.InputBlocker.Unblock(blocker);

                Overseer.InputBindings.BaseMap.Freecam.Enable();
                Overseer.InputBindings.BaseMap.Minimap.Enable();
                Overseer.InputBindings.BaseMap.Minicam.Enable();
                Overseer.InputBindings.BaseMap.Teleport.Enable();
                Overseer.InputBindings.BaseMap.TapeMeasure.Enable();
            }

            IsOpen = active;
        }
    }
}

internal class UnityExplorerBlocker;
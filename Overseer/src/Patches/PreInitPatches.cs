#region

using System.IO;
using HarmonyLib;
using Overseer.Core;
using Overseer.Util;
using TMPro;
using UnityEngine;

#endregion

namespace Overseer.Patches;

internal static class PreInitPatches
{
    [HarmonyPostfix]
    [HarmonyPatch(typeof(BuildName), "Start")]
    private static void StartPatch(BuildName __instance)
    {
        __instance.GetComponent<TextMeshProUGUI>().text += $" (Overseer v{LCMPluginInfo.PLUGIN_VERSION})";
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(PlayerAvatar), "Start")]
    private static void StartPatch(PlayerAvatar __instance)
    {
        // Ignore if avatar isn't local avatar
        if (!PlayerAvatar.instance || !Overseer.IsOverseerInitialized) return;

        if (RunManager.instance.levelCurrent == RunManager.instance.levelMainMenu)
        {
            if (!Overseer.IsOverseerLaunched)
            {
                if (!ImpUtils.RunSafe(Overseer.Launch, "Overseer startup failed")) Overseer.DisableOverseer();
            }
            else
            {
                Overseer.EnableOverseer();
            }
        }
        else if (RunManager.instance.levelCurrent == RunManager.instance.levelLobbyMenu)
        {
            if (SemiFunc.IsMultiplayer())
            {
                Overseer.Networking.RequestOverseerAccess();
            }
            else
            {
                // Fixes overseer being disabled when using a mod that can enable the lobby menu in singleplayer
                // Example: https://thunderstore.io/c/repo/p/Dev1A3/LobbyImprovements_REPO/
                Overseer.Networking.OnAuthenticateResponse();
            }
        }
    }

    private static bool hasAutoLoaded;

    [HarmonyPatch(typeof(RunManager), "Awake")]
    [HarmonyPrefix]
    private static void AwakeRunManagerPatch(RunManager __instance)
    {
        var autoLaunch = Overseer.Settings.Preferences.QuickloadAutoLaunch.Value;
        
        if (!autoLaunch || hasAutoLoaded) return;
        
        __instance.levelCurrent = __instance.levelMainMenu;
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(MainMenuOpen), "Awake")]
    private static void AwakePlayerAvatarPatch(MainMenuOpen __instance)
    {
        if (hasAutoLoaded) return;
        hasAutoLoaded = true;

        var autoLaunch = Overseer.Settings.Preferences.QuickloadAutoLaunch.Value;
        var mode = Overseer.Settings.Preferences.QuickloadLaunchMode.Value;

        if (!autoLaunch) return;

        string saveFilePath = $"{Application.persistentDataPath}/saves/{ImpConstants.OverseerSaveFile}/{ImpConstants.OverseerSaveFile}.es3";
        if (!File.Exists(saveFilePath))
            StatsManager.instance.SaveGame(ImpConstants.OverseerSaveFile);
        
        if (mode == LaunchMode.Singleplayer)
        {
            __instance.MainMenuSetState((int)MainMenuOpen.MainMenuGameModeState.SinglePlayer);
            SemiFunc.MenuActionSingleplayerGame(ImpConstants.OverseerSaveFile);
        }

        if (mode == LaunchMode.Multiplayer)
        {
            __instance.MainMenuSetState((int)MainMenuOpen.MainMenuGameModeState.MultiPlayer);
            SemiFunc.MenuActionHostGame(ImpConstants.OverseerSaveFile);
        }
    }
}

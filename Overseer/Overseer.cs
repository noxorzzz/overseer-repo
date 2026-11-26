#region

using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using Overseer.Console;
using Overseer.Console.Registries;
using Overseer.Core;
using Overseer.Core.EventLogging;
using Overseer.Core.Input;
using Overseer.Core.Lifecycle;
using Overseer.Core.Portal;
using Overseer.Core.Scripts;
using Overseer.Integration;
using Overseer.Interface.ConsoleUI;
using Overseer.Interface.OverseerUI;
using Overseer.Interface.MapUI;
using Overseer.Networking;
using Overseer.Patches;
using Overseer.Util;
using Librarium.Binding;
using UnityEngine;
using ImpSettings = Overseer.Core.ImpSettings;

#endregion

namespace Overseer;

[BepInDependency("com.rune580.reposteamnetworking")]
[BepInDependency("giosuel.Librarium")]
[BepInDependency("com.sinai.universelib", BepInDependency.DependencyFlags.SoftDependency)]
[BepInDependency("com.sinai.unityexplorer", BepInDependency.DependencyFlags.SoftDependency)]
[BepInPlugin(LCMPluginInfo.PLUGIN_GUID, LCMPluginInfo.PLUGIN_NAME, LCMPluginInfo.PLUGIN_VERSION)]
public class Overseer : BaseUnityPlugin
{
    private static Harmony Harmony;
    private static ManualLogSource Log;
    private static ConfigFile configFile;

    /*
     * Relays to vanilla singletons. This makes tracking Overseer singleton access easier.
     */
    internal static MenuManager MenuManager => MenuManager.instance;
    internal static PlayerAvatar Player => PlayerAvatar.instance;
    internal static GameDirector GameDirector => GameDirector.instance;

    /*
     * Preload systems. Instantiated when Overseer is initialized (Stage 1).
     */
    internal static ImpSettings Settings { get; private set; }
    internal static ImpOutput IO { get; private set; }
    internal static ImpNetworking Networking { get; set; }
    internal static StartupManager StartupManager { get; private set; }
    internal static PortalManager PortalManager { get; private set; }
    internal static ConsoleManager ConsoleManager { get; private set; }

    /*
     * Lifecycle systems. Instantiated when Overseer is launched (Stage 2).
     */
    internal static Core.Lifecycle.GameManager GameManager { get; private set; }
    internal static ObjectManager ObjectManager { get; private set; }
    internal static PlayerManager PlayerManager { get; private set; }
    internal static ArenaManager ArenaManager { get; private set; }
    internal static Visualization Visualization { get; private set; }
    internal static ImpEventLog EventLog { get; private set; }
    internal static InputBlocker InputBlocker { get; private set; }

    /*
     * Overseer game objects and world-space managers. Instantiated when Overseer is launched (Stage 2).
     */
    internal static ImpMap Map { get; private set; }
    internal static ImpFreecam Freecam { get; private set; }
    internal static ImpNightVision NightVision { get; private set; }
    internal static TapeMeasure TapeMeasure { get; private set; }
    internal static ImpInputBindings InputBindings { get; private set; }
    internal static PositionIndicator PositionIndicator { get; private set; }
    internal static ImpInterfaceManager Interface { get; private set; }
    internal static WaypointManager WaypointManager { get; private set; }

    /// <summary>
    ///     Set to true when Overseer is initialized (Stage 1).
    /// </summary>
    internal static bool IsOverseerInitialized { get; private set; }

    /// <summary>
    ///     Set to true when Overseer is launched (Stage 2) and ready to serve API calls.
    /// </summary>
    internal static bool IsOverseerLaunched { get; private set; }

    /// <summary>
    ///     Set to true when Overseer is launched and overseer access is currently granted.
    /// </summary>
    internal static ImpBinaryBinding IsOverseerEnabled { get; private set; }

    /// <summary>
    ///     Binding that indicates whether the game has finished loading the current level.
    ///     Triggers after every call to <see cref="LoadingUI.StartLoading" /> and <see cref="LoadingUI.StopLoading" />.
    /// </summary>
    internal static ImpBinaryBinding IsLevelLoaded { get; private set; }

    /// <summary>
    ///     Binding that indicates whether the currently loaded level is a game level and not the main menu or lobby.
    ///     Is updated every time <see cref="IsLevelLoaded" /> is udpated.
    /// </summary>
    internal static IBinding<bool> IsGameLevel { get; private set; }

    internal static GameObject GameObject { get; private set; }

    /// <summary>
    ///     A reference to the currently active camera.
    ///     Can be null during level loading.
    /// </summary>
    internal static ImpBinding<Camera> ActiveCamera;

    /// <summary>
    ///     Overseer initialization (Stage 1)
    ///     This happens as soon as BepInEx loads the Overseer plugin.
    /// </summary>
    private void Awake()
    {
        configFile = Config;
        Log = Logger;

        IsLevelLoaded = new ImpBinaryBinding(false);
        IsGameLevel = new ImpExternalBinding<bool, bool>(Core.Lifecycle.GameManager.IsGameLevel, IsLevelLoaded);
        IsOverseerEnabled = new ImpBinaryBinding(false);

        Settings = new ImpSettings(Config);
        IsLevelLoaded.OnUpdate += OnLevelLoaded;

        IO = new ImpOutput(Log);
        StartupManager = new StartupManager();
        Networking = new ImpNetworking();
        PortalManager = new PortalManager();

        if (!ImpAssets.Load()) return;

        Harmony = new Harmony(LCMPluginInfo.PLUGIN_VERSION);
        PreLaunchPatches();

        IsOverseerInitialized = true;
        IO.LogInfo("[INIT] Overseer has been successfully initialized \\o/");
    }

    /// <summary>
    ///     Overseer launch (Stage 2)
    ///     This is executed after Overseer access has been granted by the host.
    /// </summary>
    internal static void Launch()
    {
        if (!IsOverseerInitialized || IsOverseerLaunched) return;

        GameObject = new GameObject("Overseer");
        DontDestroyOnLoad(GameObject);

        InputBlocker = new InputBlocker();
        InputBindings = new ImpInputBindings();

        // Re-instantiate settings to get rid of existing bindings
        // IsArenaLoaded = new ImpBinaryBinding(false);
        // Settings = new ImpSettings(configFile);

        // Register camera update when scene is loaded
        ActiveCamera = new ImpExternalBinding<Camera, bool>(() => Camera.main, IsLevelLoaded);

        IO.BindNotificationSettings(Settings);
        Networking.BindAllowClients(Settings.Preferences.AllowClients);

        Interface = ImpInterfaceManager.Create(Settings.Preferences.Theme, GameObject.transform);
        EventLog = new ImpEventLog();

        GameManager = ImpLifecycleObject.Create<Core.Lifecycle.GameManager>(
            GameObject.transform, IsLevelLoaded, ImpNetworking.ConnectedPlayers
        );
        ArenaManager = ImpLifecycleObject.Create<ArenaManager>(
            GameObject.transform, IsLevelLoaded, ImpNetworking.ConnectedPlayers
        );
        ObjectManager = ImpLifecycleObject.Create<ObjectManager>(
            GameObject.transform, IsLevelLoaded, ImpNetworking.ConnectedPlayers
        );
        PlayerManager = ImpLifecycleObject.Create<PlayerManager>(
            GameObject.transform, IsLevelLoaded, ImpNetworking.ConnectedPlayers
        );
        WaypointManager = ImpLifecycleObject.Create<WaypointManager>(
            GameObject.transform, IsLevelLoaded, ImpNetworking.ConnectedPlayers
        );
        ConsoleManager = ImpLifecycleObject.Create<ConsoleManager>(
            GameObject.transform, IsLevelLoaded, ImpNetworking.ConnectedPlayers
        );
        ConsoleSettingsRegistry.RegisterSettings(ConsoleManager, Settings);
        ConsoleActionRegistry.RegisterActions(ConsoleManager);

        Visualization = new Visualization(GameObject.transform, ObjectManager, configFile);

        Map = ImpScript.Create<ImpMap>(GameObject.transform);
        Freecam = ImpScript.Create<ImpFreecam>(GameObject.transform);
        NightVision = ImpScript.Create<ImpNightVision>(GameObject.transform);
        TapeMeasure = ImpScript.Create<TapeMeasure>(
            GameObject.transform, ImpAssets.TapeIndicatorObject
        );
        PositionIndicator = ImpScript.Create<PositionIndicator>(
            GameObject.transform, ImpAssets.PositionIndicatorObject
        );

        // Patch the rest of the functionality at the end to make sure all the dependencies of the static patch
        // functions are loaded
        Harmony.PatchAll();
        UnityExplorerIntegration.PatchFunctions(Harmony);

        IsOverseerLaunched = true;

        // Enable Overseer frontend if Overseer is enabled in the config
        if (Settings.Preferences.EnableOverseer.Value)
        {
            EnableOverseer();

            // Send scene update to ensure consistency in the UIs
            IsLevelLoaded.SetFalse();
        }
        else
        {
            DisableOverseer();
        }
    }


    internal static void DisableOverseer()
    {
        if (!IsOverseerLaunched || !IsOverseerEnabled.Value) return;

        IsOverseerEnabled.SetFalse();

        Interface.Close();
        PlayerManager.IsFlying.SetFalse();
        Freecam.IsFreecamEnabled.SetFalse();
        PositionIndicator.Deactivate();
        TapeMeasure.Deactivate();

        InputBindings.BaseMap.Disable();
        InputBindings.StaticMap.Disable();
        InputBindings.FreecamMap.Disable();
        InputBindings.InterfaceMap.Disable();
    }

    internal static void EnableOverseer()
    {
        if (!IsOverseerLaunched || IsOverseerEnabled.Value) return;
        IsOverseerEnabled.SetTrue();

        Settings.LoadAll();

        RegisterInterfaces();

        InputBindings.BaseMap.Enable();
        InputBindings.StaticMap.Enable();
        InputBindings.FreecamMap.Enable();
        InputBindings.InterfaceMap.Enable();
    }

    internal static void Unload()
    {
        if (!IsOverseerLaunched) return;

        Harmony.UnpatchSelf();
        Networking.Unload();

        DisableOverseer();
        PreLaunchPatches();

        Destroy(GameObject);

        IsOverseerLaunched = false;
    }

    internal static void Reload()
    {
        Unload();
        Launch();

        IO.Send("[SYS] Successfully reloaded Overseer.");
    }

    private static void OnLevelLoaded(bool isLoaded)
    {
        if (isLoaded) Settings.LoadAll();
    }

    private static void RegisterInterfaces()
    {
        Interface.OpenInterface.OnUpdate += openInterface =>
        {
            if (openInterface) PositionIndicator.Deactivate();
        };

        Interface.RegisterInterface<OverseerUI>(
            ImpAssets.OverseerUIObject,
            InputBindings.InterfaceMap.OverseerUI
        );
        Interface.RegisterInterface<ConsoleUI>(
            ImpAssets.ConsoleUIObject,
            InputBindings.InterfaceMap.SpawningUI
        );
        Interface.RegisterInterface<MapUI>(
            ImpAssets.MapUIObject,
            InputBindings.InterfaceMap.MapUI,
            canOpenBindings: IsGameLevel
        );
        Interface.RegisterInterface<MinimapSettings>(ImpAssets.MinimapSettingsObject);

        Interface.RefreshTheme();

        IO.LogInfo("[SYS] Overseer interfaces have been registered! \\o/");
    }

    private static void PreLaunchPatches()
    {
        Harmony.PatchAll(typeof(PreInitPatches));
    }
}
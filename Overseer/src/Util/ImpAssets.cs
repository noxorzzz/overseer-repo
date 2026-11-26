#region

using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;

#endregion

namespace Overseer.Util;

internal static class ImpAssets
{
    /*
     * UI Prefabs
     */
    internal static GameObject OverseerTooltipObject;

    internal static GameObject OverseerUIObject;
    internal static GameObject MapUIObject;
    internal static GameObject ConsoleUIObject;

    internal static GameObject LayerSelectorObject;
    internal static GameObject ComponentManagerObject;
    internal static GameObject MinimapOverlayObject;
    internal static GameObject MinimapSettingsObject;

    internal static GameObject ControlCenterWindowObject;
    internal static GameObject ObjectExplorerWindowObject;
    internal static GameObject InfoWindowObject;
    internal static GameObject LevelGenerationWindowObject;
    internal static GameObject EventLogWindowObject;
    internal static GameObject GameControlWindowObject;
    internal static GameObject RenderingWindowObject;
    internal static GameObject SaveEditorWindowObject;
    internal static GameObject TeleportationWindowObject;
    internal static GameObject VisualizationWindowObject;
    internal static GameObject PreferencesWindowObject;
    internal static GameObject PortalWindowObject;
    internal static GameObject UpgradesWindowObject;

    /*
     * Materials
     */
    internal static Material FresnelWhite;
    internal static Material FresnelBlue;
    internal static Material FresnelYellow;
    internal static Material FresnelGreen;
    internal static Material FresnelRed;
    internal static Material FresnelOrange;
    internal static Material WireframePurple;
    internal static Material WireframeOrange;
    internal static Material WireframeCyan;
    internal static Material WireframeAmaranth;
    internal static Material WireframeYellow;
    internal static Material WireframeGreen;
    internal static Material WireframeRed;
    internal static Material XRay;
    internal static Material ShiggyMaterial;
    internal static Material NavmeshMaterial;

    /*
     * Icons
     */
    internal static Sprite IconCommandAction;
    internal static Sprite IconCommandReload;
    internal static Sprite IconCommandSpawn;
    internal static Sprite IconCommandWindow;
    internal static Sprite IconCommandSetting;
    internal static Sprite IconVisualizer;
    internal static Sprite IconKillPlayer;
    internal static Sprite IconRevivePlayer;
    internal static Sprite IconGrabber;

    /*
     * Window Icons
     */
    internal static Sprite IconControlCenter;
    internal static Sprite IconEventLog;
    internal static Sprite IconGameControl;
    internal static Sprite IconLevelGeneration;
    internal static Sprite IconObjectExplorer;
    internal static Sprite IconPortal;
    internal static Sprite IconPreferences;
    internal static Sprite IconRendering;
    internal static Sprite IconTeleportation;
    internal static Sprite IconUpgrades;
    internal static Sprite IconVisualizers;

    /*
     * Other Prefabs
     */
    internal static GameObject PositionIndicatorObject;
    internal static GameObject TapeIndicatorObject;
    internal static GameObject WaypointOverlay;
    internal static GameObject ObjectInsightPanel;
    internal static GameObject WaypointBeacon;
    internal static GameObject LevelPoint;
    internal static GameObject EnemyStatus;

    /*
     * Audio Clips
     */
    internal static AudioClip ButtonClick;
    internal static AudioClip OpenClick;

    internal static AssetBundle OverseerAssets;

    internal static bool Load()
    {
        if (!LoadAssets())
        {
            Overseer.IO.LogInfo("[INIT] Failed to load one or more assets from assembly, aborting!");
            return false;
        }

        return true;
    }

    private static bool LoadAssets()
    {
        using (var assetBundleStream = LoadResource("Overseer.resources.assets.overseer_assets"))
        {
            OverseerAssets = AssetBundle.LoadFromStream(assetBundleStream);
        }

        if (OverseerAssets == null)
        {
            Overseer.IO.LogError("[INIT] Failed to load assets from assembly, aborting!");
            return false;
        }

        logBuffer = [];
        List<bool> loadResults =
        [
            LoadAsset(OverseerAssets, "Prefabs/UI/tooltip.prefab", out OverseerTooltipObject),
            LoadAsset(OverseerAssets, "Prefabs/UI/overseer_ui.prefab", out OverseerUIObject),
            LoadAsset(OverseerAssets, "Prefabs/UI/layer_selector.prefab", out LayerSelectorObject),
            LoadAsset(OverseerAssets, "Prefabs/UI/component_manager.prefab", out ComponentManagerObject),
            LoadAsset(OverseerAssets, "Prefabs/UI/map_ui.prefab", out MapUIObject),
            LoadAsset(OverseerAssets, "Prefabs/UI/minimap.prefab", out MinimapOverlayObject),
            LoadAsset(OverseerAssets, "Prefabs/UI/minimap_settings.prefab", out MinimapSettingsObject),
            LoadAsset(OverseerAssets, "Prefabs/UI/console_ui.prefab", out ConsoleUIObject),
            LoadAsset(OverseerAssets, "Prefabs/UI/Windows/control_center.prefab", out ControlCenterWindowObject),
            LoadAsset(OverseerAssets, "Prefabs/UI/Windows/info.prefab", out InfoWindowObject),
            LoadAsset(OverseerAssets, "Prefabs/UI/Windows/level_generation.prefab", out LevelGenerationWindowObject),
            LoadAsset(OverseerAssets, "Prefabs/UI/Windows/event_log.prefab", out EventLogWindowObject),
            LoadAsset(OverseerAssets, "Prefabs/UI/Windows/object_explorer.prefab", out ObjectExplorerWindowObject),
            LoadAsset(OverseerAssets, "Prefabs/UI/Windows/preferences.prefab", out PreferencesWindowObject),
            LoadAsset(OverseerAssets, "Prefabs/UI/Windows/portal.prefab", out PortalWindowObject),
            LoadAsset(OverseerAssets, "Prefabs/UI/Windows/upgrades.prefab", out UpgradesWindowObject),
            LoadAsset(OverseerAssets, "Prefabs/UI/Windows/rendering.prefab", out RenderingWindowObject),
            LoadAsset(OverseerAssets, "Prefabs/UI/Windows/save_editor.prefab", out SaveEditorWindowObject),
            LoadAsset(OverseerAssets, "Prefabs/UI/Windows/game_control.prefab", out GameControlWindowObject),
            LoadAsset(OverseerAssets, "Prefabs/UI/Windows/teleportation.prefab", out TeleportationWindowObject),
            LoadAsset(OverseerAssets, "Prefabs/UI/Windows/visualization.prefab", out VisualizationWindowObject),
            LoadAsset(OverseerAssets, "Prefabs/tape_indicator.prefab", out TapeIndicatorObject),
            LoadAsset(OverseerAssets, "Prefabs/position_indicator.prefab", out PositionIndicatorObject),
            LoadAsset(OverseerAssets, "Prefabs/insight_panel.prefab", out ObjectInsightPanel),
            LoadAsset(OverseerAssets, "Prefabs/waypoint_beacon.prefab", out WaypointBeacon),
            LoadAsset(OverseerAssets, "Prefabs/level_point.prefab", out LevelPoint),
            LoadAsset(OverseerAssets, "Prefabs/enemy_status.prefab", out EnemyStatus),
            LoadAsset(OverseerAssets, "Prefabs/waypoint_overlay.prefab", out WaypointOverlay),
            LoadAsset(OverseerAssets, "Materials/xray.mat", out XRay),
            LoadAsset(OverseerAssets, "Materials/fresnel_white.mat", out FresnelWhite),
            LoadAsset(OverseerAssets, "Materials/fresnel_blue.mat", out FresnelBlue),
            LoadAsset(OverseerAssets, "Materials/fresnel_red.mat", out FresnelRed),
            LoadAsset(OverseerAssets, "Materials/fresnel_orange.mat", out FresnelOrange),
            LoadAsset(OverseerAssets, "Materials/fresnel_green.mat", out FresnelGreen),
            LoadAsset(OverseerAssets, "Materials/fresnel_yellow.mat", out FresnelYellow),
            LoadAsset(OverseerAssets, "Materials/wireframe_purple.mat", out WireframePurple),
            LoadAsset(OverseerAssets, "Materials/wireframe_orange.mat", out WireframeOrange),
            LoadAsset(OverseerAssets, "Materials/wireframe_cyan.mat", out WireframeCyan),
            LoadAsset(OverseerAssets, "Materials/wireframe_amaranth.mat", out WireframeAmaranth),
            LoadAsset(OverseerAssets, "Materials/wireframe_yellow.mat", out WireframeYellow),
            LoadAsset(OverseerAssets, "Materials/wireframe_green.mat", out WireframeGreen),
            LoadAsset(OverseerAssets, "Materials/wireframe_red.mat", out WireframeRed),
            LoadAsset(OverseerAssets, "Materials/shig.mat", out ShiggyMaterial),
            LoadAsset(OverseerAssets, "Materials/navmesh.mat", out NavmeshMaterial),
            LoadAsset(OverseerAssets, "Icons/visualizer.png", out IconVisualizer),
            LoadAsset(OverseerAssets, "Icons/setting.png", out IconCommandSetting),
            LoadAsset(OverseerAssets, "Icons/action.png", out IconCommandAction),
            LoadAsset(OverseerAssets, "Icons/reload.png", out IconCommandReload),
            LoadAsset(OverseerAssets, "Icons/spawn.png", out IconCommandSpawn),
            LoadAsset(OverseerAssets, "Icons/window.png", out IconCommandWindow),
            LoadAsset(OverseerAssets, "Icons/kill.png", out IconKillPlayer),
            LoadAsset(OverseerAssets, "Icons/revive.png", out IconRevivePlayer),
            LoadAsset(OverseerAssets, "Icons/grabber.png", out IconGrabber),
            LoadAsset(OverseerAssets, "OverseerSprites/control.png", out IconControlCenter),
            LoadAsset(OverseerAssets, "OverseerSprites/notebook.png", out IconEventLog),
            LoadAsset(OverseerAssets, "OverseerSprites/game.png", out IconGameControl),
            LoadAsset(OverseerAssets, "OverseerSprites/blueprint.png", out IconLevelGeneration),
            LoadAsset(OverseerAssets, "OverseerSprites/explorer.png", out IconObjectExplorer),
            LoadAsset(OverseerAssets, "OverseerSprites/portal.png", out IconPortal),
            LoadAsset(OverseerAssets, "OverseerSprites/wrench.png", out IconPreferences),
            LoadAsset(OverseerAssets, "OverseerSprites/camera.png", out IconRendering),
            LoadAsset(OverseerAssets, "OverseerSprites/teleport.png", out IconTeleportation),
            LoadAsset(OverseerAssets, "OverseerSprites/upgrade.png", out IconUpgrades),
            LoadAsset(OverseerAssets, "OverseerSprites/visualizer.png", out IconVisualizers),
            LoadAsset(OverseerAssets, "Audio/ButtonClick.wav", out ButtonClick),
            LoadAsset(OverseerAssets, "Audio/OpenClick.ogg", out OpenClick)
        ];

        Overseer.IO.LogBlock(logBuffer, "Overseer Resource Loader");

        return loadResults.All(result => result);
    }

    private static readonly Dictionary<string, Sprite> spriteCache = new();

    internal static Sprite LoadSpriteFromFiles(string spriteName)
    {
        var spritePath = new[]
            {
                Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location),
                "images",
                $"{spriteName}.png"
            }
            .Aggregate(Path.Combine);

        if (spriteCache.TryGetValue(spritePath, out var sprite)) return sprite;

        if (File.Exists(spritePath))
        {
            var fileData = File.ReadAllBytes(spritePath);
            var texture = new Texture2D(2, 2);
            if (texture.LoadImage(fileData))
            {
                sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0, 0));
                spriteCache[spriteName] = sprite;
                return sprite;
            }
        }

        return null;
    }

    private static List<string> logBuffer = [];

    private static bool LoadAsset<T>(AssetBundle assets, string path, out T loadedObject) where T : Object
    {
        loadedObject = assets.LoadAsset<T>($"Assets/Overseer/{path}");
        if (!loadedObject)
        {
            Overseer.IO.LogError(
                $"[INIT] Object 'Assets/Overseer/{path}' missing from the embedded Overseer asset bundle."
            );
            return false;
        }

        logBuffer.Add($"> Successfully loaded {path.Split("/").Last()} from asset bundle.");

        return true;
    }

    private static Stream LoadResource(string name) => Assembly.GetExecutingAssembly().GetManifestResourceStream(name);
}
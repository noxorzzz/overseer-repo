#region

using System;
using System.Linq;
using BepInEx.Bootstrap;
using Overseer.Core;
using Overseer.Interface.Common;
using Overseer.Types;
using Overseer.Util;
using Librarium.Binding;
using TMPro;
using UnityEngine;

#endregion

namespace Overseer.Interface.OverseerUI.Windows.Preferences;

internal class PreferencesWindow : OverseerWindow
{
    private Transform content;
    private TMP_Dropdown launchModeDropdown;

    protected override void InitWindow()
    {
        content = transform.Find("Content");

        var general = content.Find("Grid/General/General");
        ImpToggle.Bind("LoggingToggle", general, Overseer.Settings.Preferences.GeneralLogging, theme: theme);
        ImpToggle.Bind("LeftHandedToggle", general, Overseer.Settings.Preferences.LeftHandedMode, theme: theme);
        ImpToggle.Bind("TooltipsToggle", general, Overseer.Settings.Preferences.ShowTooltips, theme: theme);

        // Play click sounds needs to be the opposite of the setting here, as we are about to toggle it
        ImpToggle.Bind(
            "SoundsToggle",
            general,
            Overseer.Settings.Preferences.PlaySounds,
            theme: theme,
            playClickSound:
            !Overseer.Settings.Preferences.PlaySounds.Value
        );

        ImpToggle.Bind(
            "UEMouseFixToggle",
            general,
            Overseer.Settings.Preferences.UnityExplorerMouseFix,
            theme: theme,
            interactableBindings: new ImpBinding<bool>(Chainloader.PluginInfos.ContainsKey("com.sinai.unityexplorer")),
            tooltipDefinition: new TooltipDefinition
            {
                Title = "Unity Explorer Mouse Fix",
                Description = "Makes it so the camera doesn't follow the mouse\nwhen unity explorer is open.",
                Tooltip = tooltip
            }
        );

        ImpToggle.Bind(
            "SkipLoading",
            general,
            Overseer.Settings.Preferences.SkipLoading,
            theme: theme
            // tooltipDefinition: new TooltipDefinition
            // {
            //     Title = " Explorer Mouse Fix",
            //     Description = "Makes it so the camera doesn't follow the mouse\nwhen unity explorer is open.",
            //     Tooltip = tooltip
            // }
        );

        var hosting = content.Find("Grid/Hosting/Hosting");
        ImpToggle.Bind(
            "AllowClients",
            hosting,
            Overseer.Settings.Preferences.AllowClients,
            theme: theme,
            interactableBindings: new ImpBinding<bool>(SemiFunc.IsMasterClientOrSingleplayer()),
            tooltipDefinition: new TooltipDefinition
            {
                Title = "Allow Overseer Clients",
                Description = "Whether clients are allowed to use Overseer in the current lobby.",
                Tooltip = tooltip
            }
        );

        var notifications = content.Find("Grid/Notifications/Notifications");
        ImpToggle.Bind(
            "GodModeToggle",
            notifications,
            Overseer.Settings.Preferences.NotificationsGodMode,
            theme: theme
        );

        ImpToggle.Bind(
            "OracleToggle",
            notifications,
            Overseer.Settings.Preferences.NotificationsOracle,
            theme: theme
        );

        ImpToggle.Bind(
            "SpawnReportsToggle",
            notifications,
            Overseer.Settings.Preferences.NotificationsSpawnReports,
            theme: theme
        );

        ImpToggle.Bind(
            "ConfirmationToggle",
            notifications,
            Overseer.Settings.Preferences.NotificationsConfirmation,
            theme: theme
        );

        ImpToggle.Bind(
            "EntitiesToggle",
            notifications,
            Overseer.Settings.Preferences.NotificationsEntities,
            theme: theme
        );

        ImpToggle.Bind(
            "SpawningToggle",
            notifications,
            Overseer.Settings.Preferences.NotificationsSpawning,
            theme: theme
        );

        ImpToggle.Bind(
            "AccessControl",
            notifications,
            Overseer.Settings.Preferences.NotificationsAccessControl,
            theme: theme
        );

        ImpToggle.Bind(
            "OtherToggle",
            notifications,
            Overseer.Settings.Preferences.NotificationsOther,
            theme: theme
        );


        InitQuickload();
        InitThemes();

        ImpButton.Bind("Buttons/FactoryReset", content, Overseer.Settings.FactoryReset, theme: theme);
        ImpButton.Bind("Buttons/ResetUI", content, Overseer.Interface.ResetUI, theme: theme);
    }

    private void InitQuickload()
    {
        var quickloadToggles = content.Find("Grid/Quickload/QuickloadToggles");
        ImpToggle.Bind(
            "AutoLaunchToggle",
            quickloadToggles,
            Overseer.Settings.Preferences.QuickloadAutoLaunch,
            theme: theme,
            tooltipDefinition: new TooltipDefinition
            {
                Title = "Quickload Auto Launch",
                Description = "Whether to auto launch into a mode on start-up.",
                Tooltip = tooltip
            }
        );

        var quickloadBottom = content.Find("Grid/Quickload/QuickloadBottom");
        launchModeDropdown = quickloadBottom.Find("LaunchMode/Dropdown").GetComponent<TMP_Dropdown>();
        launchModeDropdown.options = Enum.GetValues(typeof(LaunchMode))
            .Cast<LaunchMode>()
            .OrderBy(mode => mode)
            .Select(mode => new TMP_Dropdown.OptionData(mode.ToString()))
            .ToList();

        launchModeDropdown.onValueChanged.AddListener(value =>
        {
            Overseer.Settings.Preferences.QuickloadLaunchMode.Set((LaunchMode)value);
        });
        launchModeDropdown.value = (int)Overseer.Settings.Preferences.QuickloadLaunchMode.Value;

        ImpUtils.Interface.BindDropdownInteractable(
            Overseer.Settings.Preferences.QuickloadAutoLaunch,
            quickloadBottom.Find("LaunchMode")
        );
    }

    private void InitThemes()
    {
        var themeContainer = content.Find("Appearance");
        var hoveredTheme = new ImpBinding<string>();

        for (var i = 0; i < themeContainer.childCount; i++)
        {
            var themePanel = themeContainer.GetChild(i);

            ImpMultiSelectEntry.Bind(
                themePanel.name,
                themeContainer.GetChild(i).gameObject,
                Overseer.Settings.Preferences.Theme,
                hoveredTheme
            );
        }
    }

    protected override void OnThemeUpdate(ImpTheme updatedTheme)
    {
        ImpThemeManager.Style(
            updatedTheme,
            content,
            new StyleOverride("Appearance", Variant.DARKER)
        );

        // Launch mode dropdown
        ImpThemeManager.Style(
            updatedTheme,
            launchModeDropdown.transform,
            new StyleOverride("", Variant.FOREGROUND),
            new StyleOverride("Arrow", Variant.FOREGROUND),
            new StyleOverride("Template", Variant.DARKER),
            new StyleOverride("Template/Viewport/Content/Item/Background", Variant.DARKER),
            new StyleOverride("Template/Scrollbar", Variant.DARKEST),
            new StyleOverride("Template/Scrollbar/SlidingArea/Handle", Variant.LIGHTER)
        );

        // Theme entries
        var themeContainer = content.Find("Appearance");
        for (var i = 0; i < themeContainer.childCount; i++)
        {
            ImpThemeManager.Style(
                updatedTheme,
                themeContainer.GetChild(i),
                new StyleOverride("Selected", Variant.FADED),
                new StyleOverride("Hover", Variant.DARKER)
            );
        }
    }
}
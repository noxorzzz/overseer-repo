#region

using System;
using System.Collections.Generic;
using System.Linq;
using Overseer.Interface.Common;
using Overseer.Interface.OverseerUI.Windows.ArenaControl;
using Overseer.Interface.OverseerUI.Windows.ControlCenter;
using Overseer.Interface.OverseerUI.Windows.EventLog;
using Overseer.Interface.OverseerUI.Windows.LevelGeneration;
using Overseer.Interface.OverseerUI.Windows.ObjectExplorer;
using Overseer.Interface.OverseerUI.Windows.Portal;
using Overseer.Interface.OverseerUI.Windows.Preferences;
using Overseer.Interface.OverseerUI.Windows.Rendering;
using Overseer.Interface.OverseerUI.Windows.Teleport;
using Overseer.Interface.OverseerUI.Windows.Upgrades;
using Overseer.Interface.OverseerUI.Windows.Visualization;
using Overseer.Types;
using Overseer.Util;
using Librarium.Binding;
using Newtonsoft.Json;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Vector2 = System.Numerics.Vector2;

#endregion

namespace Overseer.Interface.OverseerUI;

public class OverseerUI : BaseUI
{
    private ImpHighlighter highlighter;

    private readonly Dictionary<Type, WindowDefinition> windowControllers = [];
    private readonly Dictionary<Type, ImpBinding<bool>> dockButtonBindings = [];
    private readonly Dictionary<Type, IBinding<bool>[]> canOpenBindingMap = [];

    private readonly ImpStack<WindowDefinition> controllerStack = [];

    private readonly Dictionary<string, RegisteredElement> registeredElements = [];

    private RectTransform dockRect;

    protected override void InitUI()
    {
        dockRect = container.Find("Dock").GetComponent<RectTransform>();

        highlighter = transform.Find("Highlighter").AddComponent<ImpHighlighter>();

        RegisterOverseerWindow<ControlCenterWindow>(
            ImpAssets.ControlCenterWindowObject,
            "Left/ControlCenter",
            "Overseer Control Center"
        );
        RegisterOverseerWindow<ObjectExplorerWindow>(
            ImpAssets.ObjectExplorerWindowObject,
            "Left/ObjectExplorer",
            "Object Explorer",
            canOpenBindings: Overseer.IsGameLevel
        );

        RegisterOverseerWindow<VisualizationWindow>(
            ImpAssets.VisualizationWindowObject,
            "Center/Visualization",
            "Visualization",
            canOpenBindings: Overseer.IsGameLevel
        );
        RegisterOverseerWindow<TeleportWindow>(
            ImpAssets.TeleportationWindowObject,
            "Center/Teleportation",
            "Teleportation",
            keybind: Overseer.InputBindings.InterfaceMap.TeleportWindow,
            canOpenBindings: Overseer.IsGameLevel
        );
        RegisterOverseerWindow<LevelGeneration>(
            ImpAssets.LevelGenerationWindowObject,
            "Center/LevelGeneration",
            "Level Generation"
        );
        RegisterOverseerWindow<UpgradesWindow>(
            ImpAssets.UpgradesWindowObject,
            "Center/Upgrades",
            "Upgrades",
            canOpenBindings: Overseer.IsGameLevel
        );
        RegisterOverseerWindow<GameControlWindow>(
            ImpAssets.GameControlWindowObject,
            "Center/GameControl",
            "Game Control",
            canOpenBindings: Overseer.IsGameLevel
        );

        RegisterOverseerWindow<RenderingWindow>(
            ImpAssets.RenderingWindowObject,
            "Right/Rendering",
            "Render Settings"
        );
        // RegisterOverseerWindow<SaveEditorWindow>(
        //     ImpAssets.SaveEditorWindowObject,
        //     "Right/SaveEditor",
        //     "Save File Editor"
        // );
        RegisterOverseerWindow<EventLogWindow>(
            ImpAssets.EventLogWindowObject,
            "Right/EventLog",
            "Event Log"
        );
        // RegisterOverseerWindow<InfoWindow>(
        //     ImpAssets.InfoWindowObject,
        //     "Right/Info",
        //     "Level Information",
        //     canOpenBindings: Overseer.IsArenaLoaded
        // );
        RegisterOverseerWindow<PortalWindow>(
            ImpAssets.PortalWindowObject,
            "Right/Portal",
            "Portals"
        );
        RegisterOverseerWindow<PreferencesWindow>(
            ImpAssets.PreferencesWindowObject,
            "Right/Preferences",
            "Overseer Preferences"
        );

        LoadLayout();
    }

    internal void RegisterElement(string elementPath, RegisteredElement element)
    {
        registeredElements[elementPath] = element;
        Overseer.IO.LogInfo($"registering element: {elementPath}");
    }

    internal void HighlightElement(string elementPath)
    {
        if (registeredElements.TryGetValue(elementPath, out var registeredElement))
        {
            registeredElement.Window.OpenAndFocus();
            highlighter.Highlight(registeredElement.Element);
        }
        else
        {
            Overseer.IO.LogInfo($"Unable to highlight element2: {elementPath}");
        }
    }

    protected override void OnThemePrimaryUpdate(ImpTheme themeUpdate)
    {
        ImpThemeManager.Style(
            themeUpdate,
            container,
            new StyleOverride("Dock/Left", Variant.BACKGROUND),
            new StyleOverride("Dock/Center", Variant.BACKGROUND),
            new StyleOverride("Dock/Right", Variant.BACKGROUND),
            new StyleOverride("Dock/Left/Border", Variant.DARKER),
            new StyleOverride("Dock/Center/Border", Variant.DARKER),
            new StyleOverride("Dock/Right/Border", Variant.DARKER)
        );
    }

    internal T Get<T>() where T : OverseerWindow
    {
        return (T)windowControllers.FirstOrDefault(controller => controller.Value.Controller is T).Value.Controller;
    }

    internal bool CanOpen<T>() where T : OverseerWindow
    {
        return canOpenBindingMap[typeof(T)].All(value => value.Value);
    }

    private void RegisterOverseerWindow<T>(
        GameObject obj,
        string dockButtonPath,
        string windowName,
        string windowDescription = null,
        InputAction keybind = null,
        bool registerConsoleCommand = true,
        params IBinding<bool>[] canOpenBindings
    ) where T : OverseerWindow
    {
        if (windowControllers.ContainsKey(typeof(T))) return;

        var floatingWindow = Instantiate(obj.transform.Find("Window").gameObject, container).AddComponent<T>();

        var windowDefinition = new WindowDefinition
        {
            Controller = floatingWindow,
            IsOpen = false,
            WindowType = typeof(T)
        };
        windowControllers[typeof(T)] = windowDefinition;
        canOpenBindingMap[typeof(T)] = canOpenBindings;

        floatingWindow.InitWindow(theme, windowDefinition, tooltip, this);
        floatingWindow.onClose += OnCloseWindow<T>;
        floatingWindow.onOpen += OnOpenWindow<T>;
        floatingWindow.onFocus += OnFocusWindow<T>;

        var buttonObj = container.Find("Dock").Find(dockButtonPath);

        /*
         * The border around the dock button indication whether a window is currently open or not
         *
         * Since all can-open-bindings have to be set to true in order for the window to be open, we disable the border
         * if any of the bindings is set to false.
         */
        var buttonImage = buttonObj.GetComponent<Image>();
        buttonImage.enabled = windowDefinition.IsOpen && canOpenBindings.All(binding => binding.Value);

        ImpButton.Bind(
            "",
            buttonObj,
            () =>
            {
                if (windowDefinition.IsOpen)
                {
                    windowDefinition.Controller.Close();
                }
                else
                {
                    windowDefinition.Controller.Open();
                }

                buttonImage.enabled = windowDefinition.IsOpen && canOpenBindings.All(binding => binding.Value);
            },
            isIconButton: true,
            playClickSound: false,
            theme: theme,
            tooltipDefinition: new TooltipDefinition
            {
                Tooltip = tooltip,
                Title = windowName,
                Description = windowDescription,
                HasAccess = true
            },
            interactableBindings: canOpenBindings
        );
        var buttonBinding = new ImpBinding<bool>(false);
        dockButtonBindings[typeof(T)] = buttonBinding;

        buttonBinding.OnUpdate += value => buttonImage.enabled = value && canOpenBindings.All(binding => binding.Value);

        foreach (var canOpenBinding in canOpenBindings)
        {
            canOpenBinding.OnTrigger += () =>
            {
                buttonImage.enabled = windowDefinition.IsOpen && canOpenBindings.All(binding => binding.Value);
            };
        }

        if (keybind != null)
        {
            floatingWindow.openKeybind = keybind;
            floatingWindow.openKeybind.performed += windowDefinition.Controller.OnKeybindOpen;
        }

        if (registerConsoleCommand) Overseer.ConsoleManager.RegisterWindow<T>(windowName);
    }

    protected override void OnClose() => SaveLayout();

    protected override void OnOpen(bool wasOpen)
    {
        if (dockRect && !wasOpen)
        {
            StartCoroutine(ImpUtils.Interface.SlideInAnimation(dockRect, UnityEngine.Vector2.down));
        }

        foreach (var windowDefinition in controllerStack.Where(controller => controller.IsOpen))
        {
            var canOpen = canOpenBindingMap.TryGetValue(windowDefinition.WindowType, out var bindings) &&
                          bindings.All(binding => binding.Value);
            if (canOpen)
            {
                windowDefinition.Controller.InvokeOnOpen();
            }
            else
            {
                windowDefinition.Controller.Close();

                /*
                 * Since the window is only closed temporarily, we don't want to actually set it to closed.
                 */
                windowDefinition.IsOpen = true;
            }
        }
    }

    private void OnFocusWindow<T>() => controllerStack.MoveToBackOrAdd(windowControllers[typeof(T)]);
    private void OnOpenWindow<T>() => dockButtonBindings[typeof(T)].Set(true);
    private void OnCloseWindow<T>() => dockButtonBindings[typeof(T)].Set(false);

    private void SaveLayout()
    {
        Overseer.Settings.Preferences.OverseerWindowLayout.Set(JsonConvert.SerializeObject(controllerStack));
    }

    private void LoadLayout()
    {
        var layoutConfigString = Overseer.Settings.Preferences.OverseerWindowLayout.Value;
        if (string.IsNullOrEmpty(layoutConfigString)) return;

        if (!ImpUtils.DeserializeJsonSafe<List<WindowDefinition>>(layoutConfigString, out var configList))
        {
            Overseer.IO.LogError("[UI] Failed to load OverseerUI layout config. Invalid JSON detected.");
            return;
        }

        controllerStack.Clear();
        var controllers = new HashSet<Type>();

        foreach (var windowDefinition in configList)
        {
            if (!windowControllers.TryGetValue(windowDefinition.WindowType, out var existingDefinition)) continue;
            if (!controllers.Add(existingDefinition.WindowType)) continue;

            // Propagate data from config to existing definition and add it to the stack
            existingDefinition.IsOpen = windowDefinition.IsOpen;
            existingDefinition.Position = windowDefinition.Position;
            existingDefinition.ScaleFactor = windowDefinition.ScaleFactor;
            controllerStack.Add(existingDefinition);

            // Update the dock button binding
            dockButtonBindings[existingDefinition.WindowType].Set(windowDefinition.IsOpen);

            // Inform the window of the new state
            existingDefinition.Controller.PlaceWindow(
                windowDefinition.Position,
                windowDefinition.ScaleFactor,
                windowDefinition.IsOpen
            );
        }
    }
}

internal struct RegisteredElement
{
    internal OverseerWindow Window { get; init; }
    internal RectTransform Element { get; init; }
}

public record WindowDefinition
{
    public Type WindowType { get; init; }
    public Vector2 Position { get; set; }
    public float ScaleFactor { get; set; } = 1;
    public bool IsOpen { get; set; }

    internal OverseerWindow Controller { get; init; }
}
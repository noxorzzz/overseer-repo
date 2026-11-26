#region

using UnityEngine;
using UnityEngine.InputSystem;

#endregion

namespace Overseer.Core.Input;

public class ImpInputBindings
{
    internal readonly InputActionMap StaticMap = new();
    internal readonly ImpInputBaseMap BaseMap = new();
    internal readonly ImpInputFreecamMap FreecamMap = new();
    internal readonly ImpInputInterfaceMap InterfaceMap = new();

    private static float SpaceDoubleClickTimer;

    internal ImpInputBindings()
    {
        StaticMap.AddAction("Alt", binding: "<Keyboard>/alt");
        StaticMap.AddAction("Shift", binding: "<Keyboard>/shift");
        StaticMap.AddAction("RightClick", binding: "<Mouse>/rightButton");
        StaticMap.AddAction("LeftClick", binding: "<Mouse>/leftButton");
        StaticMap.AddAction("Escape", binding: "<Keyboard>/escape");
        StaticMap.AddAction("Scroll", binding: "<Mouse>/scroll");
        StaticMap.Enable();

        BaseMap.ToggleFlight.performed += OnToggleFlight;
        BaseMap.FlyAscend.performed += OnFlyAscendPerformed;
        BaseMap.FlyAscend.canceled += OnFlyAscendCancelled;
        BaseMap.FlyDescend.performed += OnFlyDescendPerformed;
        BaseMap.FlyDescend.canceled += OnFlyDescendCancelled;
    }

    private static void OnFlyAscendPerformed(InputAction.CallbackContext _) => Overseer.PlayerManager.FlyIsAscending = true;

    private static void OnFlyAscendCancelled(InputAction.CallbackContext _) =>
        Overseer.PlayerManager.FlyIsAscending = false;

    private static void OnFlyDescendPerformed(InputAction.CallbackContext _) =>
        Overseer.PlayerManager.FlyIsDescending = true;

    private static void OnFlyDescendCancelled(InputAction.CallbackContext _) =>
        Overseer.PlayerManager.FlyIsDescending = false;

    private static void OnToggleFlight(InputAction.CallbackContext _)
    {
        if (Overseer.Settings.Player.EnableFlying.Value
            && Overseer.IsOverseerEnabled.Value
            && MenuManager.instance.currentMenuState != (int)MenuManager.MenuState.Open
            && !Overseer.Freecam.IsFreecamEnabled.Value
            && !Overseer.PlayerManager.FlyIsAscending
            && !Overseer.PlayerManager.FlyIsDescending)
        {
            if (Time.realtimeSinceStartup - SpaceDoubleClickTimer < 0.63)
            {
                Overseer.PlayerManager.IsFlying.Toggle();
                Overseer.PlayerManager.FlyIsAscending = true;
                Overseer.Map.SetCameraClipped(!Overseer.PlayerManager.IsFlying.Value);
                SpaceDoubleClickTimer = Time.realtimeSinceStartup - 2f;
            }
            else
            {
                SpaceDoubleClickTimer = Time.realtimeSinceStartup;
            }
        }
    }
}
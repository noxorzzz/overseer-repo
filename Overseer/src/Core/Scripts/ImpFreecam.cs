#region

using Overseer.Core.Lifecycle;
using Overseer.Extensions;
using Overseer.Integration;
using Overseer.Interface.LayerSelector;
using Overseer.Util;
using Librarium.Binding;
using UnityEngine;
using UnityEngine.InputSystem;
using Vector2 = UnityEngine.Vector2;
using Vector3 = UnityEngine.Vector3;

#endregion

namespace Overseer.Core.Scripts;

public class ImpFreecam : ImpScript
{
    private Camera gameplayCamera;
    private Vector2 lookInput;
    private LayerSelector layerSelector;

    private static Rect minicamRect => new(100f / Screen.width, 1 - 100f / Screen.height - 0.4f, 0.4f, 0.4f);

    internal Camera camera;
    internal readonly ImpBinaryBinding IsFreecamEnabled = new(false);

    private readonly ImpBinaryBinding IsMinicamEnabled = new(false);
    private readonly ImpBinaryBinding IsMinicamFullscreenEnabled = new(false);

    private bool firstTimeOpen = true;

    internal readonly ImpBinaryBinding IsFreehandModeEnabled = new(false);

    private void Awake()
    {
        gameplayCamera = Camera.main;

        camera = gameObject.AddComponent<Camera>();
        camera.name = "Imp_Freecam";
        camera.CopyFrom(gameplayCamera);
        camera.cullingMask = Overseer.Settings.Freecam.FreecamLayerMask.Value;
        camera.farClipPlane = 2000f;
        camera.enabled = false;

        var layerSelectorObject = Instantiate(ImpAssets.LayerSelectorObject, transform);
        layerSelector = layerSelectorObject.AddComponent<LayerSelector>();
        layerSelector.Freecam = this;
        layerSelector.InitUI(Overseer.Interface.Theme);
        layerSelector.Bind(Overseer.Settings.Freecam.LayerSelector, Overseer.Settings.Freecam.FreecamLayerMask);

        IsFreecamEnabled.OnTrue += OnFreecamEnable;
        IsFreecamEnabled.OnFalse += OnFreecamDisable;

        IsMinicamEnabled.OnTrue += OnMinicamEnable;
        IsMinicamEnabled.OnFalse += OnMinicamDisable;

        IsFreehandModeEnabled.OnTrue += OnFreehandModeEnable;
        IsFreehandModeEnabled.OnFalse += OnFreehandModeDisable;

        IsMinicamFullscreenEnabled.OnTrue += OnMinicamFullscreenEnable;
        IsMinicamFullscreenEnabled.OnFalse += OnMinicamFullscreenDisable;

        Overseer.InputBindings.BaseMap.Freecam.performed += OnFreecamToggle;
        Overseer.InputBindings.BaseMap.Minicam.performed += OnMinicamToggle;
        Overseer.InputBindings.BaseMap.MinicamFullscreen.performed += OnMinicamFullscreenToggle;
        Overseer.InputBindings.BaseMap.Reset.performed += OnFreecamReset;
        Overseer.InputBindings.FreecamMap.FreehandMode.performed += OnToggleFreehandMode;
        Overseer.InputBindings.FreecamMap.LayerSelector.performed += OnToggleLayerSelector;
        Overseer.Settings.Freecam.FreecamLayerMask.OnUpdate += value => camera.cullingMask = value;

        // Disable freecam whenever the scene is reloaded
        Overseer.IsLevelLoaded.OnTrigger += IsFreecamEnabled.SetFalse;

        Overseer.Settings.Rendering.AvatarInFreecam.OnUpdate += value =>
        {
            if (!IsFreecamEnabled.Value) return;
            PlayerManager.ToggleLocalAvatar(value);
        };
    }

    private void OnDestroy()
    {
        Overseer.InputBindings.BaseMap.Freecam.performed -= OnFreecamToggle;
        Overseer.InputBindings.BaseMap.Minicam.performed -= OnMinicamToggle;
        Overseer.InputBindings.BaseMap.MinicamFullscreen.performed -= OnMinicamFullscreenToggle;
        Overseer.InputBindings.BaseMap.Reset.performed -= OnFreecamReset;
        Overseer.InputBindings.FreecamMap.FreehandMode.performed -= OnToggleFreehandMode;
        Overseer.InputBindings.FreecamMap.LayerSelector.performed -= OnToggleLayerSelector;
        Overseer.InputBlocker.Unblock(this);
    }

    private void OnFreecamToggle(InputAction.CallbackContext callbackContext)
    {
        if (Overseer.Interface.IsOpen() || !SemiFunc.NoTextInputsActive()) return;

        IsFreecamEnabled.Toggle();
    }

    private void OnMinicamToggle(InputAction.CallbackContext callbackContext)
    {
        // Minicam is currently disabled

        // if (Overseer.Interface.IsOpen() || !SemiFunc.NoTextInputsActive()) return;
        // IsMinicamEnabled.Toggle();
    }

    private void OnMinicamFullscreenToggle(InputAction.CallbackContext callbackContext)
    {
        if (Overseer.Interface.IsOpen() ||
            !SemiFunc.NoTextInputsActive() ||
            !IsMinicamEnabled.Value) return;

        IsMinicamFullscreenEnabled.Toggle();
    }

    private void OnMinicamEnable()
    {
        if (IsFreecamEnabled.Value) IsFreecamEnabled.SetFalse();

        camera.enabled = true;
        camera.rect = minicamRect;

        IsMinicamFullscreenEnabled.SetFalse();
    }

    private void OnMinicamDisable()
    {
        camera.enabled = false;

        camera.rect = new Rect(0, 0, 1, 1);
    }

    private void OnMinicamFullscreenEnable() => camera.rect = new Rect(0, 0, 1, 1);
    private void OnMinicamFullscreenDisable() => camera.rect = minicamRect;

    private void OnFreecamEnable()
    {
        if (!Overseer.IsLevelLoaded || !Overseer.IsOverseerEnabled) return;
        Overseer.Interface.Close();

        if (IsMinicamEnabled.Value) IsMinicamEnabled.SetFalse();

        Overseer.InputBindings.FreecamMap.Enable();
        camera.enabled = true;
        enabled = true;

        if (firstTimeOpen)
        {
            firstTimeOpen = false;
            camera.transform.position = PlayerAvatar.instance.localCamera.transform.position + Vector3.up * 2;
        }

        Overseer.ActiveCamera.Set(camera);
        Overseer.InputBlocker.Block(this);

        PlayerManager.ToggleLocalAvatar(Overseer.Settings.Rendering.AvatarInFreecam.Value);

        if (IsFreehandModeEnabled.Value) IsFreehandModeEnabled.Refresh();
    }

    private void OnFreecamDisable()
    {
        if (!camera) return;

        layerSelector.OnUIClose();

        Overseer.InputBindings.FreecamMap.Disable();
        camera.enabled = false;
        enabled = false;

        Overseer.ActiveCamera.Set(Camera.main);
        Overseer.InputBlocker.Unblock(this);

        PlayerManager.ToggleLocalAvatar(Overseer.Settings.Rendering.AvatarInMain.Value);
    }

    internal void Teleport(Vector3 position) => camera.transform.position = position + Vector3.up * 2;

    private void OnFreecamReset(InputAction.CallbackContext callbackContext)
    {
        if (Overseer.Interface.IsOpen() || !SemiFunc.NoTextInputsActive()) return;

        camera.transform.position = PlayerAvatar.instance.localCamera.transform.position + Vector3.up * 2;
        Overseer.Settings.Freecam.FreecamFieldOfView.Set(ImpConstants.DefaultFOV);
    }

    private static void OnFreehandModeEnable()
    {
        InputManager.instance.inputActions[InputKey.Movement].Enable();
        InputManager.instance.inputActions[InputKey.MouseDelta].Enable();
        InputManager.instance.inputActions[InputKey.MouseInput].Enable();
        InputManager.instance.inputActions[InputKey.Crouch].Enable();
        InputManager.instance.inputActions[InputKey.Jump].Enable();
        InputManager.instance.inputActions[InputKey.Tumble].Enable();
    }

    private static void OnFreehandModeDisable()
    {
        InputManager.instance.inputActions[InputKey.Movement].Disable();
        InputManager.instance.inputActions[InputKey.MouseDelta].Disable();
        InputManager.instance.inputActions[InputKey.MouseInput].Disable();
        InputManager.instance.inputActions[InputKey.Crouch].Disable();
        InputManager.instance.inputActions[InputKey.Jump].Disable();
        InputManager.instance.inputActions[InputKey.Tumble].Disable();
    }

    private void OnToggleFreehandMode(InputAction.CallbackContext callbackContext) => IsFreehandModeEnabled.Toggle();

    private void OnToggleLayerSelector(InputAction.CallbackContext callbackContext)
    {
        if (Overseer.Interface.IsOpen() || !SemiFunc.NoTextInputsActive()) return;

        Overseer.Settings.Freecam.LayerSelector.Set(!layerSelector.IsOpen);
        if (layerSelector.IsOpen)
        {
            layerSelector.Close();
        }
        else
        {
            layerSelector.Open();
        }
    }

    private void Update()
    {
        // The component is only enabled when the freecam is active
        // Stop update of a quick menu an ImpUI is open with freecam 
        if (Overseer.Interface.IsOpen() || MenuManager.instance.IsOpen() || UnityExplorerIntegration.IsOpen) return;

        var scrollValue = Overseer.InputBindings.BaseMap.Scroll.ReadValue<float>();
        Overseer.Settings.Freecam.FreecamMovementSpeed.Set(scrollValue switch
        {
            > 0 => Mathf.Min(Overseer.Settings.Freecam.FreecamMovementSpeed.Value + 1f, 100),
            < 0 => Mathf.Max(Overseer.Settings.Freecam.FreecamMovementSpeed.Value - 1f, 1f),
            _ => Overseer.Settings.Freecam.FreecamMovementSpeed.Value
        });

        if (Overseer.InputBindings.FreecamMap.IncreaseFOV.IsPressed())
        {
            Overseer.Settings.Freecam.FreecamFieldOfView.Set(
                Mathf.Min(180, Overseer.Settings.Freecam.FreecamFieldOfView.Value + 1)
            );
        }

        if (Overseer.InputBindings.FreecamMap.DecreaseFOV.IsPressed())
        {
            Overseer.Settings.Freecam.FreecamFieldOfView.Set(
                Mathf.Max(1, Overseer.Settings.Freecam.FreecamFieldOfView.Value - 1)
            );
        }

        camera.fieldOfView = Overseer.Settings.Freecam.FreecamFieldOfView.Value;

        if (!IsFreehandModeEnabled.Value)
        {
            var cameraTransform = transform;

            var rotation = Overseer.InputBindings.BaseMap.Look.ReadValue<Vector2>();
            lookInput.x += rotation.x * 0.004f * GameplayManager.instance.aimSensitivity;
            lookInput.y += rotation.y * 0.004f * GameplayManager.instance.aimSensitivity;

            // Clamp the Y rotation to [-90;90] so the camera can't turn on it's head
            lookInput.y = Mathf.Clamp(lookInput.y, -90, 90);

            cameraTransform.rotation = Quaternion.Euler(-lookInput.y, lookInput.x, 0);

            var movement = Overseer.InputBindings.BaseMap.Movement.ReadValue<Vector2>();
            var movementY = Overseer.InputBindings.BaseMap.FlyAscend.IsPressed() ? 1 :
                Overseer.InputBindings.BaseMap.FlyDescend.IsPressed() ? -1 : 0;
            var horizontalMovement = new Vector3(movement.x, 0, movement.y)
                                     * (Overseer.Settings.Freecam.FreecamMovementSpeed.Value * Time.deltaTime);
            var verticalMovement = new Vector3(0, movementY, 0)
                                   * (Overseer.Settings.Freecam.FreecamMovementSpeed.Value * Time.deltaTime);
            cameraTransform.Translate(horizontalMovement);
            cameraTransform.Translate(verticalMovement, relativeTo: Space.World);
        }
    }
}
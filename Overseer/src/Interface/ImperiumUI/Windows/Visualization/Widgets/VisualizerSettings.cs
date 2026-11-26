#region

using Overseer.Interface.Common;
using Librarium;

#endregion

namespace Overseer.Interface.OverseerUI.Windows.Visualization.Widgets;

internal class VisualizerSettings : ImpWidget
{
    protected override void InitWidget()
    {
        ImpToggle.Bind(
            "General/SmoothAnimations",
            transform,
            Overseer.Settings.Visualization.SmoothAnimations,
            theme: theme
        );
        ImpToggle.Bind(
            "SSOverlays/AlwaysOnTop",
            transform,
            Overseer.Settings.Visualization.SSAlwaysOnTop,
            theme: theme
        );
        ImpToggle.Bind(
            "SSOverlays/AutoScale",
            transform,
            Overseer.Settings.Visualization.SSAutoScale,
            theme: theme
        );
        ImpToggle.Bind(
            "SSOverlays/HideDespawned",
            transform,
            Overseer.Settings.Visualization.SSHideDespawned,
            theme: theme
        );

        ImpSlider.Bind(
            path: "OverlayScale",
            container: transform,
            valueBinding: Overseer.Settings.Visualization.SSOverlayScale,
            minValue: 0.1f,
            maxValue: 3f,
            valueUnit: "x",
            handleFormatter: Formatting.FormatFloatToThreeDigits,
            theme: theme,
            interactableInvert: true,
            interactableBindings: Overseer.Settings.Visualization.SSAutoScale
        );

        ImpButton.Bind(
            "ClearObjects",
            transform,
            () => Overseer.Visualization.ClearObjects(),
            theme: theme
        );
    }
}
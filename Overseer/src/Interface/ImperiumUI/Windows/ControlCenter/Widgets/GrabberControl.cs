#region

using Overseer.Interface.Common;

#endregion

namespace Overseer.Interface.OverseerUI.Windows.ControlCenter.Widgets;

internal class GrabberControl : ImpWidget
{
    protected override void InitWidget()
    {
        InitGrabberSettings();
        InitPhysicsSettings();
    }

    private void InitGrabberSettings()
    {
        ImpToggle.Bind(
            "GrabberSettings/StickyGrabber",
            container: transform,
            valueBinding: Overseer.Settings.Grabber.StickyGrabber,
            theme: theme
        );

        ImpSlider.Bind(
            path: "BaseRange",
            container: transform,
            valueBinding: Overseer.Settings.Grabber.BaseRange,
            minValue: 0,
            maxValue: 20,
            theme: theme
        );

        ImpSlider.Bind(
            path: "GrabStrength",
            container: transform,
            valueBinding: Overseer.Settings.Grabber.GrabStrength,
            minValue: 0,
            maxValue: 20,
            theme: theme
        );

        ImpSlider.Bind(
            path: "ThrowStrength",
            container: transform,
            valueBinding: Overseer.Settings.Grabber.ThrowStrength,
            minValue: 0,
            maxValue: 20,
            theme: theme
        );

        ImpSlider.Bind(
            path: "ReleaseDistance",
            container: transform,
            valueBinding: Overseer.Settings.Grabber.ReleaseDistance,
            minValue: 0,
            maxValue: 20,
            theme: theme
        );

        ImpSlider.Bind(
            path: "MinDistance",
            container: transform,
            valueBinding: Overseer.Settings.Grabber.MinDistance,
            minValue: 0,
            maxValue: 10,
            theme: theme
        );

        ImpSlider.Bind(
            path: "MaxDistance",
            container: transform,
            valueBinding: Overseer.Settings.Grabber.MaxDistance,
            minValue: 0,
            maxValue: 10,
            theme: theme
        );
    }

    private void InitPhysicsSettings()
    {
        ImpSlider.Bind(
            path: "SpringConstant",
            container: transform,
            valueBinding: Overseer.Settings.Grabber.SpringConstant,
            minValue: 0,
            maxValue: 5,
            theme: theme
        );

        ImpSlider.Bind(
            path: "DampingConstant",
            container: transform,
            valueBinding: Overseer.Settings.Grabber.DampingConstant,
            minValue: 0,
            maxValue: 5,
            theme: theme
        );

        ImpSlider.Bind(
            path: "ForceConstant",
            container: transform,
            valueBinding: Overseer.Settings.Grabber.ForceConstant,
            minValue: 0,
            maxValue: 20,
            theme: theme
        );

        ImpSlider.Bind(
            path: "ForceMax",
            container: transform,
            valueBinding: Overseer.Settings.Grabber.ForceMax,
            minValue: 0,
            maxValue: 20,
            theme: theme
        );
    }
}
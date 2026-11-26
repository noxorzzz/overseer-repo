#region

using Overseer.Interface.Common;

#endregion

namespace Overseer.Interface.OverseerUI.Windows.Rendering;

internal class RenderingWindow : OverseerWindow
{
    protected override void InitWindow()
    {
        var content = transform.Find("Content");

        // ImpSlider.Bind(
        //     path: "FogStart",
        //     container: content,
        //     valueBinding: Overseer.Settings.Rendering.FogStart,
        //     indicatorFormatter: value => $"{Formatting.FormatFloatToThreeDigits(value)}",
        //     theme: theme,
        //     defaultValueOverrideFunc: () => LevelGenerator.Instance.Level.FogStartDistance,
        //     negativeIsDefault: true
        // );
        //
        // ImpSlider.Bind(
        //     path: "FogEnd",
        //     container: content,
        //     valueBinding: Overseer.Settings.Rendering.FogEnd,
        //     indicatorFormatter: value => $"{Formatting.FormatFloatToThreeDigits(value)}",
        //     theme: theme,
        //     defaultValueOverrideFunc: () => LevelGenerator.Instance.Level.FogEndDistance,
        //     negativeIsDefault: true
        // );

        ImpToggle.Bind("PostProcessing/Main", content, Overseer.Settings.Rendering.PostMain, theme: theme);
        ImpToggle.Bind("PostProcessing/Darkness", content, Overseer.Settings.Rendering.PostDarkness, theme: theme);
        ImpToggle.Bind("PostProcessing/Overlay", content, Overseer.Settings.Rendering.PostOverlay, theme: theme);

        ImpToggle.Bind("PlayerAvatar/MainCamera", content, Overseer.Settings.Rendering.AvatarInMain, theme: theme);
        ImpToggle.Bind("PlayerAvatar/Freecam", content, Overseer.Settings.Rendering.AvatarInFreecam, theme: theme);
    }
}
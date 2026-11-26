#region

using Overseer.Interface.Common;
using Overseer.Types;

#endregion

namespace Overseer.Interface.MapUI;

internal class MinimapSettings : BaseUI
{
    protected override void InitUI()
    {
        ImpToggle.Bind(
            "Content/Gizmos/ShowInfoPanel",
            transform,
            Overseer.Settings.Map.MinimapInfoPanel,
            theme: theme
        );

        ImpToggle.Bind(
            "Content/Gizmos/ShowLocationPanel",
            transform,
            Overseer.Settings.Map.MinimapLocationPanel,
            theme: theme
        );

        // ImpSlider.Bind(
        //     path: "Content/Scale",
        //     container: transform,
        //     valueBinding: Overseer.Settings.Map.MinimapScale,
        //     handleFormatter: value => $"{value:0.0}",
        //     theme: theme
        // );
    }

    protected override void OnThemePrimaryUpdate(ImpTheme themeUpdate)
    {
        ImpThemeManager.Style(
            themeUpdate,
            transform,
            new StyleOverride("Content/Width/Overlay", Variant.LIGHTER),
            new StyleOverride("Content/Height/Overlay", Variant.LIGHTER)
        );
    }
}
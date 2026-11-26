#region

using Overseer.Interface.OverseerUI.Windows.Visualization.Widgets;
using Overseer.Types;

#endregion

namespace Overseer.Interface.OverseerUI.Windows.Visualization;

internal class VisualizationWindow : OverseerWindow
{
    protected override void InitWindow()
    {
        RegisterWidget<Widgets.Visualizers>(transform, "Visualizers");
        RegisterWidget<VisualizerSettings>(transform, "Settings");
        RegisterWidget<ObjectVisualizers>(transform, "Objects");
    }

    protected override void OnThemeUpdate(ImpTheme themeUpdated)
    {
        ImpThemeManager.Style(
            themeUpdated,
            transform,
            new StyleOverride("Border", Variant.DARKER),
            new StyleOverride("Visualizers", Variant.DARKER),
            new StyleOverride("Settings/Border", Variant.DARKER)
        );
    }
}
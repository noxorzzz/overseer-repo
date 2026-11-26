#region

using Overseer.Interface.Common;

#endregion

namespace Overseer.Interface.OverseerUI.Windows.Visualization.Widgets;

internal class Visualizers : ImpWidget
{
    protected override void InitWidget()
    {
        ImpToggle.Bind(
            "Overlays/NavMeshSurfaces",
            transform,
            Overseer.Settings.Visualization.NavMeshSurfaces,
            theme: theme
        );

        ImpToggle.Bind(
            "Gizmos/NoiseIndicators",
            transform,
            Overseer.Settings.Visualization.NoiseIndicators,
            theme: theme
        );

        ImpToggle.Bind(
            "Gizmos/PlayerProximity",
            transform,
            Overseer.Settings.Visualization.PlayerProximity,
            theme: theme
        );

        ImpToggle.Bind(
            "Gizmos/LevelPoints",
            transform,
            Overseer.Settings.Visualization.LevelPoints,
            theme: theme
        );

        // ImpToggle.Bind(
        //     "Gizmos/ValuableSpawns",
        //     transform,
        //     Overseer.Settings.Visualization.ValuableSpawns,
        //     theme: theme
        // );
    }
}
#region

using Overseer.Interface.Common;

#endregion

namespace Overseer.Interface.OverseerUI.Windows.ArenaControl.Widgets;

public class GameSettings : ImpWidget
{
    protected override void InitWidget()
    {
        ImpToggle.Bind(
            "GameSettings/DisableGameOver",
            transform,
            Overseer.ArenaManager.DisableGameOver,
            theme: theme,
            tooltipDefinition: new TooltipDefinition
            {
                Title = "Disable Game Over",
                Description = "Prevents the game from ending when everyone dies.",
                Tooltip = tooltip
            }
        );

        ImpToggle.Bind(
            "GameSettings/DisableEnemies",
            transform,
            Overseer.ArenaManager.DisableEnemies,
            theme: theme
        );

        ImpToggle.Bind(
            "EnemySettings/SpawnClose",
            transform,
            Overseer.ArenaManager.SpawnClose,
            theme: theme,
            tooltipDefinition: new TooltipDefinition
            {
                Title = "Spawn Close",
                Description = "Allows enemies to spawn even\nif a player is close.",
                Tooltip = tooltip
            }
        );

        ImpToggle.Bind(
            "EnemySettings/DespawnClose",
            transform,
            Overseer.ArenaManager.DespawnClose,
            theme: theme,
            tooltipDefinition: new TooltipDefinition
            {
                Title = "Despawn Close",
                Description = "Allows enemies to despawn even\nif a player is close.",
                Tooltip = tooltip
            }
        );

        ImpToggle.Bind(
            "EnemySettings/DisableVision",
            transform,
            Overseer.ArenaManager.DisableVision,
            theme: theme,
            tooltipDefinition: new TooltipDefinition
            {
                Title = "Disable Vision",
                Description = "Disables vision of all enemies in the level.",
                Tooltip = tooltip
            }
        );

        ImpToggle.Bind(
            "EnemySettings/ShortAction",
            transform,
            Overseer.ArenaManager.ShortAction,
            theme: theme
        );

        ImpInput.Bind(
            "SpawnTimer",
            transform,
            Overseer.ArenaManager.SpawnTimer,
            theme: theme,
            negativeIsEmpty: true
        );

        ImpButton.Bind(
            "SpawnTimer/Reset",
            transform,
            () => Overseer.ArenaManager.SpawnTimer.Reset(),
            theme: theme
        );

        ImpInput.Bind(
            "DespawnTimer",
            transform,
            Overseer.ArenaManager.DespawnTimer,
            theme: theme,
            negativeIsEmpty: true
        );

        ImpButton.Bind(
            "DespawnTimer/Reset",
            transform,
            () => Overseer.ArenaManager.DespawnTimer.Reset(),
            theme: theme
        );

        ImpToggle.Bind(
            "EnemyGrabSettings/InfiniteDuration",
            transform,
            Overseer.ArenaManager.EnemyGrabInfiniteDuration,
            theme: theme
        );

        ImpToggle.Bind(
            "EnemyGrabSettings/InfiniteStrength",
            transform,
            Overseer.ArenaManager.EnemyGrabInfiniteStrength,
            theme: theme
        );
    }

    protected override void OnOpen()
    {
        // Update this here as it can change from outside of Overseer
        string steamID = PlayerController.instance.playerSteamID;
        Overseer.Settings.Game.DisableVision.Set(EnemyDirector.instance.debugNoVision.Contains(steamID));
    }
}
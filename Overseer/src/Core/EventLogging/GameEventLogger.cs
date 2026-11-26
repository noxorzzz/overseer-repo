#region

using Overseer.API.Types;

#endregion

namespace Overseer.Core.EventLogging;

internal class GameEventLogger(ImpEventLog log)
{
    private void LogGameEvent(string message, string action = null, params EventLogDetail[] details)
    {
        log.AddLog(new EventLogMessage
        {
            ObjectName = "SYSTEM",
            Message = message,
            DetailsTitle = action,
            Details = details,
            Type = EventLogType.Game
        });
    }


    internal void ChangeLevel(bool levelCompleted, bool levelFailed, RunManager.ChangeLevelType levelType)
    {
        LogGameEvent(
            "The game has loaded a new level",
            "Change Level",
            new EventLogDetail
            {
                Title = "Level Type",
                Text = levelType.ToString()
            },
            new EventLogDetail
            {
                Title = "Level Name",
                Text = RunManager.instance.levelCurrent.NarrativeName
            },
            new EventLogDetail
            {
                Title = "Level Completed",
                Text = $"{levelCompleted}"
            },
            new EventLogDetail
            {
                Title = "Level Failed",
                Text = $"{levelFailed}"
            }
        );
    }

    // internal void SpawnEnemyFromVent(EnemyVent vent)
    // {
    //     LogGameEvent(
    //         "Spawning entity from vent",
    //         "Entity Spawning",
    //         new EventLogDetail
    //         {
    //             Title = "Vent ID",
    //             Text = vent.GetInstanceID().ToString()
    //         },
    //         new EventLogDetail
    //         {
    //             Title = "Vent Position",
    //             Text = Formatting.FormatVector(vent.floorNode.position, 1)
    //         },
    //         new EventLogDetail
    //         {
    //             Title = "Entity",
    //             Text = Overseer.ObjectManager.GetDisplayName(
    //                 Overseer.RoundManager.currentLevel.Enemies[vent.enemyTypeIndex].enemyType.enemyName
    //             )
    //         }
    //     );
    // }
    //
    // internal void SwitchPower(bool isOn)
    // {
    //     LogGameEvent(
    //         $"Power has been switched {(isOn ? "on" : "off")}",
    //         "Power",
    //         new EventLogDetail
    //         {
    //             Title = "Power State",
    //             Text = isOn ? "On" : "Off"
    //         }
    //     );
    // }
    //
    // internal void AdvanceHourAndSpawnNewBatchOfEnemiesPrefix(bool isInitial)
    // {
    //     LogGameEvent(
    //         isInitial ? "Executing initial spawn cycle." : "Executing spawn cycle.",
    //         "Entity Spawning",
    //         new EventLogDetail
    //         {
    //             Title = "Indoor Power Level",
    //             Text =
    //                 $"{Overseer.RoundManager.currentEnemyPower:0.0}/{Overseer.RoundManager.currentMaxInsidePower}"
    //         },
    //         new EventLogDetail
    //         {
    //             Title = "Outdoor Power Level",
    //             Text =
    //                 $"{Overseer.RoundManager.currentOutsideEnemyPower:0.0}/{Overseer.RoundManager.currentMaxOutsidePower}"
    //         },
    //         new EventLogDetail
    //         {
    //             Title = "Outdoor Power Level",
    //             Text =
    //                 $"{Overseer.RoundManager.currentDaytimeEnemyPower:0.0}/{Overseer.RoundManager.currentLevel.maxDaytimeEnemyPowerCount}"
    //         },
    //         new EventLogDetail
    //         {
    //             Title = "Current Time",
    //             Text = $"{Formatting.FormatDayTime(Overseer.TimeOfDay.currentDayTime)}"
    //         },
    //         new EventLogDetail
    //         {
    //             Title = "Cycle Hour",
    //             Text = $"{Overseer.RoundManager.currentHour}"
    //         }
    //     );
    // }
    //
    // internal void AdvanceHourAndSpawnNewBatchOfEnemiesPostfix(bool isInitial)
    // {
    //     var spawnedEntities = ImpSpawnTracker.GetSpawnedEntitiesThisCycle();
    //
    //     LogGameEvent(
    //         isInitial ? "Finished executing initial spawn cycle." : "Finished executing spawn cycle.",
    //         "Entity Spawning",
    //         new EventLogDetail
    //         {
    //             Title = "Indoor Power Level",
    //             Text =
    //                 $"{Overseer.RoundManager.currentEnemyPower:0.0}/{Overseer.RoundManager.currentMaxInsidePower}"
    //         },
    //         new EventLogDetail
    //         {
    //             Title = "Outdoor Power Level",
    //             Text =
    //                 $"{Overseer.RoundManager.currentOutsideEnemyPower:0.0}/{Overseer.RoundManager.currentMaxOutsidePower}"
    //         },
    //         new EventLogDetail
    //         {
    //             Title = "Outdoor Power Level",
    //             Text =
    //                 $"{Overseer.RoundManager.currentDaytimeEnemyPower:0.0}/{Overseer.RoundManager.currentLevel.maxDaytimeEnemyPowerCount}"
    //         },
    //         new EventLogDetail
    //         {
    //             Title = "Current Time",
    //             Text = $"{Formatting.FormatDayTime(Overseer.TimeOfDay.currentDayTime)}"
    //         },
    //         new EventLogDetail
    //         {
    //             Title = "Cycle Hour",
    //             Text = $"{Overseer.RoundManager.currentHour}"
    //         },
    //         new EventLogDetail
    //         {
    //             Title = "Spawned Entities",
    //             Text = spawnedEntities.Count > 0
    //                 ? "\n" + string.Join("\n", spawnedEntities.Select(entity => $" - {entity}"))
    //                 : "-"
    //         }
    //     );
    // }
}
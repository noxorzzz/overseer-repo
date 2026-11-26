namespace Overseer.Core;

/// <summary>
///     Static class used by entity spawning patches to generate the spawn reports.
/// </summary>
public static class ImpSpawnTracker
{
    // private static HashSet<EnemyAI> spawnedEntitiesBeforeCycle = [];
    // private static readonly HashSet<Tuple<EnemyType, Vector3>> ventEntities = [];
    //
    // private static void PrintSpawnReport(bool initial = false)
    // {
    //     var currentHour = Overseer.RoundManager.currentHour;
    //     var num = Overseer.TimeOfDay.lengthOfHours * currentHour / Overseer.TimeOfDay.totalTime;
    //
    //     var output = GetSpawnedEntitiesThisCycle();
    //
    //     if (output.Count < 1)
    //     {
    //         Overseer.IO.Send(
    //             "Nothing spawned >.<", $"Spawn Report Cycle #{num * 9}",
    //             type: NotificationType.SpawnReport
    //         );
    //         Overseer.IO.LogBlock(["Nothing Spawned"], title: "Spawn Tracker");
    //     }
    //     else
    //     {
    //         Overseer.IO.Send(
    //             output.Aggregate((a, b) => $"{a}\n{b}"), $"Spawn Report Cycle #{num * 9}",
    //             type: NotificationType.SpawnReport
    //         );
    //         Overseer.IO.LogBlock(output, title: "Spawn Tracker");
    //     }
    // }
    //
    // internal static List<string> GetSpawnedEntitiesThisCycle()
    // {
    //     return Overseer.RoundManager.SpawnedEnemies.ToHashSet().Except(spawnedEntitiesBeforeCycle)
    //         .Select(entity => $"{entity.enemyType.enemyName} at {Formatting.FormatVector(entity.transform.position, 0)}")
    //         .Concat(ventEntities.Select(entry => $"{entry.Item1.enemyName} at {Formatting.FormatVector(entry.Item2, 0)}"))
    //         .ToList();
    // }
    //
    // internal static void StartCycle(RoundManager roundManager)
    // {
    //     spawnedEntitiesBeforeCycle = roundManager.SpawnedEnemies.ToHashSet();
    //     ventEntities.Clear();
    // }
    //
    // internal static void AddVentEntity(EnemyType entityType, Vector3 position)
    // {
    //     ventEntities.Add(new Tuple<EnemyType, Vector3>(entityType, position));
    // }
    //
    // internal static void EndCycle(RoundManager roundManager)
    // {
    //     PrintSpawnReport();
    // }
}
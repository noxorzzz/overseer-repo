#region

using System.Linq;
using Overseer.Core.Lifecycle;
using Overseer.Util;
using UnityEngine;

#endregion

namespace Overseer.Console.Commands;

/// <summary>
///     Console command to spawn a game object.
/// </summary>
/// <param name="name">The display name of the object to spawn</param>
/// <param name="objectName">The internal name of the object to spawn</param>
/// <param name="spawnType">The type of object to spawn</param>
internal sealed class ImpCommandSpawn(
    string name,
    string objectName,
    SpawnObjectType spawnType
) : ImpCommand(name)
{
    internal override string DisplayType => $"Spawn {spawnType.ToString()}";
    internal override Sprite Icon => customIcon ?? ImpAssets.IconCommandSpawn;

    internal override bool Execute(ConsoleQuery query)
    {
        if (query.Args.Length < 1 || !int.TryParse(query.Args.Last(), out var amount))
        {
            amount = 1;
        }

        if (Overseer.Freecam.IsFreecamEnabled.Value || Overseer.PlayerManager.IsFlying.Value)
        {
            var originTransform = Overseer.Freecam.IsFreecamEnabled.Value
                ? Overseer.Freecam.transform
                : PlayerAvatar.instance.localCamera.transform;

            Overseer.PositionIndicator.Activate(
                position => Overseer.ObjectManager.Spawn(objectName, spawnType, position, amount, -1),
                originTransform,
                castGround: false
            );
        }
        else
        {
            var playerTransform = PlayerAvatar.instance.localCamera.transform;
            var spawnPosition = playerTransform.position + playerTransform.forward * 3f;

            var ray = new Ray(playerTransform.position, playerTransform.forward);
            if (Physics.Raycast(ray, out var hitInfo))
            {
                if (Vector3.Distance(playerTransform.position, hitInfo.point) <
                    Vector3.Distance(playerTransform.position, spawnPosition))
                {
                    spawnPosition = hitInfo.point;
                }
            }

            Overseer.ObjectManager.Spawn(objectName, spawnType, spawnPosition, amount, -1);
        }

        return true;
    }

    internal override string GetDisplayName(ConsoleQuery query)
    {
        if (query.Args.Length > 0 && int.TryParse(query.Args.Last(), out var amount))
        {
            return $"Spawn {amount}x {objectName}";
        }

        return $"Spawn {objectName}";
    }

    internal override bool IsEnabled() => Overseer.IsGameLevel.Value;
}
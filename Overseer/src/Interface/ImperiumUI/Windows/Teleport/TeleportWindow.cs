#region

using Overseer.Interface.OverseerUI.Windows.Teleport.Widgets;
using UnityEngine;

#endregion

namespace Overseer.Interface.OverseerUI.Windows.Teleport;

internal class TeleportWindow : OverseerWindow
{
    private Transform content;

    protected override void InitWindow()
    {
        content = transform.Find("Content");

        RegisterWidget<Waypoints>(content, "Waypoints");
        RegisterWidget<Teleportation>(content, "Teleportation");
    }
}
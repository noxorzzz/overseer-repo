#region

using UnityEngine;

#endregion

namespace Overseer.Core.Scripts;

public class ImpNightVision : ImpScript
{
    private void LateUpdate()
    {
        if (!Overseer.IsGameLevel.Value) return;

        if (Overseer.Settings.Player.NightVision.Value > 0)
        {
            var intensity = Overseer.Settings.Player.NightVision.Value / 100 * 2;
            RenderSettings.ambientLight = new Color(intensity, intensity, intensity);
        }
    }
}
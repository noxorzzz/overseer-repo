#region

using UnityEngine;

#endregion

namespace Overseer.Visualizers.Objects;

public class LevelPointObject : MonoBehaviour
{
    private void Update()
    {
        transform.LookAt(Overseer.ActiveCamera.Value.transform.position with
        {
            y = transform.position.y
        });
    }
}
#region

using Overseer.Interface.Common;
using Overseer.Types;
using Overseer.Visualizers.Objects;
using Librarium.Binding;
using TMPro;
using UnityEngine;

#endregion

namespace Overseer.Interface.OverseerUI.Windows.Visualization.ObjectVisualizerEntries;

public class ObjectVisualizerPlayerEntry : MonoBehaviour
{
    internal void Init(PlayerGizmoConfig config, IBinding<ImpTheme> themeBinding)
    {
        transform.Find("Name").GetComponent<TMP_Text>().text = config.playerName;

        ImpToggle.Bind("Checkboxes/NoiseRange", transform, config.NoiseRange, theme: themeBinding);
    }
}
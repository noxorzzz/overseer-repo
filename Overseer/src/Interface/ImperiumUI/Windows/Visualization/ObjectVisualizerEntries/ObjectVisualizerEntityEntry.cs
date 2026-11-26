#region

using Overseer.Interface.Common;
using Overseer.Types;
using Overseer.Visualizers.Objects;
using Librarium.Binding;
using TMPro;
using UnityEngine;

#endregion

namespace Overseer.Interface.OverseerUI.Windows.Visualization.ObjectVisualizerEntries;

public class ObjectVisualizerEntityEntry : MonoBehaviour
{
    internal void Init(EntityGizmoConfig config, IBinding<ImpTheme> themeBinding)
    {
        transform.Find("Name").GetComponent<TMP_Text>().text = config.entityName;

        ImpToggle.Bind("Checkboxes/Pathfinding", transform, config.Pathfinding, theme: themeBinding);
        ImpToggle.Bind("Checkboxes/Proximity", transform, config.Proximity, theme: themeBinding);
        ImpToggle.Bind("Checkboxes/Vision", transform, config.Vision, theme: themeBinding);
        ImpToggle.Bind("Checkboxes/Hearing", transform, config.Hearing, theme: themeBinding);
        ImpToggle.Bind("Checkboxes/Vitality", transform, config.Vitality, theme: themeBinding);
        ImpToggle.Bind("Checkboxes/Custom", transform, config.Custom, theme: themeBinding);
    }
}
#region

using Overseer.Interface.Common;
using Overseer.Types;
using Librarium.Binding;
using TMPro;
using UnityEngine;

#endregion

namespace Overseer.Interface.OverseerUI.Windows.Visualization.ObjectVisualizerEntries;

public class ObjectVisualizerInsightEntry : MonoBehaviour
{
    internal void Init(string entryName, ImpBinding<bool> entryBinding, IBinding<ImpTheme> themeBinding)
    {
        transform.Find("Name").GetComponent<TMP_Text>().text = entryName;

        ImpToggle.Bind("Checkboxes/Insights", transform, entryBinding, theme: themeBinding);
    }
}
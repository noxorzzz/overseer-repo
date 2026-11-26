#region

using Overseer.Core;
using Overseer.Interface.OverseerUI;
using UnityEngine;

#endregion

namespace Overseer.Console.Commands;

/// <summary>
///     Console command to open a window within the Overseer UI.
/// </summary>
/// <param name="name">The name of the window</param>
/// <typeparam name="T">The type of the window</typeparam>
internal sealed class ImpCommandWindow<T>(string name) : ImpCommand(name) where T : OverseerWindow
{
    internal override string DisplayType => "Open Window";
    internal override Sprite Icon => ImpConstants.WindowIconMap[typeof(T)];

    private readonly string windowName = name;

    internal override bool Execute(ConsoleQuery query)
    {
        Overseer.Interface.Get<OverseerUI>().Get<T>().OpenAndFocus();

        return false;
    }

    internal override string GetDisplayName(ConsoleQuery query) => $"Open {windowName}";

    internal override bool IsEnabled() => Overseer.Interface.Get<OverseerUI>().CanOpen<T>();
}
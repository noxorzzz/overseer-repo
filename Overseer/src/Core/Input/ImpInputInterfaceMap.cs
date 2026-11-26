#region

using Overseer.Core.Input.InputUtilsStatic;
using UnityEngine.InputSystem;

#endregion

namespace Overseer.Core.Input;

public class ImpInputInterfaceMap : LcInputActions
{
    [InputAction("<Keyboard>/F1", Name = "Overseer UI")]
    internal InputAction OverseerUI { get; set; }

    [InputAction("<Keyboard>/F2", Name = "Spawning UI")]
    internal InputAction SpawningUI { get; set; }

    [InputAction("<Keyboard>/F8", Name = "Map UI")]
    internal InputAction MapUI { get; set; }

    [InputAction("<Keyboard>/F4", Name = "Console UI")]
    internal InputAction ConsoleUI { get; set; }

    [InputAction("<Keyboard>/F3", Name = "Teleportation Window")]
    internal InputAction TeleportWindow { get; set; }
}
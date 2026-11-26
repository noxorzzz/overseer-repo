// ReSharper disable Unity.RedundantAttributeOnTarget

#region

using UnityEngine;

#endregion

namespace Overseer.API.Types.Networking;

public readonly struct BindingUpdateRequest<T>
{
    [SerializeField] public T Payload { get; init; }
    [SerializeField] public bool InvokePrimaryUpdate { get; init; }
}
#region

using System;

#endregion

namespace Overseer.Networking;

public record ImpSubscription
{
    public Action<ImpPacket> OnPacket { get; init; }
    public bool AllowUnauthenticated { get; init; }
}
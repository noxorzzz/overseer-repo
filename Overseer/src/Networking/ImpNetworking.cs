#region

using System;
using System.Collections;
using System.Collections.Generic;
using Overseer.API.Types.Networking;
using Overseer.Extensions;
using Overseer.Util;
using Librarium.Binding;
using RepoSteamNetworking.API;
using RepoSteamNetworking.Networking;
using Steamworks;
using UnityEngine;

#endregion

namespace Overseer.Networking;

public class ImpNetworking
{
    private readonly HashSet<INetworkSubscribable> RegisteredNetworkSubscribers = [];

    internal static readonly ImpBinding<int> ConnectedPlayers = new(1);
    internal readonly ImpNetworkBinding<HashSet<ulong>> OverseerUsers;

    /// <summary>
    ///     Set to true, when Overseer access is first granted. Always set to true on the host.
    /// </summary>
    internal bool OverseerAccessGranted { get; private set; }

    private readonly ImpNetEvent authenticateEvent;
    private readonly ImpNetEvent enableOverseerEvent;
    private readonly ImpNetEvent disableOverseerEvent;
    private readonly ImpNetEvent clientRequestValues;

    private readonly ImpNetMessage<NetworkNotification> networkLog;
    private readonly Dictionary<string, ImpSubscription> subscribers = new();

    public ImpNetworking()
    {
        RepoSteamNetwork.RegisterPacket<ImpPacket>();
        RepoSteamNetwork.AddCallback<ImpPacket>(OnPacketReceived);

        authenticateEvent = new ImpNetEvent("AuthenticateOverseer", this, allowUnauthenticated: true, isPersistent: true);
        enableOverseerEvent = new ImpNetEvent("EnableOverseer", this);
        disableOverseerEvent = new ImpNetEvent("DisableOverseer", this);
        networkLog = new ImpNetMessage<NetworkNotification>("NetworkLog", this);
        clientRequestValues = new ImpNetEvent("ClientRequestValues", this);

        OverseerUsers = new ImpNetworkBinding<HashSet<ulong>>(
            "OverseerUsers",
            this,
            currentValue: [0]
        );
        authenticateEvent.OnServerReceive += OnAuthenticateRequest;
        clientRequestValues.OnServerReceive += OnClientRequestValues;
        enableOverseerEvent.OnClientRecive += OnEnableOverseerAccess;
        disableOverseerEvent.OnClientRecive += OnDisableOverseerAccess;

        authenticateEvent.OnClientRecive += OnAuthenticateResponse;
        networkLog.OnClientRecive += OnLogReceived;
    }

    private void OnPacketReceived(ImpPacket packet)
    {
        if (!subscribers.TryGetValue(packet.Channel, out var subscription))
        {
            Overseer.IO.LogWarning($"[NET] Received packet in unknown channel: {packet.Channel}. Ignoring.");
            return;
        }

        if (SemiFunc.IsMultiplayer() && !subscription.AllowUnauthenticated &&
            !OverseerUsers.Value.Contains(packet.Header.Target))
        {
            Overseer.IO.LogWarning($"[NET] Received packet from unauthenticated client: {packet.Header.Target}. Blocking.");
            return;
        }

        subscription.OnPacket.Invoke(packet);
    }

    internal void Unsubscribe(string channel) => subscribers.Remove(channel);

    internal void SubscribeChannel(string channel, Action<ImpPacket> callback, bool allowUnauthenticated)
    {
        if (subscribers.TryGetValue(channel, out _))
        {
            Overseer.IO.LogError($"[NET] Subscription with duplicate identifier registered: {channel}");
            return;
        }

        subscribers[channel] = new ImpSubscription
        {
            OnPacket = callback,
            AllowUnauthenticated = allowUnauthenticated
        };
    }

    internal void SendPacket(
        string channel,
        object data,
        NetworkDestination destination = NetworkDestination.Everyone,
        params SteamId[] clientIds
    )
    {
        var packet = new ImpPacket
        {
            Channel = channel,
            Payload = data,
        };

        if (destination == NetworkDestination.PacketTarget)
        {
            clientIds.SendPacket(packet);
        }
        else
        {
            if (GameManager.Multiplayer())
            {
                RepoSteamNetwork.SendPacket(packet, destination);
            }
            else if (destination != NetworkDestination.ClientsOnly)
            {
                // Short circuit packet if it was also targeted at the host
                OnPacketReceived(packet);
            }
        }
    }

    internal void BindAllowClients(IBinding<bool> allowClientsBinding)
    {
        if (SemiFunc.IsMasterClientOrSingleplayer())
        {
            allowClientsBinding.OnUpdate += ToggleOverseerAccess;
        }
    }

    internal void RegisterSubscriber(INetworkSubscribable subscriber) => RegisteredNetworkSubscribers.Add(subscriber);

    internal void SendLog(NetworkNotification report)
    {
        if (!SemiFunc.IsMasterClientOrSingleplayer()) return;

        networkLog.DispatchToClients(report);
    }

    private static void OnLogReceived(NetworkNotification report) => Overseer.IO.Send(
        report.Message, report.Title ?? "Overseer Server", report.IsWarning, report.Type
    );

    [ImpAttributes.HostOnly]
    private void OnClientRequestValues(ulong clientId)
    {
        foreach (var subscribable in RegisteredNetworkSubscribers)
        {
            subscribable.BroadcastToClient(clientId);
        }
    }

    [ImpAttributes.HostOnly]
    private void OnAuthenticateRequest(ulong senderId)
    {
        // Always grant Overseer access if the request comes from the host
        if (senderId == RepoSteamNetwork.CurrentSteamId)
        {
            authenticateEvent.DispatchToClients(RepoSteamNetwork.CurrentSteamId);
            OverseerUsers.Set(OverseerUsers.Value.Toggle(senderId));
            return;
        }

        var playerName = ((SteamId)senderId).GetPlayerAvatar()?.playerName ?? $"#{senderId}";
        if (Overseer.Settings.Preferences.AllowClients.Value)
        {
            Overseer.IO.Send(
                $"Overseer access was granted to client {playerName}.",
                type: NotificationType.AccessControl
            );
            Overseer.IO.LogInfo($"[NET] Client #{senderId} successfully requested Overseer access ({playerName})!");

            authenticateEvent.DispatchToClients(senderId);
            OverseerUsers.Set(OverseerUsers.Value.Toggle(senderId));
        }
        else
        {
            Overseer.IO.Send(
                $"Overseer access was denied to client {playerName}.",
                type: NotificationType.AccessControl
            );
            Overseer.IO.LogInfo($"[NET] Client #{senderId} failed to request Overseer access ({playerName})!");
        }
    }

    [ImpAttributes.HostOnly]
    private void ToggleOverseerAccess(bool hasAccess)
    {
        if (hasAccess)
        {
            enableOverseerEvent.DispatchToClients();
        }
        else
        {
            disableOverseerEvent.DispatchToClients();
        }
    }

    [ImpAttributes.LocalMethod]
    internal void OnAuthenticateResponse()
    {
        OverseerAccessGranted = true;

        Overseer.IO.Send("Overseer access was granted!", type: NotificationType.AccessControl);
        Overseer.IO.LogInfo("[NET] Overseer access was granted! Launching Overseer...");

        if (!Overseer.IsOverseerLaunched)
        {
            if (!ImpUtils.RunSafe(Overseer.Launch, "Overseer startup failed"))
            {
                Overseer.IO.Send("Overseer launch failed! Shutting down.", type: NotificationType.Required);
                Overseer.DisableOverseer();
            }
        }
        else
        {
            Overseer.EnableOverseer();
        }

        // Request network values update from server if client is not host
        if (!SemiFunc.IsMasterClientOrSingleplayer()) clientRequestValues.DispatchToServer();
    }

    [ImpAttributes.LocalMethod]
    private void OnDisableOverseerAccess()
    {
        if (SemiFunc.IsMasterClientOrSingleplayer()) return;

        OverseerAccessGranted = false;

        Overseer.IO.Send("Overseer access was revoked!", type: NotificationType.AccessControl, isWarning: true);
        Overseer.IO.LogInfo("[NET] Overseer access was revoked!");

        Overseer.DisableOverseer();
    }

    [ImpAttributes.LocalMethod]
    private void OnEnableOverseerAccess()
    {
        if (SemiFunc.IsMasterClientOrSingleplayer()) return;

        OverseerAccessGranted = true;

        Overseer.IO.Send("Overseer access was granted!", type: NotificationType.AccessControl);
        Overseer.IO.LogInfo("[NET] Overseer access was granted! Launching Overseer...");

        // Re-enable Overseer if has been launched before
        if (Overseer.IsOverseerLaunched)
        {
            Overseer.EnableOverseer();
        }
        else
        {
            if (!ImpUtils.RunSafe(Overseer.Launch, "Overseer startup failed")) Overseer.DisableOverseer();
        }

        // Request network values update from server
        clientRequestValues.DispatchToServer();
    }

    [ImpAttributes.RemoteMethod]
    internal void RequestOverseerAccess()
    {
        OverseerAccessGranted = false;
        Overseer.DisableOverseer();

        MenuManager.instance.StartCoroutine(waitForOverseerAccess());
    }

    internal void ResetOverseerAccess() => OverseerAccessGranted = false;

    private IEnumerator waitForOverseerAccess()
    {
        authenticateEvent.DispatchToServer();

        yield return new WaitForSeconds(5f);
        if (!Overseer.IsOverseerLaunched)
        {
            Overseer.IO.Send("Failed to acquire Overseer access! Shutting down...", isWarning: true);
        }
    }

    public void Unload()
    {
        foreach (var subscriber in RegisteredNetworkSubscribers) subscriber.Unsubscribe();
        RegisteredNetworkSubscribers.Clear();
    }
}
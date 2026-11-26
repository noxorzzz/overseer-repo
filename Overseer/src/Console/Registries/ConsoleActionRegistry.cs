#region

using Overseer.Util;
using RepoSteamNetworking.API;

#endregion

namespace Overseer.Console.Registries;

public static class ConsoleActionRegistry
{
    internal static void RegisterActions(ConsoleManager manager)
    {
        manager.RegisterAction(
            "Reload Level",
            _ =>
            {
                Core.Lifecycle.GameManager.ReloadLevel();
                return true;
            },
            customIcon: ImpAssets.IconCommandReload,
            interfacePath: "ReloadLevel",
            enabledBinding: Overseer.IsGameLevel
        );

        manager.RegisterAction(
            "Advance Level",
            _ =>
            {
                Core.Lifecycle.GameManager.AdvanceLevel();
                return true;
            },
            customIcon: ImpAssets.IconCommandReload,
            interfacePath: "AdvanceLevel",
            enabledBinding: Overseer.IsGameLevel
        );

        manager.RegisterAction(
            "Kill Local Player",
            _ =>
            {
                Overseer.PlayerManager.KillPlayer(PlayerAvatar.instance.GetSteamId());
                return true;
            },
            customIcon: ImpAssets.IconKillPlayer,
            enabledBinding: Overseer.IsGameLevel
        );

        manager.RegisterAction(
            "Revive Local Player",
            _ =>
            {
                Overseer.PlayerManager.RevivePlayer(PlayerAvatar.instance.GetSteamId());
                return true;
            },
            customIcon: ImpAssets.IconRevivePlayer,
            enabledBinding: Overseer.IsGameLevel
        );
    }
}
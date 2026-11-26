#region

using Librarium.Binding;

#endregion

namespace Overseer.API;

public static class State
{
    /// <summary>
    ///     Set to true when Overseer is launched and ready to serve API calls.
    /// </summary>
    public static bool IsOverseerLaunched => Overseer.IsOverseerLaunched;

    /// <summary>
    ///     Binding that indicates whether Overseer is launched and overseer access is currently granted.
    /// </summary>
    public static IBinding<bool> IsOverseerEnabled => ImpImmutableBinding<bool>.Wrap(Overseer.IsOverseerEnabled);

    /// <summary>
    ///     Binding that indicates whether the game has finished loading the current level.
    ///     Triggers after every call to <see cref="LoadingUI.StartLoading" /> and <see cref="LoadingUI.StopLoading" />.
    /// </summary>
    public static IBinding<bool> IsLevelLoaded => ImpImmutableBinding<bool>.Wrap(Overseer.IsLevelLoaded);

    /// <summary>
    ///     Binding that indicates whether the currently loaded level is a game level and not the main menu or lobby.
    ///     Whether a level is a game level or not is decided by <see cref="Core.Lifecycle.GameManager.IsGameLevel" />
    ///     This binding is updated every time <see cref="IsLevelLoaded" /> is udpated.
    /// </summary>
    public static IBinding<bool> IsGameLevel => ImpImmutableBinding<bool>.Wrap(Overseer.IsGameLevel);
}
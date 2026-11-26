namespace Overseer.API;

internal static class APIHelpers
{
    /// <summary>
    ///     Throws an <see cref="OverseerAPIException" /> when Overseer is not ready to serve API calls.
    /// </summary>
    internal static void AssertOverseerReady()
    {
        if (Overseer.IsOverseerEnabled.Value) return;

        throw new OverseerAPIException("Failed to execute API call. Overseer has not yet been enabled.");
    }
}
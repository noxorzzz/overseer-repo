#region

using Overseer.API.Types;

#endregion

namespace Overseer.API;

public static class EventLog
{
    /// <summary>
    ///     Adds a new message to the event log.
    /// </summary>
    /// <param name="log">The event log message</param>
    public static void Add(EventLogMessage log)
    {
        APIHelpers.AssertOverseerReady();

        Overseer.EventLog.AddLog(log);
    }
}
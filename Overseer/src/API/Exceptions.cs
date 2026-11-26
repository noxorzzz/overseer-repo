#region

using System;

#endregion

namespace Overseer.API;

public class OverseerAPIException(string message) : Exception(message);
using System.Collections.Generic;

namespace LiveKit.Authentication;

/// <summary>
/// Agent database grant containing permissions for standalone agent databases.
/// <para>
/// In order to access standalone agent databases, permission must be granted in the agentDatabase field of the JWT.
/// A thread's own database takes an <see cref="AgentThreadGrant"/> with <see cref="AgentThreadGrant.Sql"/>.
/// See <see href="https://docs.livekit.io/home/get-started/authentication/">LiveKit Authentication Documentation</see> for more information.
/// </para>
/// </summary>
public sealed class AgentDatabaseGrant
{
    /// <summary>
    /// IDs of the databases that the holder can read, write, or delete.
    /// </summary>
    public List<string>? DatabaseIds { get; set; }

    /// <summary>
    /// Permission to read the databases in <see cref="DatabaseIds"/>.
    /// </summary>
    public bool? Read { get; set; }

    /// <summary>
    /// Permission to write to the databases in <see cref="DatabaseIds"/>.
    /// </summary>
    public bool? Write { get; set; }

    /// <summary>
    /// Permission to delete the databases in <see cref="DatabaseIds"/>.
    /// </summary>
    public bool? Delete { get; set; }

    /// <summary>
    /// Permission to create databases in the project.
    /// </summary>
    public bool? Create { get; set; }

    /// <summary>
    /// Permission to list the project's databases.
    /// </summary>
    public bool? List { get; set; }
}

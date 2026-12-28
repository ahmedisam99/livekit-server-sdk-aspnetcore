using System.Collections.Generic;

namespace LiveKit.Authentication;

/// <summary>
/// Agent thread grant containing permissions for agent threads, the durable conversations between an agent and a person.
/// <para>
/// In order to access agent threads, permission must be granted in the agentThread field of the JWT.
/// It covers the threads' data only. Calling an agent's endpoints takes an <see cref="AgentEndpointGrant"/>.
/// See <see href="https://docs.livekit.io/home/get-started/authentication/">LiveKit Authentication Documentation</see> for more information.
/// </para>
/// </summary>
public sealed class AgentThreadGrant
{
    /// <summary>
    /// Extend the grant to every thread and scope of the project. The permissions below still apply.
    /// </summary>
    public bool? All { get; set; }

    /// <summary>
    /// Scope in which the holder can list and create threads.
    /// </summary>
    public string? Scope { get; set; }

    /// <summary>
    /// IDs of the threads that the holder can read, write, delete, or query.
    /// </summary>
    public List<string>? ThreadIds { get; set; }

    /// <summary>
    /// Permission to list the threads in <see cref="Scope"/>.
    /// </summary>
    public bool? List { get; set; }

    /// <summary>
    /// Permission to create threads in <see cref="Scope"/>.
    /// </summary>
    public bool? Create { get; set; }

    /// <summary>
    /// Permission to send to the threads in <see cref="ThreadIds"/>, and to update their attributes and idle time-to-live.
    /// </summary>
    public bool? Write { get; set; }

    /// <summary>
    /// Permission to read the threads in <see cref="ThreadIds"/>.
    /// </summary>
    public bool? Read { get; set; }

    /// <summary>
    /// Permission to delete the threads in <see cref="ThreadIds"/>.
    /// </summary>
    public bool? Delete { get; set; }

    /// <summary>
    /// Permission to open the databases of the threads in <see cref="ThreadIds"/>.
    /// </summary>
    public bool? Sql { get; set; }
}

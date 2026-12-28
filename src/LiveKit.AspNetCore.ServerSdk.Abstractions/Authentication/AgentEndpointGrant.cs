namespace LiveKit.Authentication;

/// <summary>
/// Agent endpoint grant containing permissions to call an agent's HTTP endpoints.
/// <para>
/// In order to call an agent's non-public HTTP endpoints, permission must be granted in the agentEndpoint field of the JWT.
/// See <see href="https://docs.livekit.io/home/get-started/authentication/">LiveKit Authentication Documentation</see> for more information.
/// </para>
/// </summary>
public sealed class AgentEndpointGrant
{
    /// <summary>
    /// Permission to call an agent's non-public HTTP endpoints.
    /// </summary>
    public bool? Call { get; set; }

    /// <summary>
    /// Name of the only agent the grant covers. If not set, it covers every agent in the project.
    /// </summary>
    public string? AgentName { get; set; }

    /// <summary>
    /// Name of the only deployment the grant covers. If not set, it covers every deployment.
    /// An agent registered without a deployment is in the one named <c>default</c>.
    /// </summary>
    public string? Deployment { get; set; }
}

namespace LiveKit.Authentication;

/// <summary>
/// Observability grant containing permissions to publish observability data.
/// <para>
/// In order to publish observability data, permission must be granted in the observability field of the JWT.
/// See <see href="https://docs.livekit.io/home/get-started/authentication/">LiveKit Authentication Documentation</see> for more information.
/// </para>
/// </summary>
public sealed class ObservabilityGrant
{
    /// <summary>
    /// Permission to publish all observability data, including client SDK telemetry.
    /// </summary>
    public bool? Write { get; set; }

    /// <summary>
    /// Permission to publish client SDK telemetry only. <see cref="Write"/> already includes it.
    /// </summary>
    public bool? ClientWrite { get; set; }
}

using System;
using System.Collections.Generic;
using LiveKit.Proto;

namespace LiveKit.Authentication;

/// <summary>
/// Builder for creating LiveKit authentication tokens.
/// <para>
/// Provides a fluent API for constructing access tokens with video grants, SIP grants, agent grants, and participant attributes.
/// See <see href="https://docs.livekit.io/home/get-started/authentication/">LiveKit Authentication Documentation</see> for more information.
/// </para>
/// </summary>
public interface ILiveKitTokenBuilder
{
    /// <summary>
    /// Sets the participant name.
    /// </summary>
    ILiveKitTokenBuilder WithParticipantName(string name);

    /// <summary>
    /// Sets the metadata for the participant.
    /// </summary>
    ILiveKitTokenBuilder WithMetadata(string metadata);

    /// <summary>
    /// Adds a single attribute.
    /// </summary>
    ILiveKitTokenBuilder WithAttribute(string key, string value);

    /// <summary>
    /// Conditionally adds an attribute.
    /// </summary>
    ILiveKitTokenBuilder WithAttributeIf(bool cond, string key, string value);

    /// <summary>
    /// Sets all attributes.
    /// </summary>
    ILiveKitTokenBuilder WithAttributes(IDictionary<string, string> attributes);

    /// <summary>
    /// Sets the participant kind.
    /// </summary>
    ILiveKitTokenBuilder WithKind(string kind);

    /// <summary>
    /// Sets the details of the participant kind, such as <c>cloud_agent</c>.
    /// <see cref="ParticipantInfo.Types.KindDetail"/>
    /// </summary>
    ILiveKitTokenBuilder WithKindDetails(params string[] kindDetails);

    /// <summary>
    /// Sets the room preset.
    /// </summary>
    ILiveKitTokenBuilder WithRoomPreset(string roomPreset);

    /// <summary>
    /// Configures video grant permissions.
    /// </summary>
    ILiveKitTokenBuilder WithVideoGrant(Action<VideoGrant> configureVideoGrant);

    /// <summary>
    /// Sets video grant permissions.
    /// </summary>
    ILiveKitTokenBuilder WithVideoGrant(VideoGrant videoGrant);

    /// <summary>
    /// Configures SIP grant permissions.
    /// </summary>
    ILiveKitTokenBuilder WithSipGrant(Action<SipGrant> configureSipGrant);

    /// <summary>
    /// Sets SIP grant permissions.
    /// </summary>
    ILiveKitTokenBuilder WithSipGrant(SipGrant sipGrant);

    /// <summary>
    /// Configures agent grant permissions.
    /// </summary>
    ILiveKitTokenBuilder WithAgentGrant(Action<AgentGrant> configureAgentGrant);

    /// <summary>
    /// Sets agent grant permissions.
    /// </summary>
    ILiveKitTokenBuilder WithAgentGrant(AgentGrant agentGrant);

    /// <summary>
    /// Configures inference grant permissions.
    /// </summary>
    ILiveKitTokenBuilder WithInferenceGrant(Action<InferenceGrant> configureInferenceGrant);

    /// <summary>
    /// Sets inference grant permissions.
    /// </summary>
    ILiveKitTokenBuilder WithInferenceGrant(InferenceGrant inferenceGrant);

    /// <summary>
    /// Configures observability grant permissions.
    /// </summary>
    ILiveKitTokenBuilder WithObservabilityGrant(Action<ObservabilityGrant> configureObservabilityGrant);

    /// <summary>
    /// Sets observability grant permissions.
    /// </summary>
    ILiveKitTokenBuilder WithObservabilityGrant(ObservabilityGrant observabilityGrant);

    /// <summary>
    /// Configures agent endpoint grant permissions.
    /// </summary>
    ILiveKitTokenBuilder WithAgentEndpointGrant(Action<AgentEndpointGrant> configureAgentEndpointGrant);

    /// <summary>
    /// Sets agent endpoint grant permissions.
    /// </summary>
    ILiveKitTokenBuilder WithAgentEndpointGrant(AgentEndpointGrant agentEndpointGrant);

    /// <summary>
    /// Configures agent thread grant permissions.
    /// </summary>
    ILiveKitTokenBuilder WithAgentThreadGrant(Action<AgentThreadGrant> configureAgentThreadGrant);

    /// <summary>
    /// Sets agent thread grant permissions.
    /// </summary>
    ILiveKitTokenBuilder WithAgentThreadGrant(AgentThreadGrant agentThreadGrant);

    /// <summary>
    /// Configures agent database grant permissions.
    /// </summary>
    ILiveKitTokenBuilder WithAgentDatabaseGrant(Action<AgentDatabaseGrant> configureAgentDatabaseGrant);

    /// <summary>
    /// Sets agent database grant permissions.
    /// </summary>
    ILiveKitTokenBuilder WithAgentDatabaseGrant(AgentDatabaseGrant agentDatabaseGrant);

    /// <summary>
    /// Configures room configuration.
    /// </summary>
    ILiveKitTokenBuilder WithRoomConfiguration(Action<RoomConfiguration> configureRoomConfiguration);

    /// <summary>
    /// Sets room configuration.
    /// </summary>
    ILiveKitTokenBuilder WithRoomConfiguration(RoomConfiguration roomConfiguration);

    /// <summary>
    /// Sets the token time-to-live.
    /// </summary>
    ILiveKitTokenBuilder WithTimeToLive(TimeSpan ttl);

    /// <summary>
    /// Builds and returns the JWT token string.
    /// </summary>
    string ToJwt();
}


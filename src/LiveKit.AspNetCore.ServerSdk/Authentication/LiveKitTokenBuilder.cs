using System;
using System.Collections.Generic;
using Microsoft.IdentityModel.JsonWebTokens;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Google.Protobuf;
using LiveKit.Proto;
using Microsoft.IdentityModel.Tokens;

namespace LiveKit.Authentication;

/// <inheritdoc/>
public sealed class LiveKitTokenBuilder : ILiveKitTokenBuilder
{
    private string Identity { get; set; }
    private string? Name { get; set; }
    private string? Metadata { get; set; }
    private IDictionary<string, string>? Attributes { get; set; }
    private string? Kind { get; set; }
    private string[]? KindDetails { get; set; }
    private string? RoomPreset { get; set; }
    private VideoGrant? VideoGrant { get; set; }
    private SipGrant? SipGrant { get; set; }
    private AgentGrant? AgentGrant { get; set; }
    private InferenceGrant? InferenceGrant { get; set; }
    private ObservabilityGrant? ObservabilityGrant { get; set; }
    private AgentEndpointGrant? AgentEndpointGrant { get; set; }
    private AgentThreadGrant? AgentThreadGrant { get; set; }
    private AgentDatabaseGrant? AgentDatabaseGrant { get; set; }
    private RoomConfiguration? RoomConfiguration { get; set; }
    private TimeSpan Ttl { get; set; } = TimeSpan.FromMinutes(60);

    private readonly string _apiKey;
    private readonly string _apiSecret;
    private readonly JsonSerializerOptions _jsonOptions;

    /// <summary>
    /// Initializes a new instance of the <see cref="LiveKitTokenBuilder"/> class.
    /// </summary>
    /// <param name="apiKey">The LiveKit API key.</param>
    /// <param name="apiSecret">The LiveKit API secret.</param>
    /// <param name="identity">The unique identity for the participant.</param>
    public LiveKitTokenBuilder(string apiKey, string apiSecret, string identity)
    {
        _apiKey = apiKey;
        _apiSecret = apiSecret;
        Identity = identity;

        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DictionaryKeyPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = false,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            Converters =
            {
                new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)
            }
        };
    }

    /// <inheritdoc/>
    public ILiveKitTokenBuilder WithParticipantName(string name)
    {
        Name = name;

        return this;
    }

    /// <inheritdoc/>
    public ILiveKitTokenBuilder WithMetadata(string metadata)
    {
        Metadata = metadata;

        return this;
    }

    /// <inheritdoc/>
    public ILiveKitTokenBuilder WithAttribute(string key, string value)
    {
        Attributes ??= new Dictionary<string, string>();
        Attributes[key] = value;

        return this;
    }

    /// <inheritdoc/>
    public ILiveKitTokenBuilder WithAttributeIf(bool cond, string key, string value)
    {
        if (!cond)
        {
            return this;
        }

        Attributes ??= new Dictionary<string, string>();
        Attributes[key] = value;

        return this;
    }

    /// <inheritdoc/>
    public ILiveKitTokenBuilder WithAttributes(IDictionary<string, string> attributes)
    {
        Attributes = attributes;

        return this;
    }

    /// <inheritdoc/>
    public ILiveKitTokenBuilder WithKind(string kind)
    {
        Kind = kind;

        return this;
    }

    /// <inheritdoc/>
    public ILiveKitTokenBuilder WithKindDetails(params string[] kindDetails)
    {
        KindDetails = kindDetails;

        return this;
    }

    /// <inheritdoc/>
    public ILiveKitTokenBuilder WithRoomPreset(string roomPreset)
    {
        RoomPreset = roomPreset;

        return this;
    }

    /// <inheritdoc/>
    public ILiveKitTokenBuilder WithVideoGrant(Action<VideoGrant> configureVideoGrant)
    {
        var videoGrant = new VideoGrant();
        configureVideoGrant.Invoke(videoGrant);
        VideoGrant = videoGrant;

        return this;
    }

    /// <inheritdoc/>
    public ILiveKitTokenBuilder WithVideoGrant(VideoGrant videoGrant)
    {
        VideoGrant = videoGrant;

        return this;
    }

    /// <inheritdoc/>
    public ILiveKitTokenBuilder WithSipGrant(Action<SipGrant> configureSipGrant)
    {
        var sipGrant = new SipGrant();
        configureSipGrant.Invoke(sipGrant);
        SipGrant = sipGrant;

        return this;
    }

    /// <inheritdoc/>
    public ILiveKitTokenBuilder WithSipGrant(SipGrant sipGrant)
    {
        SipGrant = sipGrant;

        return this;
    }

    /// <inheritdoc/>
    public ILiveKitTokenBuilder WithAgentGrant(Action<AgentGrant> configureAgentGrant)
    {
        var agentGrant = new AgentGrant();
        configureAgentGrant.Invoke(agentGrant);
        AgentGrant = agentGrant;

        return this;
    }

    /// <inheritdoc/>
    public ILiveKitTokenBuilder WithAgentGrant(AgentGrant agentGrant)
    {
        AgentGrant = agentGrant;

        return this;
    }

    /// <inheritdoc/>
    public ILiveKitTokenBuilder WithInferenceGrant(Action<InferenceGrant> configureInferenceGrant)
    {
        var inferenceGrant = new InferenceGrant();
        configureInferenceGrant.Invoke(inferenceGrant);
        InferenceGrant = inferenceGrant;

        return this;
    }

    /// <inheritdoc/>
    public ILiveKitTokenBuilder WithInferenceGrant(InferenceGrant inferenceGrant)
    {
        InferenceGrant = inferenceGrant;

        return this;
    }

    /// <inheritdoc/>
    public ILiveKitTokenBuilder WithObservabilityGrant(Action<ObservabilityGrant> configureObservabilityGrant)
    {
        var observabilityGrant = new ObservabilityGrant();
        configureObservabilityGrant.Invoke(observabilityGrant);
        ObservabilityGrant = observabilityGrant;

        return this;
    }

    /// <inheritdoc/>
    public ILiveKitTokenBuilder WithObservabilityGrant(ObservabilityGrant observabilityGrant)
    {
        ObservabilityGrant = observabilityGrant;

        return this;
    }

    /// <inheritdoc/>
    public ILiveKitTokenBuilder WithAgentEndpointGrant(Action<AgentEndpointGrant> configureAgentEndpointGrant)
    {
        var agentEndpointGrant = new AgentEndpointGrant();
        configureAgentEndpointGrant.Invoke(agentEndpointGrant);
        AgentEndpointGrant = agentEndpointGrant;

        return this;
    }

    /// <inheritdoc/>
    public ILiveKitTokenBuilder WithAgentEndpointGrant(AgentEndpointGrant agentEndpointGrant)
    {
        AgentEndpointGrant = agentEndpointGrant;

        return this;
    }

    /// <inheritdoc/>
    public ILiveKitTokenBuilder WithAgentThreadGrant(Action<AgentThreadGrant> configureAgentThreadGrant)
    {
        var agentThreadGrant = new AgentThreadGrant();
        configureAgentThreadGrant.Invoke(agentThreadGrant);
        AgentThreadGrant = agentThreadGrant;

        return this;
    }

    /// <inheritdoc/>
    public ILiveKitTokenBuilder WithAgentThreadGrant(AgentThreadGrant agentThreadGrant)
    {
        AgentThreadGrant = agentThreadGrant;

        return this;
    }

    /// <inheritdoc/>
    public ILiveKitTokenBuilder WithAgentDatabaseGrant(Action<AgentDatabaseGrant> configureAgentDatabaseGrant)
    {
        var agentDatabaseGrant = new AgentDatabaseGrant();
        configureAgentDatabaseGrant.Invoke(agentDatabaseGrant);
        AgentDatabaseGrant = agentDatabaseGrant;

        return this;
    }

    /// <inheritdoc/>
    public ILiveKitTokenBuilder WithAgentDatabaseGrant(AgentDatabaseGrant agentDatabaseGrant)
    {
        AgentDatabaseGrant = agentDatabaseGrant;

        return this;
    }

    /// <inheritdoc/>
    public ILiveKitTokenBuilder WithRoomConfiguration(Action<RoomConfiguration> configureRoomConfiguration)
    {
        var roomConfiguration = new RoomConfiguration();
        configureRoomConfiguration.Invoke(roomConfiguration);
        RoomConfiguration = roomConfiguration;

        return this;
    }

    /// <inheritdoc/>
    public ILiveKitTokenBuilder WithRoomConfiguration(RoomConfiguration roomConfiguration)
    {
        RoomConfiguration = roomConfiguration;

        return this;
    }

    /// <inheritdoc/>
    public ILiveKitTokenBuilder WithTimeToLive(TimeSpan ttl)
    {
        Ttl = ttl;

        return this;
    }

    /// <inheritdoc/>
    public string ToJwt()
    {
        var now = DateTime.UtcNow;
        List<Claim> claims =
        [
            new(LiveKitClaims.Identity, Identity, ClaimValueTypes.String),
        ];

        if (!string.IsNullOrWhiteSpace(Name))
        {
            claims.Add(new Claim(LiveKitClaims.Name, Name, ClaimValueTypes.String));
        }

        if (!string.IsNullOrWhiteSpace(Metadata))
        {
            claims.Add(new Claim(LiveKitClaims.Metadata, Metadata, ClaimValueTypes.String));
        }

        if (!string.IsNullOrWhiteSpace(Kind))
        {
            claims.Add(new Claim(LiveKitClaims.Kind, Kind, ClaimValueTypes.String));
        }

        if (KindDetails is not null && KindDetails.Length > 0)
        {
            var kindDetailsJson = JsonSerializer.Serialize(KindDetails, _jsonOptions);
            claims.Add(new Claim(LiveKitClaims.KindDetails, kindDetailsJson, JsonClaimValueTypes.JsonArray));
        }

        if (!string.IsNullOrWhiteSpace(RoomPreset))
        {
            claims.Add(new Claim(LiveKitClaims.RoomPreset, RoomPreset, ClaimValueTypes.String));
        }

        if (Attributes is not null && Attributes.Count > 0)
        {
            var attributesJson = JsonSerializer.Serialize(Attributes, _jsonOptions);
            claims.Add(new Claim(LiveKitClaims.Attributes, attributesJson, JsonClaimValueTypes.Json));
        }

        if (VideoGrant is not null)
        {
            var videoGrantJson = JsonSerializer.Serialize(VideoGrant, _jsonOptions);
            claims.Add(new Claim(LiveKitClaims.Video, videoGrantJson, JsonClaimValueTypes.Json));
        }

        if (SipGrant is not null)
        {
            var sipGrantJson = JsonSerializer.Serialize(SipGrant, _jsonOptions);
            claims.Add(new Claim(LiveKitClaims.Sip, sipGrantJson, JsonClaimValueTypes.Json));
        }

        if (AgentGrant is not null)
        {
            var agentGrantJson = JsonSerializer.Serialize(AgentGrant, _jsonOptions);
            claims.Add(new Claim(LiveKitClaims.Agent, agentGrantJson, JsonClaimValueTypes.Json));
        }

        if (InferenceGrant is not null)
        {
            var inferenceGrantJson = JsonSerializer.Serialize(InferenceGrant, _jsonOptions);
            claims.Add(new Claim(LiveKitClaims.Inference, inferenceGrantJson, JsonClaimValueTypes.Json));
        }

        if (ObservabilityGrant is not null)
        {
            var observabilityGrantJson = JsonSerializer.Serialize(ObservabilityGrant, _jsonOptions);
            claims.Add(new Claim(LiveKitClaims.Observability, observabilityGrantJson, JsonClaimValueTypes.Json));
        }

        if (AgentEndpointGrant is not null)
        {
            var agentEndpointGrantJson = JsonSerializer.Serialize(AgentEndpointGrant, _jsonOptions);
            claims.Add(new Claim(LiveKitClaims.AgentEndpoint, agentEndpointGrantJson, JsonClaimValueTypes.Json));
        }

        if (AgentThreadGrant is not null)
        {
            var agentThreadGrantJson = JsonSerializer.Serialize(AgentThreadGrant, _jsonOptions);
            claims.Add(new Claim(LiveKitClaims.AgentThread, agentThreadGrantJson, JsonClaimValueTypes.Json));
        }

        if (AgentDatabaseGrant is not null)
        {
            var agentDatabaseGrantJson = JsonSerializer.Serialize(AgentDatabaseGrant, _jsonOptions);
            claims.Add(new Claim(LiveKitClaims.AgentDatabase, agentDatabaseGrantJson, JsonClaimValueTypes.Json));
        }

        if (RoomConfiguration is not null)
        {
            // RoomConfiguration is a protobuf type, so we use protobuf's JSON formatter
            var roomConfigJson = JsonFormatter.Default.Format(RoomConfiguration);
            claims.Add(new Claim(LiveKitClaims.RoomConfig, roomConfigJson, JsonClaimValueTypes.Json));
        }

        var secret = Encoding.UTF8.GetBytes(_apiSecret);
        var signingCredentials = new SigningCredentials(new SymmetricSecurityKey(secret), SecurityAlgorithms.HmacSha256);

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = _apiKey,
            NotBefore = now,
            Expires = now.Add(Ttl),
            IssuedAt = now,
            SigningCredentials = signingCredentials,
            Subject = new ClaimsIdentity(claims)
        };

        var tokenHandler = new JsonWebTokenHandler();

        return tokenHandler.CreateToken(descriptor);
    }
}

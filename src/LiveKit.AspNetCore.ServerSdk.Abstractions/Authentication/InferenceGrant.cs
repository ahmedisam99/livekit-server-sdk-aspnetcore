namespace LiveKit.Authentication;

/// <summary>
/// Inference grant containing permissions for LiveKit Inference.
/// <para>
/// In order to use LiveKit Inference, permission must be granted in the inference field of the JWT.
/// See <see href="https://docs.livekit.io/home/get-started/authentication/">LiveKit Authentication Documentation</see> for more information.
/// </para>
/// </summary>
public sealed class InferenceGrant
{
    /// <summary>
    /// Permission to use all inference features (LLM, STT, TTS).
    /// </summary>
    public bool? Perform { get; set; }
}

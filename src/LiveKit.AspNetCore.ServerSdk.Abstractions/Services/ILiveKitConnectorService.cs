using System.Threading;
using System.Threading.Tasks;
using LiveKit.Proto;

namespace LiveKit.Services;

/// <summary>
/// Service for managing WhatsApp and Twilio call connectors.
/// <para>
/// Provides methods for dialing, connecting, accepting, and disconnecting WhatsApp and Twilio calls.
/// </para>
/// </summary>
public interface ILiveKitConnectorService
{
    /// <summary>
    /// Dials an outbound WhatsApp call.
    /// </summary>
    /// <exception cref="LiveKitApiException">Thrown when the server returns a non-success HTTP status code.</exception>
    Task<DialWhatsAppCallResponse> DialWhatsAppCallAsync(DialWhatsAppCallRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Disconnects an active WhatsApp call.
    /// </summary>
    /// <exception cref="LiveKitApiException">Thrown when the server returns a non-success HTTP status code.</exception>
    Task<DisconnectWhatsAppCallResponse> DisconnectWhatsAppCallAsync(DisconnectWhatsAppCallRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Connects to a WhatsApp call.
    /// </summary>
    /// <exception cref="LiveKitApiException">Thrown when the server returns a non-success HTTP status code.</exception>
    Task<ConnectWhatsAppCallResponse> ConnectWhatsAppCallAsync(ConnectWhatsAppCallRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Accepts an incoming WhatsApp call.
    /// </summary>
    /// <exception cref="LiveKitApiException">Thrown when the server returns a non-success HTTP status code.</exception>
    Task<AcceptWhatsAppCallResponse> AcceptWhatsAppCallAsync(AcceptWhatsAppCallRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Connects to a Twilio call.
    /// </summary>
    /// <exception cref="LiveKitApiException">Thrown when the server returns a non-success HTTP status code.</exception>
    Task<ConnectTwilioCallResponse> ConnectTwilioCallAsync(ConnectTwilioCallRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Starts a sensitive input on a WhatsApp or Twilio call, as <see cref="ILiveKitSipService.StartSIPSensitiveInputAsync"/> does on a SIP call.
    /// For LiveKit Cloud only, which does not support it yet.
    /// </summary>
    /// <exception cref="LiveKitApiException">
    /// Thrown when the server returns a non-success HTTP status code.
    /// <see cref="LiveKitApiException.Meta"/> can hold the reason in <c>sensitive_input_reason</c>, named after a <see cref="SensitiveInputErrorReason"/>.
    /// </exception>
    Task<SensitiveInputInfo> StartConnectorSensitiveInputAsync(StartConnectorSensitiveInputRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Stops a sensitive input on a WhatsApp or Twilio call.
    /// For LiveKit Cloud only, which does not support it yet.
    /// </summary>
    /// <exception cref="LiveKitApiException">
    /// Thrown when the server returns a non-success HTTP status code.
    /// <see cref="LiveKitApiException.Meta"/> can hold the reason in <c>sensitive_input_reason</c>, named after a <see cref="SensitiveInputErrorReason"/>.
    /// </exception>
    Task<StopSensitiveInputResponse> StopConnectorSensitiveInputAsync(StopConnectorSensitiveInputRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists the sensitive inputs of a WhatsApp or Twilio call.
    /// For LiveKit Cloud only, which does not support it yet.
    /// </summary>
    /// <exception cref="LiveKitApiException">
    /// Thrown when the server returns a non-success HTTP status code.
    /// <see cref="LiveKitApiException.Meta"/> can hold the reason in <c>sensitive_input_reason</c>, named after a <see cref="SensitiveInputErrorReason"/>.
    /// </exception>
    Task<ListSensitiveInputsResponse> ListConnectorSensitiveInputsAsync(ListConnectorSensitiveInputsRequest request, CancellationToken cancellationToken = default);
}

using System.Text.Json;
using FluentAssertions;
using LiveKit.Authentication;
using LiveKit.Proto;
using LiveKit.Services;
using LiveKit.Tests.Helpers;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace LiveKit.Tests.Services;

public class LiveKitConnectorServiceTests
{
    private static LiveKitConnectorService CreateService(MockHttpMessageHandler handler)
    {
        var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://livekit.example.com") };
        var tokenService = new LiveKitTokenService(Options.Create(new LiveKitOptions
        {
            ApiKey = "test-api-key",
            ApiSecret = "test-api-secret-that-is-long-enough"
        }));
        return new LiveKitConnectorService(httpClient, NullLogger<LiveKitConnectorService>.Instance, tokenService);
    }

    [Fact]
    public async Task ListConnectorSensitiveInputsAsync_SendsCallIdAndParsesResponse()
    {
        var handler = MockHttpMessageHandler.WithJsonResponse("{\"sensitiveInputs\": [{\"sensitiveInputId\": \"SI_123\"}]}");
        var service = CreateService(handler);

        var response = await service.ListConnectorSensitiveInputsAsync(new ListConnectorSensitiveInputsRequest { TwilioCallId = "call-123" });

        handler.LastRequest!.RequestUri!.PathAndQuery.Should().Be("/twirp/livekit.Connector/ListConnectorSensitiveInputs");
        JsonDocument.Parse(handler.LastRequestBody!).RootElement.GetProperty("twilioCallId").GetString().Should().Be("call-123");
        response.SensitiveInputs.Should().ContainSingle(input => input.SensitiveInputId == "SI_123");
    }
}

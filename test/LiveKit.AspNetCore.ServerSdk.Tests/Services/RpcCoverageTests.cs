using System.Reflection;
using FluentAssertions;
using FluentAssertions.Execution;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using LiveKit.Services;
using LiveKit.Tests.Helpers;
using Microsoft.Extensions.DependencyInjection;

namespace LiveKit.Tests.Services;

public class RpcCoverageTests
{
    private static readonly Assembly Abstractions = typeof(ILiveKitRoomService).Assembly;

    [Fact]
    public async Task Services_CallEveryRpcInTheProtocolAndNoOthers()
    {
        var handler = MockHttpMessageHandler.WithEmptyResponse();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddLiveKit(options =>
        {
            options.ApiKey = "test-key";
            options.ApiSecret = "test-api-secret-that-is-long-enough";
            options.BaseUrl = "https://livekit.example.com";
        });
        services.ConfigureHttpClientDefaults(builder => builder.ConfigurePrimaryHttpMessageHandler(() => handler));
        await using var provider = services.BuildServiceProvider();

        var called = new List<string>();
        foreach (var method in ServiceMethods())
        {
            var service = provider.GetRequiredService(method.DeclaringType!);
            var request = Activator.CreateInstance(method.GetParameters()[0].ParameterType);

            await (Task)method.Invoke(service, [request, CancellationToken.None])!;

            called.Add(handler.LastRequest!.RequestUri!.AbsolutePath);
        }

        var routes = ProtocolRoutes();
        using var scope = new AssertionScope();
        routes.Should().NotBeEmpty();
        routes.Except(called).Should().BeEmpty("every RPC in the protos needs a method here");
        called.Except(routes).Should().BeEmpty("a method here needs an RPC in the protos");
    }

    private static IEnumerable<MethodInfo> ServiceMethods() =>
        Abstractions.GetExportedTypes()
            .Where(type => type.IsInterface && type.Namespace == typeof(ILiveKitRoomService).Namespace)
            .SelectMany(type => type.GetMethods())
            .Where(method => typeof(IMessage).IsAssignableFrom(method.GetParameters()[0].ParameterType));

    private static List<string> ProtocolRoutes() =>
        Abstractions.GetExportedTypes()
            .Select(type => type.GetProperty("Descriptor", BindingFlags.Public | BindingFlags.Static))
            .Where(property => property?.PropertyType == typeof(FileDescriptor))
            .SelectMany(property => ((FileDescriptor)property!.GetValue(null)!).Services)
            .SelectMany(service => service.Methods.Select(method => $"/twirp/{service.FullName}/{method.Name}"))
            .ToList();
}

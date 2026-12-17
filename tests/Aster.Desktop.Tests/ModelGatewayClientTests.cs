using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Aster.Desktop.Services;
using Xunit;

namespace Aster.Desktop.Tests;

public sealed class ModelGatewayClientTests
{
    [Fact]
    public async Task RejectsNonLoopbackHttpBeforeSending()
    {
        var handler = new RecordingHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{\"choices\":[]}")
        });
        using var client = new ModelGatewayClient(new HttpClient(handler));
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            client.CompleteAsync("http://example.com/v1", "key", "{}", CancellationToken.None));
        Assert.Equal(0, handler.CallCount);
    }

    [Fact]
    public async Task ProviderErrorDoesNotExposeResponseBody()
    {
        const string secretEcho = "provider echoed sensitive prompt text";
        var handler = new RecordingHandler(_ => new HttpResponseMessage(HttpStatusCode.TooManyRequests)
        {
            Content = new StringContent(secretEcho)
        });
        using var client = new ModelGatewayClient(new HttpClient(handler));
        var error = await Assert.ThrowsAsync<ModelProviderException>(() =>
            client.CompleteAsync("https://provider.example/v1", "key", "{}", CancellationToken.None));
        Assert.Equal(429, error.StatusCode);
        Assert.DoesNotContain(secretEcho, error.Message);
    }

    [Fact]
    public async Task SendsBearerKeyToConfiguredChatCompletionsEndpoint()
    {
        var handler = new RecordingHandler(request =>
        {
            Assert.Equal("https://provider.example/v1/chat/completions", request.RequestUri!.ToString());
            Assert.Equal("Bearer", request.Headers.Authorization!.Scheme);
            Assert.Equal("test-key", request.Headers.Authorization.Parameter);
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{\"choices\":[{\"message\":{\"content\":\"ok\"}}]}")
            };
        });
        using var client = new ModelGatewayClient(new HttpClient(handler));
        var body = await client.CompleteAsync("https://provider.example/v1", "test-key", "{}", CancellationToken.None);
        Assert.Contains("\"choices\"", body);
        Assert.Equal(1, handler.CallCount);
    }

    [Fact]
    public async Task RejectsOversizedProviderResponse()
    {
        var handler = new RecordingHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(new string('x', (2 * 1024 * 1024) + 1))
        });
        using var client = new ModelGatewayClient(new HttpClient(handler));
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            client.CompleteAsync("https://provider.example/v1", "key", "{}", CancellationToken.None));
        Assert.Contains("2 MB", error.Message);
    }

    [Theory]
    [InlineData("https://user:password@provider.example/v1")]
    [InlineData("https://provider.example/v1?api_key=secret")]
    [InlineData("https://provider.example/v1#fragment")]
    public async Task RejectsEndpointsContainingUserInfoQueryOrFragment(string endpoint)
    {
        var handler = new RecordingHandler(_ => new HttpResponseMessage(HttpStatusCode.OK));
        using var client = new ModelGatewayClient(new HttpClient(handler));
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            client.CompleteAsync(endpoint, "key", "{}", CancellationToken.None));
        Assert.Equal(0, handler.CallCount);
    }

    [Fact]
    public async Task HonorsCancellationBeforeSendingRequest()
    {
        var handler = new RecordingHandler(_ => new HttpResponseMessage(HttpStatusCode.OK));
        using var client = new ModelGatewayClient(new HttpClient(handler));
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            client.CompleteAsync("https://provider.example/v1", "key", "{}", cancellation.Token));
        Assert.Equal(0, handler.CallCount);
    }

    private sealed class RecordingHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage> _response;
        public int CallCount { get; private set; }

        public RecordingHandler(Func<HttpRequestMessage, HttpResponseMessage> response) => _response = response;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            CallCount++;
            return Task.FromResult(_response(request));
        }
    }
}

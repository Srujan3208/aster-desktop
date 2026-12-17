using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Aster.Desktop.Services;
using Xunit;

namespace Aster.Desktop.Tests;

public sealed class ModelPlannerServiceTests
{
    [Fact]
    public async Task BuildsMultimodalRequestAndParsesValidatedContractShape()
    {
        const string planJson = "{\"message\":\"I can continue safely.\",\"actions\":[{\"type\":\"wait\",\"milliseconds\":250}]}";
        var handler = new StubHandler("{\"choices\":[{\"message\":{\"content\":" + JsonSerializer.Serialize(planJson) + "}}]}");
        using var gateway = new ModelGatewayClient(new HttpClient(handler));
        using var planner = new ModelPlannerService(gateway);

        var plan = await planner.CreatePlanAsync("https://provider.example/v1", "vision-model", "test-key",
            "Inspect this screen", new byte[] { 1, 2, 3 }, CancellationToken.None, "Button: Continue");

        Assert.Equal("I can continue safely.", plan.Message);
        Assert.Single(plan.Actions);
        Assert.Equal("wait", plan.Actions[0].Type);
        Assert.Equal(250, plan.Actions[0].Milliseconds);

        using var request = JsonDocument.Parse(handler.RequestBody!);
        Assert.Equal("vision-model", request.RootElement.GetProperty("model").GetString());
        var messages = request.RootElement.GetProperty("messages");
        Assert.Equal("system", messages[0].GetProperty("role").GetString());
        var userContent = messages[1].GetProperty("content");
        Assert.Contains("Inspect this screen", userContent[0].GetProperty("text").GetString());
        Assert.Contains("Button: Continue", userContent[0].GetProperty("text").GetString());
        Assert.Equal("data:image/png;base64,AQID", userContent[1].GetProperty("image_url").GetProperty("url").GetString());
    }

    [Fact]
    public async Task RejectsMalformedProviderEnvelope()
    {
        var handler = new StubHandler("{\"choices\":[]}");
        using var gateway = new ModelGatewayClient(new HttpClient(handler));
        using var planner = new ModelPlannerService(gateway);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            planner.CreatePlanAsync("https://provider.example/v1", "vision-model", "key",
                "Inspect", new byte[] { 1 }, CancellationToken.None));
    }

    [Fact]
    public async Task RejectsUnknownActionPropertiesInsteadOfSilentlyIgnoringThem()
    {
        const string planJson = "{\"message\":\"Unsafe shape\",\"actions\":[{\"type\":\"wait\",\"milliseconds\":1,\"shell\":\"whoami\"}]}";
        var handler = new StubHandler("{\"choices\":[{\"message\":{\"content\":" + JsonSerializer.Serialize(planJson) + "}}]}");
        using var gateway = new ModelGatewayClient(new HttpClient(handler));
        using var planner = new ModelPlannerService(gateway);

        await Assert.ThrowsAsync<JsonException>(() =>
            planner.CreatePlanAsync("https://provider.example/v1", "vision-model", "key",
                "Inspect", new byte[] { 1 }, CancellationToken.None));
    }

    private sealed class StubHandler : HttpMessageHandler
    {
        private readonly string _response;
        public string? RequestBody { get; private set; }

        public StubHandler(string response) => _response = response;

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            RequestBody = await request.Content!.ReadAsStringAsync().ConfigureAwait(false);
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(_response)
            };
        }
    }
}

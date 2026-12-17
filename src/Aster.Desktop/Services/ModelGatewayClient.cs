using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;

namespace Aster.Desktop.Services;

/// <summary>
/// Local model-provider transport. It accepts only HTTPS endpoints (or loopback for
/// development), bounds response size, honours cancellation and never exposes provider
/// response bodies because they may contain echoed prompts or other sensitive data.
/// </summary>
public sealed class ModelGatewayClient : IDisposable
{
    private const int MaximumResponseBytes = 2 * 1024 * 1024;
    private readonly HttpClient _http;

    public ModelGatewayClient() : this(new HttpClient { Timeout = TimeSpan.FromSeconds(90) }) { }

    public ModelGatewayClient(HttpClient http)
    {
        _http = http ?? throw new ArgumentNullException(nameof(http));
    }

    public async Task<string> CompleteAsync(string baseUrl, string apiKey, string payload,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new InvalidOperationException("Configure an API key in Settings.");
        if (!Uri.TryCreate(baseUrl?.Trim(), UriKind.Absolute, out var endpoint) ||
            (endpoint.Scheme != Uri.UriSchemeHttps && !(endpoint.IsLoopback && endpoint.Scheme == Uri.UriSchemeHttp)) ||
            !string.IsNullOrEmpty(endpoint.UserInfo) || !string.IsNullOrEmpty(endpoint.Query) ||
            !string.IsNullOrEmpty(endpoint.Fragment))
            throw new InvalidOperationException("The model endpoint must use HTTPS. HTTP is allowed only for localhost development.");
        if (string.IsNullOrWhiteSpace(payload))
            throw new ArgumentException("A model request payload is required.", nameof(payload));

        var requestUri = new Uri(endpoint.ToString().TrimEnd('/') + "/chat/completions", UriKind.Absolute);
        using var request = new HttpRequestMessage(HttpMethod.Post, requestUri);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
        request.Content = new StringContent(payload, Encoding.UTF8, "application/json");

        using var response = await _http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
            .ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
            throw new ModelProviderException((int)response.StatusCode, response.StatusCode.ToString());

        var declaredLength = response.Content.Headers.ContentLength;
        if (declaredLength.HasValue && declaredLength.Value > MaximumResponseBytes)
            throw new InvalidOperationException("The model provider response exceeded the 2 MB safety limit.");

        using var stream = await response.Content.ReadAsStreamAsync().ConfigureAwait(false);
        using var buffer = new MemoryStream();
        var chunk = new byte[16 * 1024];
        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var read = await stream.ReadAsync(chunk, 0, chunk.Length, cancellationToken).ConfigureAwait(false);
            if (read == 0) break;
            if (buffer.Length + read > MaximumResponseBytes)
                throw new InvalidOperationException("The model provider response exceeded the 2 MB safety limit.");
            buffer.Write(chunk, 0, read);
        }
        return Encoding.UTF8.GetString(buffer.ToArray());
    }

    public void Dispose() => _http.Dispose();
}

public sealed class ModelProviderException : InvalidOperationException
{
    public int StatusCode { get; }
    public string ProviderStatus { get; }

    public ModelProviderException(int statusCode, string providerStatus)
        : base($"The configured model provider returned HTTP {statusCode} ({providerStatus}). Check the endpoint, model and provider dashboard.")
    {
        StatusCode = statusCode;
        ProviderStatus = providerStatus;
    }
}

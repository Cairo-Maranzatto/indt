namespace ContratacaoService.Adapters.Inbound.Api;

using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using ContratacaoService.Application;
using ContratacaoService.Domain;
using Microsoft.Extensions.Configuration;

public sealed class HttpPropostaStatusSource : IPropostaStatusSource
{
    private readonly HttpClient _http;
    private readonly IConfiguration _configuration;

    public HttpPropostaStatusSource(HttpClient http, IConfiguration configuration)
    {
        _http = http;
        _configuration = configuration;
    }

    public async Task<PropostaStatus?> GetStatusAsync(Guid propostaId, CancellationToken cancellationToken)
    {
        var baseUrl = _configuration["PropostaService:BaseUrl"];
        if (string.IsNullOrWhiteSpace(baseUrl))
        {
            return null;
        }

        var token = await GetTokenAsync(baseUrl, cancellationToken);
        if (string.IsNullOrWhiteSpace(token))
        {
            return null;
        }

        using var request = new HttpRequestMessage(HttpMethod.Get, $"{baseUrl.TrimEnd('/')}/propostas/{propostaId}");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        using var response = await _http.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        var dto = JsonSerializer.Deserialize<PropostaDto>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
        });

        return dto is null ? null : (PropostaStatus)dto.Status;
    }

    private async Task<string?> GetTokenAsync(string baseUrl, CancellationToken cancellationToken)
    {
        var username = _configuration["Auth:Username"];
        var password = _configuration["Auth:Password"];

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            return null;
        }

        var body = JsonSerializer.Serialize(new { username, password });
        using var request = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl.TrimEnd('/')}/auth/token")
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json"),
        };

        using var response = await _http.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        var dto = JsonSerializer.Deserialize<TokenDto>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
        });

        return dto?.AccessToken;
    }

    private sealed class TokenDto
    {
        [JsonPropertyName("access_token")]
        public string? AccessToken { get; set; }
    }

    private sealed class PropostaDto
    {
        public int Status { get; set; }
    }
}

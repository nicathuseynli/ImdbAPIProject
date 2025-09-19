using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Watchlist.Domain.Abstractions;

namespace Watchlist.Infrastructure.External
{
    public sealed class TmdbClient : ITmdbClient
    {
        private readonly HttpClient _http;
        private readonly string _apiKey;
        private readonly ILogger<TmdbClient> _logger;

        public TmdbClient(HttpClient http, IConfiguration cfg, ILogger<TmdbClient> logger)
        {
            _http = http;
            _logger = logger;
            _apiKey = cfg["Tmdb:ApiKey"] ?? throw new InvalidOperationException("Tmdb:ApiKey missing");
        }

        public async Task<IReadOnlyList<TmdbSearchResult>> SearchAsync(string query, CancellationToken ct = default)
        {
            var url = $"search/movie?query={Uri.EscapeDataString(query)}&api_key={_apiKey}";
            using var resp = await _http.GetAsync(url, ct);

            if (!resp.IsSuccessStatusCode)
            {
                var body = await resp.Content.ReadAsStringAsync(ct);
                _logger.LogWarning("TMDb search failed: {Status} {Body}", (int)resp.StatusCode, body);
                return Array.Empty<TmdbSearchResult>();
            }

            var dto = await resp.Content.ReadFromJsonAsync<SearchResponse>(
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }, ct);

            return dto?.Results?.Select(x =>
                new TmdbSearchResult(x.Id, x.Title, x.Overview, x.PosterPath)).ToList()
                ?? new List<TmdbSearchResult>();
        }

        public async Task<TmdbMovieDetails?> GetMovieDetailsAsync(int movieId, CancellationToken ct = default)
        {
            var url = $"movie/{movieId}?api_key={_apiKey}";
            using var resp = await _http.GetAsync(url, ct);

            if (!resp.IsSuccessStatusCode)
            {
                var body = await resp.Content.ReadAsStringAsync(ct);
                _logger.LogWarning("TMDb details failed for {Id}: {Status} {Body}", movieId, (int)resp.StatusCode, body);
                return null;
            }

            return await resp.Content.ReadFromJsonAsync<TmdbMovieDetails>(
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }, ct);
        }

        public string? BuildPosterUrl(string? posterPath, int width = 500)
            => string.IsNullOrWhiteSpace(posterPath)
                ? null
                : $"https://image.tmdb.org/t/p/w{width}{posterPath}";

        private sealed record SearchResponse(List<SearchItem>? Results);

        private sealed record SearchItem(
            int Id,
            string Title,
            string Overview,
            [property: JsonPropertyName("poster_path")] string? PosterPath
        );
    }
}

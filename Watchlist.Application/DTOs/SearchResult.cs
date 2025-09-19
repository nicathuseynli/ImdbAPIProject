using System.Text.Json.Serialization;

namespace Watchlist.Application.DTOs;

public record SearchResult(
    int Id,
    string Title,
    string Overview,
    [property: JsonPropertyName("poster_path")] string? PosterPath
);

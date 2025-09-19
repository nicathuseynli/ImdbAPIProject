namespace Watchlist.Domain.Abstractions
{
    public interface ITmdbClient
    {
        Task<IReadOnlyList<TmdbSearchResult>> SearchAsync(string query, CancellationToken ct = default);
        Task<TmdbMovieDetails?> GetMovieDetailsAsync(int movieId, CancellationToken ct = default);
        string? BuildPosterUrl(string? posterPath, int width = 500);
    }

    public sealed record TmdbSearchResult(
        int Id,
        string Title,
        string Overview,
        string? PosterPath
    );

    public sealed record TmdbMovieDetails(
        int Id,
        string Title,
        string Overview,
        double VoteAverage,
        string? PosterPath
    );
}

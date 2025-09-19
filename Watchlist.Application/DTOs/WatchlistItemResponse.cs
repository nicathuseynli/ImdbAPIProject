namespace Watchlist.Application.DTOs;

public record WatchlistItemResponse(
    int Id,
    string UserId,
    string ImdbId,
    string Title,
    string PosterUrl,
    double? Rating,
    bool IsWatched,
    DateTime? AddedDate
);

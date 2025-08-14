namespace Watchlist.API.Contracts;
public class ContractDto 
{
    public record AddWatchlistItemRequest(string UserId, string ImdbId);
    public record WatchlistItemResponse(int Id, string UserId, string ImdbId, string Title, string PosterUrl, bool IsWatched, DateTime? AddedDate);

    public record SearchResult(int Id, string Title, string Overview, string? PosterPath);
}

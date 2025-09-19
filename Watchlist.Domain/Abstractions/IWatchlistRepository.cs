using Watchlist.Domain.Entities;

public interface IWatchlistRepository
{
    Task AddAsync(WatchlistItem item, CancellationToken ct);
    Task<WatchlistItem?> GetAsync(int id, string userId, CancellationToken ct);
    Task<IReadOnlyList<WatchlistItem>> GetAllAsync(string userId, CancellationToken ct);
    Task<int> SaveChangesAsync(CancellationToken ct);
}

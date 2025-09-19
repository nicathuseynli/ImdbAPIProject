using Microsoft.EntityFrameworkCore;
using Watchlist.API.Data;
using Watchlist.Domain.Entities;

namespace Watchlist.Infrastructure.Repositories
{
    public class WatchlistRepository : IWatchlistRepository
    {
        private readonly WatchlistDbContext _db;
        public WatchlistRepository(WatchlistDbContext db) => _db = db;

        public async Task AddAsync(WatchlistItem item, CancellationToken ct) =>
            await _db.WatchlistItems.AddAsync(item, ct);

        public Task<WatchlistItem?> GetAsync(int id, string userId, CancellationToken ct) =>
            _db.WatchlistItems.FirstOrDefaultAsync(w => w.Id == id && w.UserId == userId, ct);

        public async Task<IReadOnlyList<WatchlistItem>> GetAllAsync(string userId, CancellationToken ct) =>
            await _db.WatchlistItems.Where(w => w.UserId == userId).ToListAsync(ct);

        public Task<int> SaveChangesAsync(CancellationToken ct) => _db.SaveChangesAsync(ct);
    }
}

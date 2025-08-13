using Microsoft.EntityFrameworkCore;
using System.Text;
using Watchlist.API.Data;

namespace Watchlist.API.Services
{
    public interface IOfferService
    {
        Task<int> SendWeeklyOffersAsync(CancellationToken ct = default);
    }

    public sealed class OfferService : IOfferService
    {
        private readonly WatchlistDbContext _db;
        private readonly IEmailService _email;
        private readonly ITmdbClient _tmdb;
        private readonly IConfiguration _cfg;

        public OfferService(WatchlistDbContext db, IEmailService email, ITmdbClient tmdb, IConfiguration cfg)
        { _db = db; _email = email; _tmdb = tmdb; _cfg = cfg; }

        public async Task<int> SendWeeklyOffersAsync(CancellationToken ct = default)
        {
            var emailTo = _cfg["Email:DebugSendTo"] ?? "dev@example.com";
            var sent = 0;

            var users = await _db.WatchlistItems.AsNoTracking().Select(x => x.UserId).Distinct().ToListAsync(ct);
            foreach (var user in users)
            {
                var pick = await _db.WatchlistItems
                    .Where(w => w.UserId == user && !w.IsWatched)
                    .OrderBy(w => w.AddedDate)
                    .FirstOrDefaultAsync(ct);

                if (pick == null) continue;

                if (!int.TryParse(pick.ImdbId, out var movieId)) continue;
                var details = await _tmdb.GetMovieDetailsAsync(movieId, ct);
                var poster = _tmdb.BuildPosterUrl(details?.poster_path);

                var html = new StringBuilder()
                    .Append($"<h2>{details?.title}</h2>")
                    .Append(details != null ? $"<p><strong>TMDb Rating:</strong> {details.vote_average:F1}</p>" : "")
                    .Append(!string.IsNullOrWhiteSpace(poster) ? $"<img src='{poster}' style='max-width:280px'/>" : "")
                    .Append($"<p>{details?.overview}</p>")
                    .ToString();

                await _email.SendAsync(emailTo, $"Your weekly pick: {details?.title}", html, ct);
                sent++;
            }

            return sent;
        }
    }
}

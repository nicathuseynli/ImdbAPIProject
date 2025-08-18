using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Watchlist.API.Data;
using Watchlist.API.Models;
using Watchlist.API.Services;
using static Watchlist.API.Contracts.ContractDto;

namespace Watchlist.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WatchlistController : ControllerBase
    {
        private readonly WatchlistDbContext _db;
        private readonly ITmdbClient _tmdb; 

        public WatchlistController(WatchlistDbContext db, ITmdbClient tmdb)
        {
            _db = db;
            _tmdb = tmdb;
        }

        [HttpGet("search")]//sorgu sonrasi list halinda filmi gosterir o ada uygun.API'a axtaris sorgusu gonderir
        public async Task<ActionResult<IReadOnlyList<SearchResult>>> Search([FromQuery] string q, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(q)) return BadRequest("Query is required");
            var items = await _tmdb.SearchAsync(q.Trim(), ct);
            return Ok(items);
        }

        [HttpPost]//Film elave olunabilir
        public async Task<ActionResult<WatchlistItemResponse>> Add([FromBody] AddWatchlistItemRequest req, CancellationToken ct)
        {
            if (!int.TryParse(req.ImdbId, out var movieId))
                return BadRequest("For now, ImdbId should be the numeric TMDb movie id.");
            //TMDb filmin melumatlarini cekir
            var details = await _tmdb.GetMovieDetailsAsync(movieId, ct);
            if (details is null) return NotFound("Movie not found on TMDb.");
            //posterin linkinni duzeldir
            var posterUrl = _tmdb.BuildPosterUrl(details.poster_path) ?? "";

            var entity = new WatchlistItem
            {
                UserId = req.UserId,
                ImdbId = req.ImdbId,
                Title = details.title,
                PosterUrl = posterUrl,
                IsWatched = false,
                AddedDate = DateTime.UtcNow
            };

            _db.WatchlistItems.Add(entity);
            await _db.SaveChangesAsync(ct);

            return CreatedAtAction(nameof(GetAll), new { userId = req.UserId },
                new WatchlistItemResponse(entity.Id, entity.UserId, entity.ImdbId, entity.Title, entity.PosterUrl, entity.IsWatched, entity.AddedDate));
        }

        [HttpGet("{userId}")]//izlenilen kinolari gormek
        public async Task<ActionResult<IReadOnlyList<WatchlistItemResponse>>> GetAll([FromRoute] string userId, CancellationToken ct)
        {
            //izlemesiyahisini istifadecinin id'ne gore cekir
            var items = await _db.WatchlistItems.AsNoTracking()
                .Where(w => w.UserId == userId)
                .OrderByDescending(w => w.AddedDate)
                .ToListAsync(ct);

            return Ok(items.Select(w =>
                new WatchlistItemResponse(w.Id, w.UserId, w.ImdbId, w.Title, w.PosterUrl, w.IsWatched, w.AddedDate))
                .ToList());
        }

        [HttpPut("{id:int}/watched")]
        public async Task<IActionResult> MarkWatched([FromRoute] int id, CancellationToken ct)
        {
            var item = await _db.WatchlistItems.FirstOrDefaultAsync(w => w.Id == id, ct);
            if (item is null) return NotFound();
            if (item.IsWatched) return NoContent();
            item.IsWatched = true;
            await _db.SaveChangesAsync(ct);
            return NoContent();
        }
    }
}

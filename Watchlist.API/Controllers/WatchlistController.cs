using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Watchlist.Application.DTOs;
using Watchlist.Domain.Abstractions;
using Watchlist.Domain.Entities;

namespace Watchlist.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WatchlistController : ControllerBase
    {
        private readonly IWatchlistRepository _repo;
        private readonly ITmdbClient _tmdb;

        public WatchlistController(IWatchlistRepository repo, ITmdbClient tmdb)
        {
            _repo = repo;
            _tmdb = tmdb;
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetUserWatchlist(string userId, CancellationToken ct)
        {
            var items = await _repo.GetAllAsync(userId, ct);
            return Ok(items);
        }

        [HttpGet("{userId}/{id:int}")]
        public async Task<IActionResult> GetById(string userId, int id, CancellationToken ct)
        {
            var item = await _repo.GetAsync(id, userId, ct);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] AddWatchlistItemRequest request, CancellationToken ct)
        {
            var entity = new WatchlistItem
            {
                UserId = request.UserId,
                ImdbId = request.ImdbId,
                Title = "temp-title",
                PosterUrl = "",
                IsWatched = false,
                AddedDate = DateTime.UtcNow
            };

            await _repo.AddAsync(entity, ct);
            await _repo.SaveChangesAsync(ct);

            return CreatedAtAction(nameof(GetById), new { userId = entity.UserId, id = entity.Id }, entity);
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string q, CancellationToken ct)
        {
            var results = await _tmdb.SearchAsync(q, ct);
            return Ok(results);
        }

        [HttpGet("movie/{id:int}")]
        public async Task<IActionResult> GetMovieDetails(int id, CancellationToken ct)
        {
            var details = await _tmdb.GetMovieDetailsAsync(id, ct);
            if (details == null) return NotFound();
            return Ok(details);
        }
    }
}

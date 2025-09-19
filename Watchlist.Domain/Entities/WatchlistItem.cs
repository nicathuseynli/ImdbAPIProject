namespace Watchlist.Domain.Entities;
public class WatchlistItem
{
    public int Id { get; set; }
    public string? UserId { get; set; }
    public string? ImdbId { get; set; }
    public string? Title { get; set; }
    public string? PosterUrl { get; set; }
    public double? Rating { get; set; }
    public bool IsWatched { get; set; }
    public DateTime? AddedDate { get; set; }
    public DateTime? LastOfferedAt { get; set;}
}

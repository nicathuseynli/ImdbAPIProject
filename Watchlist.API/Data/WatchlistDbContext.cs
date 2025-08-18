using Microsoft.EntityFrameworkCore;
using Watchlist.API.Models;

namespace Watchlist.API.Data
{
    public class WatchlistDbContext : DbContext
    {
        public WatchlistDbContext(DbContextOptions<WatchlistDbContext> options) : base(options) { }

        public DbSet<WatchlistItem> WatchlistItems => Set<WatchlistItem>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<WatchlistItem>(e =>
            {
                e.ToTable("watchlist_items");
                e.HasKey(w => w.Id);

                e.Property(w => w.UserId).IsRequired();
                e.Property(w => w.ImdbId).IsRequired();
                e.Property(w => w.Title).IsRequired();
                e.Property(w => w.PosterUrl).IsRequired();

                e.Property(w => w.Rating); 
                e.Property(w => w.IsWatched).HasDefaultValue(false);
                e.Property(w => w.AddedDate)
                    .HasDefaultValueSql("NOW()") //tarix avtomatik saxlanilir
                    .ValueGeneratedOnAdd();
                e.Property(w => w.LastOfferedAt);

                e.HasIndex(w => new { w.UserId, w.ImdbId }).IsUnique(); // eyni userin eyni filmi yaranmasinin qarsini alir
            });
        }
    }
}
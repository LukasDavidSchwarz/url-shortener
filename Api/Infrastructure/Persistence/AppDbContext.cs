using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    internal DbSet<LinkEntity> Links { get; set; }
    internal DbSet<ClickEntity> Clicks { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LinkEntity>(entity =>
        {
            entity.HasKey(e => e.Slug);
        });

        modelBuilder.Entity<ClickEntity>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne<LinkEntity>(c => c.Link)
                .WithMany(l => l.Clicks);
        });
    }
}

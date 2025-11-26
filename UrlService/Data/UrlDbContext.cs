using Microsoft.EntityFrameworkCore;
using UrlService.Models;

namespace UrlService.Data;

public class UrlDbContext : DbContext
{
    public UrlDbContext(DbContextOptions<UrlDbContext> options)
        : base(options)
    {
    }

    public DbSet<ShortenedUrl> ShortenedUrls { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ShortenedUrl>(entity =>
        {
            // Primary Key
            entity.HasKey(e => e.Id);

            // Indexes for performance
            entity.HasIndex(e => e.ShortCode).IsUnique();
            entity.HasIndex(e => e.CustomAlias).IsUnique();
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.CreatedAt);

            // Required fields
            entity.Property(e => e.OriginalUrl)
                .IsRequired()
                .HasMaxLength(2048);

            entity.Property(e => e.ShortCode)
                .IsRequired()
                .HasMaxLength(10);

            // Optional fields
            entity.Property(e => e.CustomAlias)
                .HasMaxLength(20);

            entity.Property(e => e.Title)
                .HasMaxLength(200);

            entity.Property(e => e.UserId)
                .HasMaxLength(450);

            // Default values
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");

            entity.Property(e => e.IsActive)
                .HasDefaultValue(true);

            entity.Property(e => e.ClickCount)
                .HasDefaultValue(0);
        });
    }
}

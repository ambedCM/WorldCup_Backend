namespace backend.Data;

using backend.Models;
using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Team> Teams { get; set; } = null!;
    public DbSet<Vote> Votes { get; set; } = null!;
    public DbSet<ResultSettings> ResultSettings { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // One user can vote only once
        modelBuilder.Entity<Vote>()
            .HasIndex(v => v.UserId)
            .IsUnique();

        // Seed initial ResultSettings
        modelBuilder.Entity<ResultSettings>().HasData(
            new ResultSettings
            {
                Id = 1,
                IsResultVisible = false,
                UpdatedAt = DateTime.UtcNow
            }
        );
    }
}

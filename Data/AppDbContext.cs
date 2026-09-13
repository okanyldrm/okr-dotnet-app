using Microsoft.EntityFrameworkCore;
using OkrDotnetApp.Entities;

namespace OkrDotnetApp.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Objective> Objectives => Set<Objective>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Objective>(entity =>
        {
            entity.HasKey(o => o.Id);
            entity.Property(o => o.Title).HasMaxLength(200).IsRequired();
            entity.Property(o => o.Description).HasMaxLength(1000);
            entity.Property(o => o.CreatedAt).HasDefaultValueSql("now()");
            entity.HasIndex(o => o.CreatedAt);
        });
    }
}

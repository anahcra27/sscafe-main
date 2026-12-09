
using Microsoft.EntityFrameworkCore;
using SSCafe.MenuManagement.Domain.Entities;

namespace SSCafe.MenuManagement.Infrastructure.Data;

public class MenuManagementDbContext : DbContext
{
    public MenuManagementDbContext(
        DbContextOptions<MenuManagementDbContext> options)
        : base(options)
    {
    }

    public DbSet<MenuCategory> MenuCategories { get; set; }

    public DbSet<MenuItem> MenuItems { get; set; }

    public DbSet<HeroBanner> HeroBanners { get; set; }

    public DbSet<AboutUs> AboutUs { get; set; }

    public DbSet<AboutFeature> AboutFeatures { get; set; }

    public DbSet<Review> Reviews { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Table mappings
        modelBuilder.Entity<MenuCategory>()
            .ToTable("MenuCategories");

        modelBuilder.Entity<MenuItem>()
            .ToTable("MenuItems");

        modelBuilder.Entity<HeroBanner>()
            .ToTable("HeroBanners");

        modelBuilder.Entity<AboutUs>()
            .ToTable("AboutUs");

        modelBuilder.Entity<AboutFeature>()
            .ToTable("AboutFeatures");

        modelBuilder.Entity<Review>()
            .ToTable("Reviews");

        // Primary keys
        modelBuilder.Entity<MenuCategory>()
            .HasKey(x => x.Id);

        modelBuilder.Entity<MenuItem>()
            .HasKey(x => x.Id);

        modelBuilder.Entity<HeroBanner>()
            .HasKey(x => x.Id);

        modelBuilder.Entity<AboutUs>()
            .HasKey(x => x.Id);

        modelBuilder.Entity<AboutFeature>()
            .HasKey(x => x.Id);

        modelBuilder.Entity<Review>()
            .HasKey(x => x.Id);

        // MenuItem and MenuCategory relationship
        // No navigation property required in MenuItem
        modelBuilder.Entity<MenuItem>()
            .HasOne<MenuCategory>()
            .WithMany()
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

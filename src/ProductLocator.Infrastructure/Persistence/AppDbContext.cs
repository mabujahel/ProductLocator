using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProductLocator.Domain.Entities;

namespace ProductLocator.Infrastructure.Persistence;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<Location> Locations => Set<Location>();
    public DbSet<ProductLocation> ProductLocations => Set<ProductLocation>();
    public DbSet<ProductImage> ProductImages => Set<ProductImage>();
    public DbSet<Partner> Partners => Set<Partner>();
    public DbSet<HomepageSection> HomepageSections => Set<HomepageSection>();
    public DbSet<SiteSetting> SiteSettings => Set<SiteSetting>();
    public DbSet<MediaFile> MediaFiles => Set<MediaFile>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        // ProductLocation composite key
        builder.Entity<ProductLocation>()
            .HasKey(pl => new { pl.ProductId, pl.LocationId });

        // SiteSetting key
        builder.Entity<SiteSetting>()
            .HasKey(s => s.Key);

        // Indexes
        builder.Entity<Product>()
            .HasIndex(p => p.Slug).IsUnique();
        builder.Entity<Product>()
            .HasIndex(p => p.Code);
        builder.Entity<Product>()
            .HasIndex(p => p.Status);
        builder.Entity<Product>()
            .HasIndex(p => p.IsFeatured);

        var seedDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        // Seed default homepage sections
        builder.Entity<HomepageSection>().HasData(
            new HomepageSection { Id = 1, SectionKey = "hero", SortOrder = 1, IsVisible = true, CreatedAt = seedDate, UpdatedAt = seedDate },
            new HomepageSection { Id = 2, SectionKey = "featured", SortOrder = 2, IsVisible = true, CreatedAt = seedDate, UpdatedAt = seedDate },
            new HomepageSection { Id = 3, SectionKey = "categories", SortOrder = 3, IsVisible = true, CreatedAt = seedDate, UpdatedAt = seedDate },
            new HomepageSection { Id = 4, SectionKey = "latest", SortOrder = 4, IsVisible = true, CreatedAt = seedDate, UpdatedAt = seedDate },
            new HomepageSection { Id = 5, SectionKey = "map", SortOrder = 5, IsVisible = true, CreatedAt = seedDate, UpdatedAt = seedDate },
            new HomepageSection { Id = 6, SectionKey = "statistics", SortOrder = 6, IsVisible = true, CreatedAt = seedDate, UpdatedAt = seedDate },
            new HomepageSection { Id = 7, SectionKey = "about", SortOrder = 7, IsVisible = true, CreatedAt = seedDate, UpdatedAt = seedDate },
            new HomepageSection { Id = 8, SectionKey = "partners", SortOrder = 8, IsVisible = true, CreatedAt = seedDate, UpdatedAt = seedDate },
            new HomepageSection { Id = 9, SectionKey = "contact", SortOrder = 9, IsVisible = true, CreatedAt = seedDate, UpdatedAt = seedDate }
        );

        // Seed default site settings
        builder.Entity<SiteSetting>().HasData(
            new SiteSetting { Key = "site.primaryColor", Value = "#2563eb", Group = "appearance" },
            new SiteSetting { Key = "site.secondaryColor", Value = "#7c3aed", Group = "appearance" },
            new SiteSetting { Key = "site.accentColor", Value = "#f59e0b", Group = "appearance" },
            new SiteSetting { Key = "site.fontFamily", Value = "Tajawal", Group = "appearance" },
            new SiteSetting { Key = "site.nameAr", Value = "منصة تحديد المنتجات", Group = "general" },
            new SiteSetting { Key = "site.nameEn", Value = "Product Locator Platform", Group = "general" },
            new SiteSetting { Key = "site.sloganAr", Value = "اعثر على منتجاتنا بالقرب منك", Group = "general" },
            new SiteSetting { Key = "site.sloganEn", Value = "Find our products near you", Group = "general" },
            new SiteSetting { Key = "site.email", Value = "info@example.com", Group = "contact" },
            new SiteSetting { Key = "site.phone", Value = "+966 50 000 0000", Group = "contact" },
            new SiteSetting { Key = "site.address", Value = "", Group = "contact" },
            new SiteSetting { Key = "site.facebookUrl", Value = "", Group = "social" },
            new SiteSetting { Key = "site.twitterUrl", Value = "", Group = "social" },
            new SiteSetting { Key = "site.instagramUrl", Value = "", Group = "social" }
        );
    }
}

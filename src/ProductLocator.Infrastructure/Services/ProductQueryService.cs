using Microsoft.EntityFrameworkCore;
using ProductLocator.Application.Common;
using ProductLocator.Application.Products.Dtos;
using ProductLocator.Application.Products.Queries;
using ProductLocator.Infrastructure.Persistence;

namespace ProductLocator.Infrastructure.Services;

public class ProductQueryService : IProductQueryService
{
    private readonly AppDbContext _db;
    public ProductQueryService(AppDbContext db) => _db = db;

    public async Task<PagedResult<ProductDto>> GetProductsAsync(GetProductsQuery query, CancellationToken ct)
    {
        var q = _db.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Images)
            .Include(p => p.ProductLocations).ThenInclude(pl => pl.Location)
            .Where(p => p.IsActive);

        if (!string.IsNullOrWhiteSpace(query.Search))
            q = q.Where(p => p.NameAr.Contains(query.Search) || p.NameEn.Contains(query.Search) || (p.Code != null && p.Code.Contains(query.Search)));

        if (query.CategoryId.HasValue)
            q = q.Where(p => p.CategoryId == query.CategoryId.Value);

        if (query.BrandId.HasValue)
            q = q.Where(p => p.BrandId == query.BrandId.Value);

        if (query.Status.HasValue)
            q = q.Where(p => p.Status == query.Status.Value);

        if (query.IsFeatured.HasValue)
            q = q.Where(p => p.IsFeatured == query.IsFeatured.Value);

        if (!string.IsNullOrWhiteSpace(query.City))
            q = q.Where(p => p.ProductLocations.Any(pl => pl.Location.City == query.City));

        var total = await q.CountAsync(ct);
        var items = await q
            .OrderByDescending(p => p.CreatedAt)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(ct);

        return new PagedResult<ProductDto>
        {
            Items = items.Select(MapToDto).ToList(),
            TotalCount = total,
            Page = query.Page,
            PageSize = query.PageSize
        };
    }

    public async Task<ProductDto?> GetProductByIdAsync(int id, CancellationToken ct)
    {
        var p = await _db.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Images)
            .Include(p => p.ProductLocations).ThenInclude(pl => pl.Location)
            .FirstOrDefaultAsync(p => p.Id == id && p.IsActive, ct);

        if (p is null) return null;
        p.ViewCount++;
        await _db.SaveChangesAsync(ct);
        return MapToDto(p);
    }

    public async Task<ProductDto?> GetProductBySlugAsync(string slug, CancellationToken ct)
    {
        var p = await _db.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Images)
            .Include(p => p.ProductLocations).ThenInclude(pl => pl.Location)
            .FirstOrDefaultAsync(p => p.Slug == slug && p.IsActive, ct);
        return p is null ? null : MapToDto(p);
    }

    public async Task<List<ProductDto>> GetFeaturedAsync(int count, CancellationToken ct)
    {
        var items = await _db.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Images)
            .Where(p => p.IsActive && p.IsFeatured)
            .OrderByDescending(p => p.CreatedAt)
            .Take(count)
            .ToListAsync(ct);
        return items.Select(MapToDto).ToList();
    }

    public async Task<List<ProductDto>> GetLatestAsync(int count, CancellationToken ct)
    {
        var items = await _db.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Images)
            .Where(p => p.IsActive)
            .OrderByDescending(p => p.CreatedAt)
            .Take(count)
            .ToListAsync(ct);
        return items.Select(MapToDto).ToList();
    }

    private static ProductDto MapToDto(Domain.Entities.Product p) => new()
    {
        Id = p.Id,
        NameAr = p.NameAr,
        NameEn = p.NameEn,
        DescriptionAr = p.DescriptionAr,
        DescriptionEn = p.DescriptionEn,
        Code = p.Code,
        MainImageUrl = p.MainImageUrl,
        Status = p.Status,
        IsFeatured = p.IsFeatured,
        Slug = p.Slug,
        CategoryId = p.CategoryId,
        CategoryNameAr = p.Category?.NameAr ?? "",
        CategoryNameEn = p.Category?.NameEn ?? "",
        BrandId = p.BrandId,
        BrandNameAr = p.Brand?.NameAr,
        BrandNameEn = p.Brand?.NameEn,
        ImageUrls = p.Images.OrderBy(i => i.SortOrder).Select(i => i.Url).ToList(),
        Locations = p.ProductLocations.Select(pl => new LocationDto
        {
            Id = pl.Location.Id,
            NameAr = pl.Location.NameAr,
            NameEn = pl.Location.NameEn,
            AddressAr = pl.Location.AddressAr,
            AddressEn = pl.Location.AddressEn,
            City = pl.Location.City,
            Latitude = pl.Location.Latitude,
            Longitude = pl.Location.Longitude,
            Phone = pl.Location.Phone,
            WorkingHours = pl.Location.WorkingHours,
            LocationType = pl.Location.LocationType,
            StockStatus = pl.StockStatus
        }).ToList(),
        CreatedAt = p.CreatedAt,
        UpdatedAt = p.UpdatedAt
    };
}

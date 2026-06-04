using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductLocator.Domain.Entities;
using ProductLocator.Domain.Enums;
using ProductLocator.Domain.Interfaces;
using ProductLocator.Infrastructure.Persistence;

namespace ProductLocator.Web.Controllers.Admin;

[Authorize]
[Route("admin/products/[action]")]
public class ProductsAdminController : Controller
{
    private readonly AppDbContext _db;
    private readonly IStorageService _storage;

    public ProductsAdminController(AppDbContext db, IStorageService storage)
    {
        _db = db;
        _storage = storage;
    }

    [Route("~/admin/products")]
    public async Task<IActionResult> Index(string? search, int? categoryId, int page = 1)
    {
        const int pageSize = 15;
        var q = _db.Products.Include(p => p.Category).Include(p => p.Brand).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(p => p.NameAr.Contains(search) || p.NameEn.Contains(search) || (p.Code != null && p.Code.Contains(search)));

        if (categoryId.HasValue)
            q = q.Where(p => p.CategoryId == categoryId.Value);

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        ViewBag.Search = search;
        ViewBag.CategoryId = categoryId;
        ViewBag.Page = page;
        ViewBag.TotalPages = (int)Math.Ceiling(total / (double)pageSize);
        ViewBag.Categories = await _db.Categories.ToListAsync();

        return View(items);
    }

    [HttpGet]
    [Authorize(Roles = "SuperAdmin,ContentManager")]
    [Route("~/admin/products/create")]
    public async Task<IActionResult> Create()
    {
        ViewBag.Categories = await _db.Categories.Where(c => c.IsActive).ToListAsync();
        ViewBag.Brands = await _db.Brands.Where(b => b.IsActive).ToListAsync();
        return View(new Product());
    }

    [HttpPost]
    [Authorize(Roles = "SuperAdmin,ContentManager")]
    [Route("~/admin/products/create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Product product, IFormFile? mainImage)
    {
        ModelState.Remove("Category");
        ModelState.Remove("Brand");
        ModelState.Remove("Images");
        ModelState.Remove("ProductLocations");

        if (!ModelState.IsValid)
        {
            ViewBag.Categories = await _db.Categories.Where(c => c.IsActive).ToListAsync();
            ViewBag.Brands = await _db.Brands.Where(b => b.IsActive).ToListAsync();
            return View(product);
        }

        if (mainImage is { Length: > 0 })
            product.MainImageUrl = await _storage.UploadAsync(mainImage.OpenReadStream(), mainImage.FileName, mainImage.ContentType);

        product.Slug = GenerateSlug(product.NameEn);
        product.CreatedAt = DateTime.UtcNow;
        product.UpdatedAt = DateTime.UtcNow;

        _db.Products.Add(product);
        await _db.SaveChangesAsync();

        await AddNotification("ProductAdded", $"تمت إضافة منتج جديد: {product.NameAr}", $"New product added: {product.NameEn}", $"/admin/products/edit/{product.Id}");

        TempData["Success"] = "تم إضافة المنتج بنجاح";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Roles = "SuperAdmin,ContentManager")]
    public async Task<IActionResult> Edit(int id)
    {
        var product = await _db.Products.Include(p => p.Images).Include(p => p.ProductLocations).ThenInclude(pl => pl.Location).FirstOrDefaultAsync(p => p.Id == id);
        if (product is null) return NotFound();

        ViewBag.Categories = await _db.Categories.Where(c => c.IsActive).ToListAsync();
        ViewBag.Brands = await _db.Brands.Where(b => b.IsActive).ToListAsync();
        ViewBag.Locations = await _db.Locations.Where(l => l.IsActive).ToListAsync();
        return View(product);
    }

    [HttpPost]
    [Authorize(Roles = "SuperAdmin,ContentManager")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Product product, IFormFile? mainImage)
    {
        var existing = await _db.Products.FindAsync(id);
        if (existing is null) return NotFound();

        ModelState.Remove("Category");
        ModelState.Remove("Brand");
        ModelState.Remove("Images");
        ModelState.Remove("ProductLocations");

        if (!ModelState.IsValid)
        {
            ViewBag.Categories = await _db.Categories.Where(c => c.IsActive).ToListAsync();
            ViewBag.Brands = await _db.Brands.Where(b => b.IsActive).ToListAsync();
            return View(product);
        }

        if (mainImage is { Length: > 0 })
            existing.MainImageUrl = await _storage.UploadAsync(mainImage.OpenReadStream(), mainImage.FileName, mainImage.ContentType);

        existing.NameAr = product.NameAr;
        existing.NameEn = product.NameEn;
        existing.DescriptionAr = product.DescriptionAr;
        existing.DescriptionEn = product.DescriptionEn;
        existing.Code = product.Code;
        existing.CategoryId = product.CategoryId;
        existing.BrandId = product.BrandId;
        existing.Status = product.Status;
        existing.IsFeatured = product.IsFeatured;
        existing.IsActive = product.IsActive;
        existing.MetaTitleAr = product.MetaTitleAr;
        existing.MetaTitleEn = product.MetaTitleEn;
        existing.MetaDescriptionAr = product.MetaDescriptionAr;
        existing.MetaDescriptionEn = product.MetaDescriptionEn;
        existing.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        await AddNotification("ProductUpdated", $"تم تحديث المنتج: {existing.NameAr}", $"Product updated: {existing.NameEn}", $"/admin/products/edit/{existing.Id}");

        TempData["Success"] = "تم تحديث المنتج بنجاح";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Roles = "SuperAdmin,ContentManager")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null) return NotFound();

        product.IsActive = false;
        product.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        TempData["Success"] = "تم حذف المنتج";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Roles = "SuperAdmin,ContentManager")]
    public async Task<IActionResult> UploadImage(int productId, IFormFile image)
    {
        if (image is null || image.Length == 0)
            return BadRequest();

        var url = await _storage.UploadAsync(image.OpenReadStream(), image.FileName, image.ContentType);

        var productImage = new ProductImage
        {
            ProductId = productId,
            Url = url,
            SortOrder = await _db.ProductImages.CountAsync(i => i.ProductId == productId)
        };
        _db.ProductImages.Add(productImage);
        await _db.SaveChangesAsync();

        return Json(new { url, id = productImage.Id });
    }

    [HttpPost]
    [Authorize(Roles = "SuperAdmin,ContentManager,SalesManager")]
    public async Task<IActionResult> AssignLocation(int productId, int locationId, AvailabilityStatus stockStatus)
    {
        var exists = await _db.ProductLocations.AnyAsync(pl => pl.ProductId == productId && pl.LocationId == locationId);
        if (!exists)
        {
            _db.ProductLocations.Add(new ProductLocation { ProductId = productId, LocationId = locationId, StockStatus = stockStatus });
            await _db.SaveChangesAsync();
        }
        return Ok();
    }

    [HttpPost]
    [Authorize(Roles = "SuperAdmin,ContentManager,SalesManager")]
    public async Task<IActionResult> RemoveLocation(int productId, int locationId)
    {
        var pl = await _db.ProductLocations.FindAsync(productId, locationId);
        if (pl is not null)
        {
            _db.ProductLocations.Remove(pl);
            await _db.SaveChangesAsync();
        }
        return Ok();
    }

    private static string GenerateSlug(string name)
    {
        var slug = name.ToLowerInvariant()
            .Replace(" ", "-")
            .Replace("'", "")
            .Replace("\"", "");
        return $"{slug}-{Guid.NewGuid().ToString()[..8]}";
    }

    private async Task AddNotification(string type, string messageAr, string messageEn, string? link = null)
    {
        _db.Notifications.Add(new Notification
        {
            Type = type,
            MessageAr = messageAr,
            MessageEn = messageEn,
            Link = link
        });
        await _db.SaveChangesAsync();
    }
}

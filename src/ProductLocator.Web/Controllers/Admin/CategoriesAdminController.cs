using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductLocator.Domain.Entities;
using ProductLocator.Domain.Interfaces;
using ProductLocator.Infrastructure.Persistence;

namespace ProductLocator.Web.Controllers.Admin;

[Authorize]
[Route("admin/categories/[action]")]
public class CategoriesAdminController : Controller
{
    private readonly AppDbContext _db;
    private readonly IStorageService _storage;
    public CategoriesAdminController(AppDbContext db, IStorageService storage) { _db = db; _storage = storage; }

    [Route("~/admin/categories")]
    public async Task<IActionResult> Index() => View(await _db.Categories.OrderBy(c => c.SortOrder).ToListAsync());

    [HttpGet]
    [Authorize(Roles = "SuperAdmin,ContentManager")]
    [Route("~/admin/categories/create")]
    public IActionResult Create() => View(new Category());

    [HttpPost]
    [Authorize(Roles = "SuperAdmin,ContentManager")]
    [Route("~/admin/categories/create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Category cat, IFormFile? icon)
    {
        ModelState.Remove("Products");
        if (!ModelState.IsValid) return View(cat);
        if (icon is { Length: > 0 })
            cat.IconUrl = await _storage.UploadAsync(icon.OpenReadStream(), icon.FileName, icon.ContentType);
        _db.Categories.Add(cat);
        await _db.SaveChangesAsync();
        TempData["Success"] = "تمت إضافة الفئة";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Roles = "SuperAdmin,ContentManager")]
    public async Task<IActionResult> Edit(int id)
    {
        var cat = await _db.Categories.FindAsync(id);
        if (cat is null) return NotFound();
        return View(cat);
    }

    [HttpPost]
    [Authorize(Roles = "SuperAdmin,ContentManager")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Category cat, IFormFile? icon)
    {
        var existing = await _db.Categories.FindAsync(id);
        if (existing is null) return NotFound();
        ModelState.Remove("Products");
        if (!ModelState.IsValid) return View(cat);

        if (icon is { Length: > 0 })
            existing.IconUrl = await _storage.UploadAsync(icon.OpenReadStream(), icon.FileName, icon.ContentType);

        existing.NameAr = cat.NameAr;
        existing.NameEn = cat.NameEn;
        existing.DescriptionAr = cat.DescriptionAr;
        existing.DescriptionEn = cat.DescriptionEn;
        existing.IsActive = cat.IsActive;
        existing.SortOrder = cat.SortOrder;
        existing.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        TempData["Success"] = "تم تحديث الفئة";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Roles = "SuperAdmin,ContentManager")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var cat = await _db.Categories.FindAsync(id);
        if (cat is not null) { _db.Categories.Remove(cat); await _db.SaveChangesAsync(); }
        TempData["Success"] = "تم حذف الفئة";
        return RedirectToAction(nameof(Index));
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductLocator.Domain.Entities;
using ProductLocator.Infrastructure.Persistence;

namespace ProductLocator.Web.Controllers.Admin;

[Authorize(Roles = "SuperAdmin,SalesManager")]
[Route("admin/locations/[action]")]
public class LocationsAdminController : Controller
{
    private readonly AppDbContext _db;
    public LocationsAdminController(AppDbContext db) => _db = db;

    [Route("~/admin/locations")]
    public async Task<IActionResult> Index(string? search, string? city, int page = 1)
    {
        const int pageSize = 15;
        var q = _db.Locations.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(l => l.NameAr.Contains(search) || l.NameEn.Contains(search));
        if (!string.IsNullOrWhiteSpace(city))
            q = q.Where(l => l.City == city);

        var total = await q.CountAsync();
        var items = await q.OrderBy(l => l.NameEn).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        ViewBag.Page = page;
        ViewBag.TotalPages = (int)Math.Ceiling(total / (double)pageSize);
        ViewBag.Cities = await _db.Locations.Where(l => l.City != null).Select(l => l.City).Distinct().ToListAsync();
        return View(items);
    }

    [HttpGet, Route("~/admin/locations/create")]
    public IActionResult Create() => View(new Location());

    [HttpPost, Route("~/admin/locations/create"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Location location)
    {
        ModelState.Remove("ProductLocations");
        if (!ModelState.IsValid) return View(location);

        location.CreatedAt = DateTime.UtcNow;
        location.UpdatedAt = DateTime.UtcNow;
        _db.Locations.Add(location);
        await _db.SaveChangesAsync();

        TempData["Success"] = "تمت إضافة الموقع بنجاح";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var loc = await _db.Locations.FindAsync(id);
        if (loc is null) return NotFound();
        return View(loc);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Location location)
    {
        var existing = await _db.Locations.FindAsync(id);
        if (existing is null) return NotFound();
        ModelState.Remove("ProductLocations");
        if (!ModelState.IsValid) return View(location);

        existing.NameAr = location.NameAr;
        existing.NameEn = location.NameEn;
        existing.AddressAr = location.AddressAr;
        existing.AddressEn = location.AddressEn;
        existing.City = location.City;
        existing.Region = location.Region;
        existing.Latitude = location.Latitude;
        existing.Longitude = location.Longitude;
        existing.Phone = location.Phone;
        existing.WorkingHours = location.WorkingHours;
        existing.LocationType = location.LocationType;
        existing.IsActive = location.IsActive;
        existing.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        TempData["Success"] = "تم تحديث الموقع";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var loc = await _db.Locations.FindAsync(id);
        if (loc is not null) { _db.Locations.Remove(loc); await _db.SaveChangesAsync(); }
        TempData["Success"] = "تم حذف الموقع";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> GetLocationsJson()
    {
        var locations = await _db.Locations.Where(l => l.IsActive && l.Latitude.HasValue && l.Longitude.HasValue)
            .Select(l => new { l.Id, l.NameAr, l.NameEn, l.Latitude, l.Longitude, l.City, l.Phone, l.LocationType })
            .ToListAsync();
        return Json(locations);
    }
}

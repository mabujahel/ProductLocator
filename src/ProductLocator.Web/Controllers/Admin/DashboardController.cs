using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductLocator.Infrastructure.Persistence;

namespace ProductLocator.Web.Controllers.Admin;

[Authorize]
[Route("admin/[controller]/[action]")]
public class DashboardController : Controller
{
    private readonly AppDbContext _db;
    public DashboardController(AppDbContext db) => _db = db;

    [Route("~/admin")]
    [Route("~/admin/dashboard")]
    public async Task<IActionResult> Index()
    {
        ViewBag.TotalProducts = await _db.Products.CountAsync(p => p.IsActive);
        ViewBag.TotalLocations = await _db.Locations.CountAsync(l => l.IsActive);
        ViewBag.TotalUsers = await _db.Users.CountAsync();
        ViewBag.TotalCategories = await _db.Categories.CountAsync(c => c.IsActive);

        ViewBag.TopProducts = await _db.Products
            .Where(p => p.IsActive)
            .OrderByDescending(p => p.ViewCount)
            .Take(5)
            .Select(p => new { p.Id, p.NameAr, p.NameEn, p.ViewCount, p.MainImageUrl })
            .ToListAsync();

        ViewBag.RecentAuditLogs = await _db.AuditLogs
            .OrderByDescending(a => a.Timestamp)
            .Take(10)
            .ToListAsync();

        ViewBag.Notifications = await _db.Notifications
            .Where(n => n.UserId == null || n.UserId == User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value)
            .Where(n => !n.IsRead)
            .OrderByDescending(n => n.CreatedAt)
            .Take(5)
            .ToListAsync();

        return View();
    }
}

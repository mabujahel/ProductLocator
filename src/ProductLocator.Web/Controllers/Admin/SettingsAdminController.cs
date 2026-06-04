using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductLocator.Infrastructure.Persistence;

namespace ProductLocator.Web.Controllers.Admin;

[Authorize(Roles = "SuperAdmin")]
[Route("admin/settings/[action]")]
public class SettingsAdminController : Controller
{
    private readonly AppDbContext _db;
    public SettingsAdminController(AppDbContext db) => _db = db;

    [Route("~/admin/settings")]
    public async Task<IActionResult> Index()
    {
        var settings = await _db.SiteSettings.ToDictionaryAsync(s => s.Key, s => s.Value ?? "");
        return View(settings);
    }

    [HttpPost, Route("~/admin/settings"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(Dictionary<string, string> settings)
    {
        foreach (var (key, value) in settings)
        {
            var setting = await _db.SiteSettings.FindAsync(key);
            if (setting is not null) setting.Value = value;
        }
        await _db.SaveChangesAsync();
        TempData["Success"] = "تم حفظ الإعدادات";
        return RedirectToAction(nameof(Index));
    }

    [Route("~/admin/settings/homepage")]
    public async Task<IActionResult> Homepage()
    {
        var sections = await _db.HomepageSections.OrderBy(s => s.SortOrder).ToListAsync();
        return View(sections);
    }

    [HttpPost, Route("~/admin/settings/homepage/reorder"), ValidateAntiForgeryToken]
    public async Task<IActionResult> ReorderSections([FromBody] List<int> sectionIds)
    {
        for (int i = 0; i < sectionIds.Count; i++)
        {
            var section = await _db.HomepageSections.FindAsync(sectionIds[i]);
            if (section is not null) section.SortOrder = i + 1;
        }
        await _db.SaveChangesAsync();
        return Ok();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleSection(int id)
    {
        var section = await _db.HomepageSections.FindAsync(id);
        if (section is not null)
        {
            section.IsVisible = !section.IsVisible;
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Homepage));
    }
}

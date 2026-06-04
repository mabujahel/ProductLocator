using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductLocator.Domain.Entities;
using ProductLocator.Domain.Interfaces;
using ProductLocator.Infrastructure.Persistence;

namespace ProductLocator.Web.Controllers.Admin;

[Authorize(Roles = "SuperAdmin,ContentManager")]
[Route("admin/media/[action]")]
public class MediaAdminController : Controller
{
    private readonly AppDbContext _db;
    private readonly IStorageService _storage;
    public MediaAdminController(AppDbContext db, IStorageService storage) { _db = db; _storage = storage; }

    [Route("~/admin/media")]
    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        const int pageSize = 24;
        var q = _db.MediaFiles.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(m => m.FileName.Contains(search));

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(m => m.CreatedAt).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        ViewBag.Page = page;
        ViewBag.TotalPages = (int)Math.Ceiling(total / (double)pageSize);
        return View(items);
    }

    [HttpPost, Route("~/admin/media/upload"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file is null || file.Length == 0) return BadRequest();

        var url = await _storage.UploadAsync(file.OpenReadStream(), file.FileName, file.ContentType);
        var media = new MediaFile
        {
            FileName = file.FileName,
            Url = url,
            MimeType = file.ContentType,
            Size = file.Length,
            UploadedBy = User.Identity?.Name
        };
        _db.MediaFiles.Add(media);
        await _db.SaveChangesAsync();

        return Request.Headers["X-Requested-With"] == "XMLHttpRequest"
            ? Json(new { url, id = media.Id, fileName = media.FileName })
            : RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var media = await _db.MediaFiles.FindAsync(id);
        if (media is not null)
        {
            await _storage.DeleteAsync(media.Url);
            _db.MediaFiles.Remove(media);
            await _db.SaveChangesAsync();
        }
        TempData["Success"] = "تم الحذف";
        return RedirectToAction(nameof(Index));
    }
}

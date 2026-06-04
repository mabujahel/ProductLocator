using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductLocator.Domain.Entities;
using ProductLocator.Domain.Enums;

namespace ProductLocator.Web.Controllers.Admin;

[Authorize(Roles = "SuperAdmin")]
[Route("admin/users/[action]")]
public class UsersAdminController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    public UsersAdminController(UserManager<ApplicationUser> userManager) => _userManager = userManager;

    [Route("~/admin/users")]
    public async Task<IActionResult> Index()
    {
        var users = await _userManager.Users.OrderBy(u => u.FullNameEn).ToListAsync();
        return View(users);
    }

    [HttpGet, Route("~/admin/users/create")]
    public IActionResult Create() => View();

    [HttpPost, Route("~/admin/users/create"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string fullNameAr, string fullNameEn, string email, string password, UserRole role)
    {
        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FullNameAr = fullNameAr,
            FullNameEn = fullNameEn,
            Role = role,
            EmailConfirmed = true
        };
        var result = await _userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            foreach (var e in result.Errors) ModelState.AddModelError("", e.Description);
            return View();
        }
        await _userManager.AddToRoleAsync(user, role.ToString());
        TempData["Success"] = "تم إنشاء المستخدم بنجاح";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is not null)
        {
            user.IsActive = !user.IsActive;
            await _userManager.UpdateAsync(user);
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is not null) await _userManager.DeleteAsync(user);
        TempData["Success"] = "تم حذف المستخدم";
        return RedirectToAction(nameof(Index));
    }
}

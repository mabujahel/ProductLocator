using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductLocator.Application.Products.Queries;
using ProductLocator.Infrastructure.Persistence;
using ProductLocator.Web.Models;

namespace ProductLocator.Web.Controllers;

public class HomeController : Controller
{
    private readonly IProductQueryService _products;
    private readonly AppDbContext _db;

    public HomeController(IProductQueryService products, AppDbContext db)
    {
        _products = products;
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var model = new HomeViewModel
        {
            FeaturedProducts = await _products.GetFeaturedAsync(8, CancellationToken.None),
            LatestProducts = await _products.GetLatestAsync(8, CancellationToken.None),
            Categories = await _db.Categories.Where(c => c.IsActive).OrderBy(c => c.SortOrder).ToListAsync(),
            Partners = await _db.Partners.Where(p => p.IsActive).OrderBy(p => p.SortOrder).ToListAsync(),
            HomepageSections = await _db.HomepageSections.OrderBy(s => s.SortOrder).ToListAsync(),
            TotalProducts = await _db.Products.CountAsync(p => p.IsActive),
            TotalLocations = await _db.Locations.CountAsync(l => l.IsActive),
            TotalCities = await _db.Locations.Where(l => l.IsActive && l.City != null).Select(l => l.City).Distinct().CountAsync(),
            Settings = await _db.SiteSettings.ToDictionaryAsync(s => s.Key, s => s.Value ?? "")
        };
        return View(model);
    }

    public async Task<IActionResult> Products(string? search, int? categoryId, int? brandId, string? city, int page = 1)
    {
        var result = await _products.GetProductsAsync(
            new GetProductsQuery(search, categoryId, brandId, city, null, null, page, 12),
            CancellationToken.None);

        ViewBag.Search = search;
        ViewBag.CategoryId = categoryId;
        ViewBag.BrandId = brandId;
        ViewBag.City = city;
        ViewBag.Categories = await _db.Categories.Where(c => c.IsActive).ToListAsync();
        ViewBag.Brands = await _db.Brands.Where(b => b.IsActive).ToListAsync();
        ViewBag.Cities = await _db.Locations.Where(l => l.IsActive && l.City != null)
            .Select(l => l.City!).Distinct().OrderBy(c => c).ToListAsync();

        return View(result);
    }

    public async Task<IActionResult> ProductDetail(int id)
    {
        var product = await _products.GetProductByIdAsync(id, CancellationToken.None);
        if (product is null) return NotFound();

        ViewBag.Similar = await _products.GetProductsAsync(
            new GetProductsQuery(null, product.CategoryId, null, null, null, null, 1, 4),
            CancellationToken.None);

        return View(product);
    }

    public IActionResult SetLanguage(string lang, string returnUrl = "/")
    {
        Response.Cookies.Append(
            Microsoft.AspNetCore.Localization.CookieRequestCultureProvider.DefaultCookieName,
            Microsoft.AspNetCore.Localization.CookieRequestCultureProvider.MakeCookieValue(
                new Microsoft.AspNetCore.Localization.RequestCulture(lang)),
            new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1) });

        return LocalRedirect(returnUrl);
    }

    public IActionResult Privacy() => View();
    public IActionResult Terms() => View();
    public IActionResult About() => View();
    public IActionResult Contact() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}

using ProductLocator.Application.Products.Dtos;
using ProductLocator.Domain.Entities;

namespace ProductLocator.Web.Models;

public class HomeViewModel
{
    public List<ProductDto> FeaturedProducts { get; set; } = [];
    public List<ProductDto> LatestProducts { get; set; } = [];
    public List<Category> Categories { get; set; } = [];
    public List<Partner> Partners { get; set; } = [];
    public List<HomepageSection> HomepageSections { get; set; } = [];
    public int TotalProducts { get; set; }
    public int TotalLocations { get; set; }
    public int TotalCities { get; set; }
    public Dictionary<string, string> Settings { get; set; } = [];
}

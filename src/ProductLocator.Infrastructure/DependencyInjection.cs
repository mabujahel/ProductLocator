using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using ProductLocator.Application.Products.Queries;
using ProductLocator.Domain.Entities;
using ProductLocator.Domain.Interfaces;
using ProductLocator.Infrastructure.Identity;
using ProductLocator.Infrastructure.Persistence;
using ProductLocator.Infrastructure.Persistence.Repositories;
using ProductLocator.Infrastructure.Services;
using ProductLocator.Infrastructure.Storage;
using System.Text;

namespace ProductLocator.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config, string webRootPath)
    {
        // EF Core + SQLite
        services.AddDbContext<AppDbContext>(opt =>
            opt.UseSqlite(config.GetConnectionString("DefaultConnection")));

        // Identity — registers Cookie as the DEFAULT scheme automatically
        services.AddIdentity<ApplicationUser, IdentityRole>(opt =>
        {
            opt.Password.RequireDigit = true;
            opt.Password.RequiredLength = 8;
            opt.Password.RequireUppercase = true;
            opt.User.RequireUniqueEmail = true;
            opt.SignIn.RequireConfirmedAccount = false;
        })
        .AddEntityFrameworkStores<AppDbContext>()
        .AddDefaultTokenProviders();

        // Override the login/access-denied paths set by Identity
        services.ConfigureApplicationCookie(opt =>
        {
            opt.LoginPath = "/auth/login";
            opt.LogoutPath = "/auth/logout";
            opt.AccessDeniedPath = "/auth/login";
            opt.ExpireTimeSpan = TimeSpan.FromHours(8);
            opt.SlidingExpiration = true;
        });

        // Add JWT as an ADDITIONAL scheme (for API clients only)
        var jwtKey = config["Jwt:Key"] ?? throw new InvalidOperationException("JWT key not configured.");
        services.AddAuthentication()
            .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, opt =>
            {
                opt.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
                    ValidateIssuer = true,
                    ValidIssuer = config["Jwt:Issuer"],
                    ValidateAudience = true,
                    ValidAudience = config["Jwt:Audience"],
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };
            });

        // Services
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<JwtService>();
        services.AddScoped<IProductQueryService, ProductQueryService>();

        var uploadsPath = Path.Combine(webRootPath, "uploads");
        var baseUrl = config["App:BaseUrl"] ?? "http://localhost:5090";
        services.AddSingleton<IStorageService>(new LocalStorageService(uploadsPath, baseUrl));

        return services;
    }

    public static async Task MigrateAndSeedAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var ctx     = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var userMgr = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleMgr = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        await DbSeeder.SeedAsync(ctx, userMgr, roleMgr);
    }
}

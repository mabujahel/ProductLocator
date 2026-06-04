using ProductLocator.Domain.Entities;
using ProductLocator.Infrastructure.Persistence;

namespace ProductLocator.Web.Middleware;

public class AuditMiddleware
{
    private readonly RequestDelegate _next;

    public AuditMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext ctx)
    {
        await _next(ctx);

        // Log write operations only
        if (ctx.Request.Method is "POST" or "PUT" or "DELETE" && ctx.User.Identity?.IsAuthenticated == true)
        {
            try
            {
                var db = ctx.RequestServices.GetRequiredService<AppDbContext>();
                db.AuditLogs.Add(new AuditLog
                {
                    UserId = ctx.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value,
                    UserName = ctx.User.Identity.Name,
                    Action = ctx.Request.Method,
                    EntityName = ctx.Request.Path,
                    IpAddress = ctx.Connection.RemoteIpAddress?.ToString(),
                    Timestamp = DateTime.UtcNow
                });
                await db.SaveChangesAsync();
            }
            catch { /* non-critical */ }
        }
    }
}

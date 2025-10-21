using Microsoft.EntityFrameworkCore;
using RoomPilot.Infrastructure.Data;

namespace RoomPilot.Api.Middleware;

public class AuthMiddleware
{
    private readonly RequestDelegate _next;

    public AuthMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext ctx, AppDbContext db)
    {
        if (IsPublicPath(ctx.Request.Path))
        {
            await _next(ctx);
            return;
        }

        if (!IsUserLoggedIn(ctx))
            await TryRestoreSessionFromCookie(ctx, db);

        if (!IsUserLoggedIn(ctx))
        {
            ctx.Response.Redirect("/signin");
            return;
        }

        await _next(ctx);
    }


    private static bool IsPublicPath(PathString path)
    {
        var p = path.Value?.ToLower() ?? string.Empty;
        return p.StartsWith("/api/") ||
               p.StartsWith("/signin") ||
               p.StartsWith("/signup") ||
               p.StartsWith("/lib/") ||
               p.StartsWith("/css/") ||
               p.StartsWith("/js/") ||
               p.StartsWith("/images/");
    }

    private static bool IsUserLoggedIn(HttpContext ctx)
        => ctx.Session.GetInt32("UserId") is not null;

    private static async Task TryRestoreSessionFromCookie(HttpContext ctx, AppDbContext db)
    {
        if (!ctx.Request.Cookies.TryGetValue(".RoomPilot.Remember", out var cookie))
            return;

        var (id, tokenPrefix) = ParseCookie(cookie);
        if (id is null || tokenPrefix is null) return;

        var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
        if (user is null || !user.PasswordHash.StartsWith(tokenPrefix)) return;

        ctx.Session.SetInt32("UserId", user.Id);
        ctx.Session.SetString("UserName", user.Name);
        ctx.Session.SetString("UserRole", user.Role);
    }

    private static (int?, string?) ParseCookie(string cookie)
    {
        var parts = cookie.Split(':');
        return parts.Length == 2 && int.TryParse(parts[0], out var id)
            ? (id, parts[1])
            : (null, null);
    }
}

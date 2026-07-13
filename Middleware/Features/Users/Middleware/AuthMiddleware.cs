using Middleware.Features.Users.Models;
using Middleware.Features.Users.Services;

namespace Middleware.Features.Users.Middleware;

public class AuthMiddleware
{
    private readonly RequestDelegate _next;

    public AuthMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, UserService userService)
    {
        if (context.Session.TryGetValue("UserId", out var bytes))
        {
            var userId = BitConverter.ToInt32(bytes);
            var user = await userService.GetUserByIdAsync(userId);
            if (user != null)
            {
                context.Items["User"] = user;
            }
        }

        // Якщо сторінка вимагає авторизації
        var path = context.Request.Path.Value ?? "";
        var currentUser = context.Items["User"] as User;

        var protectedPaths = new List<string>
        {
            // URL на які потрібно заборонити вхід без авторизації (не розміщення сторінок в проєкті)
            "/Clients",
            "/Features/Users/Pages/List",
        };

        // Перевірка того, що адреса URL починається на один із protectedPaths
        if (protectedPaths.Any(p => path.StartsWith(p)))
        {
            if (currentUser == null)
            {
                // URL на які потрібно перенаправити (не розміщення сторінок в проєкті)
                context.Response.Redirect("/Features/Users/Pages/Login");
                // зупиняємо виконання для неавторизованого користувача
                return;
            }
        }

        // Правила доступу за ролями
        var protectedPathsRoles = new Dictionary<string, string[]>
        {
            // URL сторінки -> Ролі, які мають доступ
            { "/Features/Users/Pages/List", ["Admin"] },
        };

        // Перевірка ролей
        foreach (var entry in protectedPathsRoles)
        {
            if (path.StartsWith(entry.Key, StringComparison.OrdinalIgnoreCase))
            {
                var role = currentUser?.Role;

                if (role is null)
                {
                    context.Response.Redirect("/Features/Users/Pages/Login");
                    return;
                }

                // Перевіряємо чи роль дозволена
                if (!entry.Value.Contains(role.Name))
                {
                    context.Response.Redirect("/Features/Users/Pages/AccessDenied");
                    return;
                }
            }
        }

        await _next(context);
    }
}

public static class AuthMiddlewareExtensions
{
    public static IApplicationBuilder UseAuth(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<AuthMiddleware>();
    }
}

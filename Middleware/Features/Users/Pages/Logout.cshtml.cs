using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Middleware.Features.Users.Pages;

public class Logout : PageModel
{
    public IActionResult OnGet()
    {
        // очищаємо всю сесію
        HttpContext.Session.Clear();

        // Якщо є кастомна кука авторизації
        if (Request.Cookies.ContainsKey("auth"))
        {
            Response.Cookies.Delete("auth");
        }

        return Page();
    }
}

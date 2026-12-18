using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace StudentRecords.Pages.Account;

public class LoginModel : PageModel
{
    [BindProperty] public string Username { get; set; } = "admin";
    [BindProperty] public string Role { get; set; } = "Admin";

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, Username),
            new(ClaimTypes.Role, Role)
        };
        var identity = new ClaimsIdentity(claims, "Cookies");
        await HttpContext.SignInAsync("Cookies", new ClaimsPrincipal(identity));

        return LocalRedirect(returnUrl ?? "/Repairs");
    }
}
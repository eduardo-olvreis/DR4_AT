using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages;

public class LoginModel : PageModel
{
    [BindProperty]
    [Required(ErrorMessage = "Informe o usuário.")]
    public string Usuario { get; set; }

    [BindProperty]
    [Required(ErrorMessage = "Informe a senha.")]
    public string Senha { get; set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        if (Usuario != "admin" || Senha != "123456")
        {
            ModelState.AddModelError("", "Usuário ou senha inválidos.");
            return Page();
        }

        var claims = new List<Claim> { new Claim(ClaimTypes.Name, Usuario) };
        var identidade = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identidade));

        return LocalRedirect(returnUrl ?? "/");
    }
}

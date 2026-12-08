using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages;

public class CreateClienteModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public CreateClienteModel(AgenciaTurismoContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Cliente Cliente { get; set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        await _context.Clientes.AddAsync(Cliente);
        await _context.SaveChangesAsync();

        TempData["Mensagem"] = $"Cliente {Cliente.Nome} cadastrado com sucesso.";
        return RedirectToPage();
    }
}

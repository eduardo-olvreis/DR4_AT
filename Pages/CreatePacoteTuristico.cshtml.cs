using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages;

public class CreatePacoteTuristicoModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public CreatePacoteTuristicoModel(AgenciaTurismoContext context)
    {
        _context = context;
    }

    [BindProperty]
    public PacoteTuristico Pacote { get; set; }

    [BindProperty]
    public List<int> DestinosSelecionados { get; set; } = new List<int>();

    public SelectList Destinos { get; set; }

    public async Task OnGetAsync()
    {
        Destinos = new SelectList(await _context.CidadesDestino.ToListAsync(), "Id", "Nome");
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            Destinos = new SelectList(await _context.CidadesDestino.ToListAsync(), "Id", "Nome");
            return Page();
        }

        Pacote.Destinos = await _context.CidadesDestino.Where(c => DestinosSelecionados.Contains(c.Id)).ToListAsync();
        await _context.PacotesTuristicos.AddAsync(Pacote);
        await _context.SaveChangesAsync();

        return RedirectToPage("/PacoteTuristicoDetails", new { id = Pacote.Id });
    }
}

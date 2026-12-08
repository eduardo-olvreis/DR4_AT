using AgenciaTurismo.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages;

public class CalcularTotalModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public CalcularTotalModel(AgenciaTurismoContext context)
    {
        _context = context;
    }

    [BindProperty]
    public int PacoteTuristicoId { get; set; }

    [BindProperty]
    public int Dias { get; set; }

    [BindProperty]
    public int Pessoas { get; set; }

    public SelectList Pacotes { get; set; }

    public decimal? Total { get; set; }

    public async Task OnGetAsync()
    {
        Pacotes = new SelectList(await _context.PacotesTuristicos.Where(p => p.DeletedAt == null).ToListAsync(), "Id", "Titulo");
    }

    public async Task OnPostAsync()
    {
        Pacotes = new SelectList(await _context.PacotesTuristicos.Where(p => p.DeletedAt == null).ToListAsync(), "Id", "Titulo");

        var pacote = await _context.PacotesTuristicos.FirstAsync(p => p.Id == PacoteTuristicoId);

        Func<int, int, decimal> calcularTotal = (dias, pessoas) => dias * pessoas * pacote.Preco;

        Total = calcularTotal(Dias, Pessoas);
    }
}

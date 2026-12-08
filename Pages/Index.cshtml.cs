using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages;

public class IndexModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public IndexModel(AgenciaTurismoContext context)
    {
        _context = context;
    }

    public List<PacoteTuristico> Pacotes { get; set; }

    public async Task OnGetAsync()
    {
        Pacotes = await _context.PacotesTuristicos.Where(p => p.DeletedAt == null).ToListAsync();
    }
}

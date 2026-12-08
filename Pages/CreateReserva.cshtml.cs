using AgenciaTurismo.Data;
using AgenciaTurismo.Delegates;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages;

public class CreateReservaModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public CreateReservaModel(AgenciaTurismoContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Reserva Reserva { get; set; }

    public SelectList Clientes { get; set; }
    public SelectList Pacotes { get; set; }

    public async Task OnGetAsync()
    {
        await CarregarListas();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await CarregarListas();
            return Page();
        }

        var pacote = await _context.PacotesTuristicos.FirstAsync(p => p.Id == Reserva.PacoteTuristicoId);
        var totalReservas = await _context.Reservas.CountAsync(r => r.PacoteTuristicoId == pacote.Id);
        var jaReservou = await _context.Reservas.AnyAsync(r => r.ClienteId == Reserva.ClienteId && r.PacoteTuristicoId == pacote.Id && r.DataReserva == DateTime.Today);

        if (pacote.DataInicio <= DateTime.Today)
        {
            ModelState.AddModelError("", "Só é possível reservar pacotes com data futura.");
        }
        else if (totalReservas >= pacote.CapacidadeMaxima)
        {
            ModelState.AddModelError("", "Este pacote não tem mais vagas.");
        }
        else if (jaReservou)
        {
            ModelState.AddModelError("", "Este cliente já reservou este pacote nesta data.");
        }

        if (!ModelState.IsValid)
        {
            await CarregarListas();
            return Page();
        }

        Reserva.DataReserva = DateTime.Today;
        await _context.Reservas.AddAsync(Reserva);
        await _context.SaveChangesAsync();

        var cliente = await _context.Clientes.FirstAsync(c => c.Id == Reserva.ClienteId);

        Action<string> log = Logs.LogToConsole;
        log += Logs.LogToFile;
        log += Logs.LogToMemory;
        log($"{DateTime.Now:dd/MM/yyyy HH:mm:ss} - Reserva criada: {cliente.Nome} no pacote {pacote.Titulo}");

        Reserva.CapacityReached += mensagem => Console.WriteLine(mensagem);
        Reserva.VerificarCapacidade(totalReservas + 1, pacote.CapacidadeMaxima);

        TempData["Mensagem"] = "Reserva criada com sucesso.";
        return RedirectToPage();
    }

    private async Task CarregarListas()
    {
        Clientes = new SelectList(await _context.Clientes.ToListAsync(), "Id", "Nome");
        Pacotes = new SelectList(await _context.PacotesTuristicos.Where(p => p.DeletedAt == null).ToListAsync(), "Id", "Titulo");
    }
}

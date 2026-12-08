using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages;

public class ViewNotesModel : PageModel
{
    private readonly string _pasta;

    public ViewNotesModel(IWebHostEnvironment ambiente)
    {
        _pasta = Path.Combine(ambiente.WebRootPath, "files");
    }

    [BindProperty]
    [Required(ErrorMessage = "Escreva a anotação.")]
    public string Texto { get; set; }

    public List<string> Arquivos { get; set; } = new List<string>();
    public string? ArquivoSelecionado { get; set; }
    public string? Conteudo { get; set; }

    public void OnGet(string? arquivo)
    {
        CarregarArquivos();

        if (arquivo != null)
        {
            var nome = Path.GetFileName(arquivo);
            var caminho = Path.Combine(_pasta, nome);

            if (System.IO.File.Exists(caminho))
            {
                ArquivoSelecionado = nome;
                Conteudo = System.IO.File.ReadAllText(caminho);
            }
        }
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            CarregarArquivos();
            return Page();
        }

        Directory.CreateDirectory(_pasta);
        var nome = $"nota_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
        System.IO.File.WriteAllText(Path.Combine(_pasta, nome), Texto);

        return RedirectToPage(new { arquivo = nome });
    }

    private void CarregarArquivos()
    {
        Directory.CreateDirectory(_pasta);
        Arquivos = Directory.GetFiles(_pasta, "*.txt").Select(a => Path.GetFileName(a)).ToList();
    }
}

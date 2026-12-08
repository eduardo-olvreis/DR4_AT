using AgenciaTurismo.Delegates;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages;

public class CalcularDescontoModel : PageModel
{
    [BindProperty]
    public decimal Preco { get; set; }

    public decimal? Resultado { get; set; }

    public void OnPost()
    {
        CalculateDelegate calcular = AplicarDesconto;
        Resultado = calcular(Preco);
    }

    private decimal AplicarDesconto(decimal preco)
    {
        return preco * 0.9m;
    }
}

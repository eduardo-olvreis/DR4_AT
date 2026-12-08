using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Models;

public class PacoteTuristico
{
    public int Id { get; set; }

    [Display(Name = "Título")]
    [Required(ErrorMessage = "Informe o título.")]
    [MinLength(3, ErrorMessage = "O título deve ter pelo menos 3 caracteres.")]
    public string Titulo { get; set; }

    [Display(Name = "Data de início")]
    [DataType(DataType.Date)]
    [Required(ErrorMessage = "Informe a data de início.")]
    public DateTime DataInicio { get; set; }

    [Display(Name = "Capacidade máxima")]
    [Required(ErrorMessage = "Informe a capacidade máxima.")]
    public int CapacidadeMaxima { get; set; }

    [Display(Name = "Preço (diária)")]
    [Required(ErrorMessage = "Informe o preço.")]
    public decimal Preco { get; set; }

    public DateTime? DeletedAt { get; set; }

    public List<CidadeDestino>? Destinos { get; set; }
    public List<Reserva>? Reservas { get; set; }
}

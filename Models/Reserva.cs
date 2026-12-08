using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Models;

public class Reserva
{
    public int Id { get; set; }

    [Display(Name = "Cliente")]
    public int ClienteId { get; set; }
    public Cliente? Cliente { get; set; }

    [Display(Name = "Pacote turístico")]
    public int PacoteTuristicoId { get; set; }
    public PacoteTuristico? PacoteTuristico { get; set; }

    public DateTime DataReserva { get; set; }

    [Display(Name = "Observação")]
    [Required(ErrorMessage = "Informe uma observação.")]
    [MinLength(5, ErrorMessage = "A observação deve ter pelo menos 5 caracteres.")]
    public string Observacao { get; set; }

    public event Action<string>? CapacityReached;

    public void VerificarCapacidade(int totalReservas, int capacidadeMaxima)
    {
        if (totalReservas >= capacidadeMaxima)
        {
            CapacityReached?.Invoke($"Alerta: o pacote {PacoteTuristicoId} atingiu a capacidade máxima de {capacidadeMaxima} participantes.");
        }
    }
}

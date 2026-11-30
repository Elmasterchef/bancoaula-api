using System.ComponentModel.DataAnnotations;

namespace BancoAula.Api.Dtos;

public class TransferenciaRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Informe a conta de origem.")]
    public int ContaOrigemId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Informe a conta de destino.")]
    public int ContaDestinoId { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "O valor deve ser maior que zero.")]
    public decimal Valor { get; set; }
}

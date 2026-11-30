using System.ComponentModel.DataAnnotations;

namespace BancoAula.Api.Dtos;

// corpo usado no depósito e no saque
public class ValorRequest
{
    [Range(0.01, double.MaxValue, ErrorMessage = "O valor deve ser maior que zero.")]
    public decimal Valor { get; set; }
}

using System.ComponentModel.DataAnnotations;

namespace BancoAula.Api.Dtos;

public class SolicitarEmprestimoRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Informe um cliente válido.")]
    public int ClienteId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Informe a conta que vai receber o dinheiro.")]
    public int ContaId { get; set; }

    // faixas de valor e de parcelas são validadas no EmprestimoService
    public decimal ValorSolicitado { get; set; }

    public int QuantidadeParcelas { get; set; }
}

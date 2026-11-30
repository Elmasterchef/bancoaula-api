using BancoAula.Api.Models.Enums;

namespace BancoAula.Api.Dtos;

public class PagamentoParcelaResponse
{
    public int EmprestimoId { get; set; }
    public int NumeroParcela { get; set; }
    public decimal ValorPago { get; set; }
    public DateTime DataPagamento { get; set; }
    public int ParcelasRestantes { get; set; }
    public StatusEmprestimo StatusEmprestimo { get; set; }
    public decimal SaldoConta { get; set; }
}

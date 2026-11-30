namespace BancoAula.Api.Dtos;

public class TransferenciaResponse
{
    public int ContaOrigemId { get; set; }
    public int ContaDestinoId { get; set; }
    public decimal Valor { get; set; }
    public DateTime DataHora { get; set; }
    public decimal SaldoOrigem { get; set; }
    public decimal SaldoDestino { get; set; }
}

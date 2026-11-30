namespace BancoAula.Api.Dtos;

public class ExtratoResponse
{
    public int ContaId { get; set; }
    public string Numero { get; set; } = string.Empty;
    public decimal SaldoAtual { get; set; }
    public List<TransacaoResponse> Transacoes { get; set; } = new();
}

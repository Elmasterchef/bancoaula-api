using BancoAula.Api.Models.Enums;

namespace BancoAula.Api.Models.Entities;

public class Cartao
{
    public int Id { get; set; }
    public int ContaId { get; set; }
    public string Numero { get; set; } = string.Empty;
    public string NomeImpresso { get; set; } = string.Empty;
    public decimal Limite { get; set; }
    public decimal LimiteDisponivel { get; set; }
    public StatusCartao Status { get; set; }
    public DateTime DataEmissao { get; set; }

    // mesmo controle de concorrência da conta, para duas compras não estourarem o limite juntas
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    public Conta Conta { get; set; } = null!;
    public List<CompraCartao> Compras { get; set; } = new();
}

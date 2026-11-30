using BancoAula.Api.Models.Enums;

namespace BancoAula.Api.Models.Entities;

public class Conta
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public int AgenciaId { get; set; }
    public string Numero { get; set; } = string.Empty;
    public TipoConta Tipo { get; set; }
    public decimal Saldo { get; set; }
    public bool Ativa { get; set; } = true;

    public Cliente Cliente { get; set; } = null!;
    public Agencia Agencia { get; set; } = null!;
    public List<Transacao> Transacoes { get; set; } = new();
}

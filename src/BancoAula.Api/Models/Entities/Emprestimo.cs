using BancoAula.Api.Models.Enums;

namespace BancoAula.Api.Models.Entities;

public class Emprestimo
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public int ContaId { get; set; }
    public decimal ValorSolicitado { get; set; }
    public decimal TaxaJurosMensal { get; set; }
    public int QuantidadeParcelas { get; set; }
    public StatusEmprestimo Status { get; set; }
    public string? MotivoRecusa { get; set; }
    public DateTime DataSolicitacao { get; set; }

    public Cliente Cliente { get; set; } = null!;
    public Conta Conta { get; set; } = null!;
    public List<Parcela> Parcelas { get; set; } = new();
}

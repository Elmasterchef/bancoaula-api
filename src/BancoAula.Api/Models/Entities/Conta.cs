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

    // controle de concorrência: o SQL Server muda esse valor a cada UPDATE da linha
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    public Cliente Cliente { get; set; } = null!;
    public Agencia Agencia { get; set; } = null!;
    public List<Transacao> Transacoes { get; set; } = new();
    public List<Emprestimo> Emprestimos { get; set; } = new();
    public List<Cartao> Cartoes { get; set; } = new();

    // Creditar e Debitar só movimentam o saldo e registram a transação.
    // As validações (conta ativa, saldo suficiente, valor > 0) ficam nos Services.
    public Transacao Creditar(decimal valor, TipoTransacao tipo, string descricao)
    {
        Saldo += valor;
        return RegistrarTransacao(valor, tipo, descricao);
    }

    public Transacao Debitar(decimal valor, TipoTransacao tipo, string descricao)
    {
        Saldo -= valor;
        return RegistrarTransacao(valor, tipo, descricao);
    }

    private Transacao RegistrarTransacao(decimal valor, TipoTransacao tipo, string descricao)
    {
        var transacao = new Transacao
        {
            Descricao = descricao,
            Tipo = tipo,
            Valor = valor,
            DataHora = DateTime.Now
        };

        Transacoes.Add(transacao);
        return transacao;
    }
}

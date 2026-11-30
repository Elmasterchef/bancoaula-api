using BancoAula.Api.Models.Entities;
using BancoAula.Api.Models.Enums;

namespace BancoAula.Api.Dtos;

// retorno de depósito e saque: a transação gerada e o saldo da conta depois da operação
public class OperacaoResponse
{
    public int TransacaoId { get; set; }
    public int ContaId { get; set; }
    public TipoTransacao Tipo { get; set; }
    public decimal Valor { get; set; }
    public DateTime DataHora { get; set; }
    public decimal SaldoAtual { get; set; }

    public static OperacaoResponse De(Transacao transacao, Conta conta)
    {
        return new OperacaoResponse
        {
            TransacaoId = transacao.Id,
            ContaId = conta.Id,
            Tipo = transacao.Tipo,
            Valor = transacao.Valor,
            DataHora = transacao.DataHora,
            SaldoAtual = conta.Saldo
        };
    }
}

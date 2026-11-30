using BancoAula.Api.Models.Entities;
using BancoAula.Api.Models.Enums;

namespace BancoAula.Api.Dtos;

public class TransacaoResponse
{
    public int Id { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public TipoTransacao Tipo { get; set; }
    public decimal Valor { get; set; }
    public DateTime DataHora { get; set; }

    public static TransacaoResponse De(Transacao transacao)
    {
        return new TransacaoResponse
        {
            Id = transacao.Id,
            Descricao = transacao.Descricao,
            Tipo = transacao.Tipo,
            Valor = transacao.Valor,
            DataHora = transacao.DataHora
        };
    }
}

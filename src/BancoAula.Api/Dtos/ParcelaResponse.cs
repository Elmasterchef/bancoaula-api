using BancoAula.Api.Models.Entities;
using BancoAula.Api.Models.Enums;

namespace BancoAula.Api.Dtos;

public class ParcelaResponse
{
    public int Numero { get; set; }
    public decimal Valor { get; set; }
    public DateTime DataVencimento { get; set; }
    public StatusParcela Status { get; set; }
    public DateTime? DataPagamento { get; set; }

    public static ParcelaResponse De(Parcela parcela)
    {
        return new ParcelaResponse
        {
            Numero = parcela.Numero,
            Valor = parcela.Valor,
            DataVencimento = parcela.DataVencimento,
            Status = parcela.Status,
            DataPagamento = parcela.DataPagamento
        };
    }
}

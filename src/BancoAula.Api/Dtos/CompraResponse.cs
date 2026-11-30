using BancoAula.Api.Models.Entities;

namespace BancoAula.Api.Dtos;

public class CompraResponse
{
    public int Id { get; set; }
    public int CartaoId { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public DateTime DataCompra { get; set; }
    public bool Paga { get; set; }

    public static CompraResponse De(CompraCartao compra)
    {
        return new CompraResponse
        {
            Id = compra.Id,
            CartaoId = compra.CartaoId,
            Descricao = compra.Descricao,
            Valor = compra.Valor,
            DataCompra = compra.DataCompra,
            Paga = compra.Paga
        };
    }
}

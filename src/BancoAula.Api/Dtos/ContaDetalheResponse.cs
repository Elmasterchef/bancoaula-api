using BancoAula.Api.Models.Entities;
using BancoAula.Api.Models.Enums;

namespace BancoAula.Api.Dtos;

// usado no GET /api/contas/{id}: devolve a conta junto com os dados do cliente e da agência
public class ContaDetalheResponse
{
    public int Id { get; set; }
    public string Numero { get; set; } = string.Empty;
    public TipoConta Tipo { get; set; }
    public decimal Saldo { get; set; }
    public bool Ativa { get; set; }
    public ClienteResponse Cliente { get; set; } = null!;
    public AgenciaResponse Agencia { get; set; } = null!;

    public static ContaDetalheResponse De(Conta conta)
    {
        return new ContaDetalheResponse
        {
            Id = conta.Id,
            Numero = conta.Numero,
            Tipo = conta.Tipo,
            Saldo = conta.Saldo,
            Ativa = conta.Ativa,
            Cliente = ClienteResponse.De(conta.Cliente),
            Agencia = AgenciaResponse.De(conta.Agencia)
        };
    }
}

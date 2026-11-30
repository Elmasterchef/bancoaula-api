using BancoAula.Api.Models.Entities;
using BancoAula.Api.Models.Enums;

namespace BancoAula.Api.Dtos;

public class ContaResponse
{
    public int Id { get; set; }
    public string Numero { get; set; } = string.Empty;
    public TipoConta Tipo { get; set; }
    public decimal Saldo { get; set; }
    public bool Ativa { get; set; }
    public int ClienteId { get; set; }
    public int AgenciaId { get; set; }

    public static ContaResponse De(Conta conta)
    {
        return new ContaResponse
        {
            Id = conta.Id,
            Numero = conta.Numero,
            Tipo = conta.Tipo,
            Saldo = conta.Saldo,
            Ativa = conta.Ativa,
            ClienteId = conta.ClienteId,
            AgenciaId = conta.AgenciaId
        };
    }
}

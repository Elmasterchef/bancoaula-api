using BancoAula.Api.Models.Entities;

namespace BancoAula.Api.Dtos;

public class AgenciaResponse
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Cidade { get; set; } = string.Empty;

    public static AgenciaResponse De(Agencia agencia)
    {
        return new AgenciaResponse
        {
            Id = agencia.Id,
            Nome = agencia.Nome,
            Cidade = agencia.Cidade
        };
    }
}

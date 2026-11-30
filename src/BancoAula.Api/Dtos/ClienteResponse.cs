using BancoAula.Api.Models.Entities;

namespace BancoAula.Api.Dtos;

public class ClienteResponse
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Cpf { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Cidade { get; set; }

    public static ClienteResponse De(Cliente cliente)
    {
        return new ClienteResponse
        {
            Id = cliente.Id,
            Nome = cliente.Nome,
            Cpf = cliente.Cpf,
            Email = cliente.Email,
            Cidade = cliente.Cidade
        };
    }
}

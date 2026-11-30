using BancoAula.Api.Models.Entities;

namespace BancoAula.Api.Repositories.Interfaces;

public interface IClienteRepository
{
    Task<List<Cliente>> ListarAsync();
    Task<Cliente?> ObterPorIdAsync(int id);
    Task<bool> ExisteAsync(int id);
    Task<bool> CpfExisteAsync(string cpf, int? ignorarClienteId = null);
    Task<bool> PossuiContasAsync(int id);
    Task<bool> PossuiEmprestimosAsync(int id);
    void Adicionar(Cliente cliente);
    void Remover(Cliente cliente);
    Task SalvarAsync();
}

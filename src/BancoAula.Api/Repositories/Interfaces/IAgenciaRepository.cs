using BancoAula.Api.Models.Entities;

namespace BancoAula.Api.Repositories.Interfaces;

public interface IAgenciaRepository
{
    Task<List<Agencia>> ListarAsync();
    Task<Agencia?> ObterPorIdAsync(int id);
    Task<bool> ExisteAsync(int id);
    Task<bool> PossuiContasAsync(int id);
    void Adicionar(Agencia agencia);
    void Remover(Agencia agencia);
    Task SalvarAsync();
}

using BancoAula.Api.Models.Entities;

namespace BancoAula.Api.Repositories.Interfaces;

public interface IEmprestimoRepository
{
    Task<Emprestimo?> ObterComParcelasAsync(int id);
    void Adicionar(Emprestimo emprestimo);
    Task SalvarAsync();
}

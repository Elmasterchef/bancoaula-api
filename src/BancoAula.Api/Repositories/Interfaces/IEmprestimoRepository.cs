using BancoAula.Api.Models.Entities;
using BancoAula.Api.Models.Enums;

namespace BancoAula.Api.Repositories.Interfaces;

public interface IEmprestimoRepository
{
    Task<List<Emprestimo>> ListarAsync(int? clienteId, StatusEmprestimo? status);
    Task<Emprestimo?> ObterComParcelasAsync(int id);
    Task<bool> ContaPossuiEmprestimoEmAbertoAsync(int contaId);
    void Adicionar(Emprestimo emprestimo);
    Task SalvarAsync();
}

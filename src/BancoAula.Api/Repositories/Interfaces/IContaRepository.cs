using BancoAula.Api.Models.Entities;
using BancoAula.Api.Models.Enums;

namespace BancoAula.Api.Repositories.Interfaces;

public interface IContaRepository
{
    Task<List<Conta>> ListarAsync(int? clienteId, int? agenciaId, TipoConta? tipo, bool? ativa);
    Task<Conta?> ObterPorIdAsync(int id);
    Task<Conta?> ObterComClienteEAgenciaAsync(int id);
    Task<bool> NumeroExisteAsync(string numero);
    Task<decimal> SomarSaldoContasAtivasAsync(int clienteId);
    void Adicionar(Conta conta);
    Task SalvarAsync();
}

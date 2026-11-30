using BancoAula.Api.Models.Entities;
using BancoAula.Api.Models.Enums;

namespace BancoAula.Api.Repositories.Interfaces;

public interface ITransacaoRepository
{
    Task<List<Transacao>> ListarPorContaAsync(int contaId, DateTime? de, DateTime? ate, TipoTransacao? tipo);
}

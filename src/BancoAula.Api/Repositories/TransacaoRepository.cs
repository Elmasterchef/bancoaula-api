using BancoAula.Api.Data;
using BancoAula.Api.Models.Entities;
using BancoAula.Api.Models.Enums;
using BancoAula.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.Api.Repositories;

public class TransacaoRepository : ITransacaoRepository
{
    private readonly BancoContext _context;

    public TransacaoRepository(BancoContext context)
    {
        _context = context;
    }

    public Task<List<Transacao>> ListarPorContaAsync(int contaId, DateTime? de, DateTime? ate, TipoTransacao? tipo)
    {
        var consulta = _context.Transacoes.AsNoTracking().Where(t => t.ContaId == contaId);

        if (de.HasValue)
            consulta = consulta.Where(t => t.DataHora >= de.Value.Date);

        if (ate.HasValue)
        {
            // considera o dia "ate" inteiro (até 23:59:59)
            var limite = ate.Value.Date.AddDays(1);
            consulta = consulta.Where(t => t.DataHora < limite);
        }

        if (tipo.HasValue)
            consulta = consulta.Where(t => t.Tipo == tipo.Value);

        return consulta
            .OrderByDescending(t => t.DataHora)
            .ThenByDescending(t => t.Id)
            .ToListAsync();
    }
}

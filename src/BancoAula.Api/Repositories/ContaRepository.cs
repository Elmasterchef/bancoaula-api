using BancoAula.Api.Data;
using BancoAula.Api.Models.Entities;
using BancoAula.Api.Models.Enums;
using BancoAula.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.Api.Repositories;

public class ContaRepository : IContaRepository
{
    private readonly BancoContext _context;

    public ContaRepository(BancoContext context)
    {
        _context = context;
    }

    public Task<List<Conta>> ListarAsync(int? clienteId, int? agenciaId, TipoConta? tipo, bool? ativa)
    {
        // cada filtro só entra na consulta se foi informado na query string
        var consulta = _context.Contas.AsNoTracking().AsQueryable();

        if (clienteId.HasValue)
            consulta = consulta.Where(c => c.ClienteId == clienteId.Value);

        if (agenciaId.HasValue)
            consulta = consulta.Where(c => c.AgenciaId == agenciaId.Value);

        if (tipo.HasValue)
            consulta = consulta.Where(c => c.Tipo == tipo.Value);

        if (ativa.HasValue)
            consulta = consulta.Where(c => c.Ativa == ativa.Value);

        return consulta.OrderBy(c => c.Id).ToListAsync();
    }

    public Task<Conta?> ObterPorIdAsync(int id)
    {
        return _context.Contas.FirstOrDefaultAsync(c => c.Id == id);
    }

    public Task<Conta?> ObterComClienteEAgenciaAsync(int id)
    {
        return _context.Contas
            .AsNoTracking()
            .Include(c => c.Cliente)
            .Include(c => c.Agencia)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public Task<bool> NumeroExisteAsync(string numero)
    {
        return _context.Contas.AnyAsync(c => c.Numero == numero);
    }

    public Task<decimal> SomarSaldoContasAtivasAsync(int clienteId)
    {
        return _context.Contas
            .Where(c => c.ClienteId == clienteId && c.Ativa)
            .SumAsync(c => c.Saldo);
    }

    public void Adicionar(Conta conta)
    {
        _context.Contas.Add(conta);
    }

    public Task SalvarAsync()
    {
        return _context.SaveChangesAsync();
    }
}

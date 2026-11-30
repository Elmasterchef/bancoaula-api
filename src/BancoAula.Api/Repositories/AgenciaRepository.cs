using BancoAula.Api.Data;
using BancoAula.Api.Models.Entities;
using BancoAula.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.Api.Repositories;

public class AgenciaRepository : IAgenciaRepository
{
    private readonly BancoContext _context;

    public AgenciaRepository(BancoContext context)
    {
        _context = context;
    }

    public Task<List<Agencia>> ListarAsync()
    {
        return _context.Agencias.AsNoTracking().OrderBy(a => a.Id).ToListAsync();
    }

    public Task<Agencia?> ObterPorIdAsync(int id)
    {
        return _context.Agencias.FirstOrDefaultAsync(a => a.Id == id);
    }

    public Task<bool> ExisteAsync(int id)
    {
        return _context.Agencias.AnyAsync(a => a.Id == id);
    }

    public Task<bool> PossuiContasAsync(int id)
    {
        return _context.Contas.AnyAsync(c => c.AgenciaId == id);
    }

    public void Adicionar(Agencia agencia)
    {
        _context.Agencias.Add(agencia);
    }

    public void Remover(Agencia agencia)
    {
        _context.Agencias.Remove(agencia);
    }

    public Task SalvarAsync()
    {
        return _context.SaveChangesAsync();
    }
}

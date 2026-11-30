using BancoAula.Api.Data;
using BancoAula.Api.Models.Entities;
using BancoAula.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.Api.Repositories;

public class ClienteRepository : IClienteRepository
{
    private readonly BancoContext _context;

    public ClienteRepository(BancoContext context)
    {
        _context = context;
    }

    public Task<List<Cliente>> ListarAsync()
    {
        return _context.Clientes.AsNoTracking().OrderBy(c => c.Id).ToListAsync();
    }

    public Task<Cliente?> ObterPorIdAsync(int id)
    {
        return _context.Clientes.FirstOrDefaultAsync(c => c.Id == id);
    }

    public Task<bool> ExisteAsync(int id)
    {
        return _context.Clientes.AnyAsync(c => c.Id == id);
    }

    // ignorarClienteId é usado na atualização, para o próprio cliente não contar como duplicado
    public Task<bool> CpfExisteAsync(string cpf, int? ignorarClienteId = null)
    {
        return _context.Clientes.AnyAsync(c => c.Cpf == cpf && c.Id != ignorarClienteId);
    }

    public Task<bool> PossuiContasAsync(int id)
    {
        return _context.Contas.AnyAsync(c => c.ClienteId == id);
    }

    public Task<bool> PossuiEmprestimosAsync(int id)
    {
        return _context.Emprestimos.AnyAsync(e => e.ClienteId == id);
    }

    public void Adicionar(Cliente cliente)
    {
        _context.Clientes.Add(cliente);
    }

    public void Remover(Cliente cliente)
    {
        _context.Clientes.Remove(cliente);
    }

    public Task SalvarAsync()
    {
        return _context.SaveChangesAsync();
    }
}

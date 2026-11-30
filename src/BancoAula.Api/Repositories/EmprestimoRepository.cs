using BancoAula.Api.Data;
using BancoAula.Api.Models.Entities;
using BancoAula.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.Api.Repositories;

public class EmprestimoRepository : IEmprestimoRepository
{
    private readonly BancoContext _context;

    public EmprestimoRepository(BancoContext context)
    {
        _context = context;
    }

    public Task<Emprestimo?> ObterComParcelasAsync(int id)
    {
        return _context.Emprestimos
            .Include(e => e.Parcelas)
            .Include(e => e.Conta)
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public void Adicionar(Emprestimo emprestimo)
    {
        _context.Emprestimos.Add(emprestimo);
    }

    public Task SalvarAsync()
    {
        return _context.SaveChangesAsync();
    }
}

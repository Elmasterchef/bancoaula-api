using BancoAula.Api.Data;
using BancoAula.Api.Models.Entities;
using BancoAula.Api.Models.Enums;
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

    public Task<List<Emprestimo>> ListarAsync(int? clienteId, StatusEmprestimo? status)
    {
        var consulta = _context.Emprestimos.AsNoTracking().AsQueryable();

        if (clienteId.HasValue)
            consulta = consulta.Where(e => e.ClienteId == clienteId.Value);

        if (status.HasValue)
            consulta = consulta.Where(e => e.Status == status.Value);

        return consulta.OrderByDescending(e => e.DataSolicitacao).ToListAsync();
    }

    public Task<Emprestimo?> ObterComParcelasAsync(int id)
    {
        return _context.Emprestimos
            .Include(e => e.Parcelas)
            .Include(e => e.Conta)
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    // empréstimo "em aberto" = aprovado e ainda não quitado
    public Task<bool> ContaPossuiEmprestimoEmAbertoAsync(int contaId)
    {
        return _context.Emprestimos.AnyAsync(e => e.ContaId == contaId && e.Status == StatusEmprestimo.Aprovado);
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

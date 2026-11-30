using BancoAula.Api.Data;
using BancoAula.Api.Models.Entities;
using BancoAula.Api.Models.Enums;
using BancoAula.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.Api.Repositories;

public class CartaoRepository : ICartaoRepository
{
    private readonly BancoContext _context;

    public CartaoRepository(BancoContext context)
    {
        _context = context;
    }

    public Task<Cartao?> ObterPorIdAsync(int id)
    {
        return _context.Cartoes.FirstOrDefaultAsync(c => c.Id == id);
    }

    public Task<Cartao?> ObterComContaAsync(int id)
    {
        return _context.Cartoes
            .Include(c => c.Conta)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public Task<bool> NumeroExisteAsync(string numero)
    {
        return _context.Cartoes.AnyAsync(c => c.Numero == numero);
    }

    public Task<bool> ContaPossuiCartaoAtivoAsync(int contaId)
    {
        return _context.Cartoes.AnyAsync(c => c.ContaId == contaId && c.Status == StatusCartao.Ativo);
    }

    public Task<List<CompraCartao>> ListarComprasDoMesAsync(int cartaoId, int mes, int ano)
    {
        var inicio = new DateTime(ano, mes, 1);
        var fim = inicio.AddMonths(1);

        return _context.ComprasCartao
            .Where(c => c.CartaoId == cartaoId && c.DataCompra >= inicio && c.DataCompra < fim)
            .OrderBy(c => c.DataCompra)
            .ToListAsync();
    }

    public void Adicionar(Cartao cartao)
    {
        _context.Cartoes.Add(cartao);
    }

    public void AdicionarCompra(CompraCartao compra)
    {
        _context.ComprasCartao.Add(compra);
    }

    public Task SalvarAsync()
    {
        return _context.SaveChangesAsync();
    }
}

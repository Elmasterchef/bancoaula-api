using BancoAula.Api.Models.Entities;

namespace BancoAula.Api.Repositories.Interfaces;

public interface ICartaoRepository
{
    Task<Cartao?> ObterPorIdAsync(int id);
    Task<Cartao?> ObterComContaAsync(int id);
    Task<bool> NumeroExisteAsync(string numero);
    Task<bool> ContaPossuiCartaoAtivoAsync(int contaId);
    Task<List<CompraCartao>> ListarComprasDoMesAsync(int cartaoId, int mes, int ano);
    void Adicionar(Cartao cartao);
    void AdicionarCompra(CompraCartao compra);
    Task SalvarAsync();
}

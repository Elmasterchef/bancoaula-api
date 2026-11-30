using BancoAula.Api.Models.Entities;

namespace BancoAula.Api.Repositories.Interfaces;

public interface ICartaoRepository
{
    Task<Cartao?> ObterPorIdAsync(int id);
    Task<bool> NumeroExisteAsync(string numero);
    Task<bool> ContaPossuiCartaoAtivoAsync(int contaId);
    void Adicionar(Cartao cartao);
    void AdicionarCompra(CompraCartao compra);
    Task SalvarAsync();
}

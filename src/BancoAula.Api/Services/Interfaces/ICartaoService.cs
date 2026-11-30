using BancoAula.Api.Dtos;

namespace BancoAula.Api.Services.Interfaces;

public interface ICartaoService
{
    Task<CartaoResponse> ObterPorIdAsync(int id);
    Task<CartaoResponse> EmitirAsync(EmitirCartaoRequest request);
    Task<RegistroCompraResponse> RegistrarCompraAsync(int cartaoId, CompraRequest request);
    Task<FaturaResponse> ObterFaturaAsync(int cartaoId, int mes, int ano);
    Task<PagamentoFaturaResponse> PagarFaturaAsync(int cartaoId, PagarFaturaRequest request);
    Task<CartaoResponse> BloquearAsync(int cartaoId);
    Task<CartaoResponse> DesbloquearAsync(int cartaoId);
}

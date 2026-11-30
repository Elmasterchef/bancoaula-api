using BancoAula.Api.Dtos;

namespace BancoAula.Api.Services.Interfaces;

public interface IClienteService
{
    Task<List<ClienteResponse>> ListarAsync();
    Task<ClienteResponse> ObterPorIdAsync(int id);
    Task<ClienteResponse> CriarAsync(ClienteRequest request);
    Task<ClienteResponse> AtualizarAsync(int id, ClienteRequest request);
    Task RemoverAsync(int id);
}

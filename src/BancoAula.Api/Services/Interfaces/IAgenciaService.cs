using BancoAula.Api.Dtos;

namespace BancoAula.Api.Services.Interfaces;

public interface IAgenciaService
{
    Task<List<AgenciaResponse>> ListarAsync();
    Task<AgenciaResponse> ObterPorIdAsync(int id);
    Task<AgenciaResponse> CriarAsync(AgenciaRequest request);
    Task<AgenciaResponse> AtualizarAsync(int id, AgenciaRequest request);
    Task RemoverAsync(int id);
}

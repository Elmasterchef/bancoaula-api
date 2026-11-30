using BancoAula.Api.Dtos;
using BancoAula.Api.Models.Enums;

namespace BancoAula.Api.Services.Interfaces;

public interface IContaService
{
    Task<List<ContaResponse>> ListarAsync(int? clienteId, int? agenciaId, TipoConta? tipo, bool? ativa);
    Task<ContaDetalheResponse> ObterPorIdAsync(int id);
    Task<ContaDetalheResponse> AbrirAsync(AbrirContaRequest request);
    Task<ContaResponse> EncerrarAsync(int id);
}

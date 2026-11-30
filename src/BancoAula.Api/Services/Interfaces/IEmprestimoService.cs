using BancoAula.Api.Dtos;

namespace BancoAula.Api.Services.Interfaces;

public interface IEmprestimoService
{
    Task<EmprestimoDetalheResponse> ObterPorIdAsync(int id);
    Task<EmprestimoDetalheResponse> SolicitarAsync(SolicitarEmprestimoRequest request);
}

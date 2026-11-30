using BancoAula.Api.Dtos;
using BancoAula.Api.Models.Enums;

namespace BancoAula.Api.Services.Interfaces;

public interface IEmprestimoService
{
    Task<List<EmprestimoResponse>> ListarAsync(int? clienteId, StatusEmprestimo? status);
    Task<EmprestimoDetalheResponse> ObterPorIdAsync(int id);
    Task<EmprestimoDetalheResponse> SolicitarAsync(SolicitarEmprestimoRequest request);
    Task<PagamentoParcelaResponse> PagarParcelaAsync(int emprestimoId, int numeroParcela);
}

using BancoAula.Api.Dtos;

namespace BancoAula.Api.Services.Interfaces;

public interface IMovimentacaoService
{
    Task<OperacaoResponse> DepositarAsync(int contaId, decimal valor);
    Task<OperacaoResponse> SacarAsync(int contaId, decimal valor);
    Task<TransferenciaResponse> TransferirAsync(TransferenciaRequest request);
}

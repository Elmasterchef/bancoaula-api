using BancoAula.Api.Dtos;
using BancoAula.Api.Models.Enums;

namespace BancoAula.Api.Services.Interfaces;

public interface IMovimentacaoService
{
    Task<OperacaoResponse> DepositarAsync(int contaId, decimal valor);
    Task<OperacaoResponse> SacarAsync(int contaId, decimal valor);
    Task<TransferenciaResponse> TransferirAsync(TransferenciaRequest request);
    Task<ExtratoResponse> ObterExtratoAsync(int contaId, DateTime? de, DateTime? ate, TipoTransacao? tipo);
}

using BancoAula.Api.Dtos;
using BancoAula.Api.Exceptions;
using BancoAula.Api.Models.Entities;
using BancoAula.Api.Models.Enums;
using BancoAula.Api.Repositories.Interfaces;
using BancoAula.Api.Services.Interfaces;

namespace BancoAula.Api.Services;

public class MovimentacaoService : IMovimentacaoService
{
    private readonly IContaRepository _contaRepository;
    private readonly ITransacaoRepository _transacaoRepository;

    public MovimentacaoService(IContaRepository contaRepository, ITransacaoRepository transacaoRepository)
    {
        _contaRepository = contaRepository;
        _transacaoRepository = transacaoRepository;
    }

    public async Task<OperacaoResponse> DepositarAsync(int contaId, decimal valor)
    {
        ValidarValor(valor);
        var conta = await BuscarContaAtivaAsync(contaId);

        var transacao = conta.Creditar(valor, TipoTransacao.Deposito, "Depósito em conta");
        await _contaRepository.SalvarAsync();

        return OperacaoResponse.De(transacao, conta);
    }

    public async Task<OperacaoResponse> SacarAsync(int contaId, decimal valor)
    {
        ValidarValor(valor);
        var conta = await BuscarContaAtivaAsync(contaId);

        if (conta.Saldo < valor)
            throw new SaldoInsuficienteException();

        var transacao = conta.Debitar(valor, TipoTransacao.Saque, "Saque em conta");
        await _contaRepository.SalvarAsync();

        return OperacaoResponse.De(transacao, conta);
    }

    public async Task<TransferenciaResponse> TransferirAsync(TransferenciaRequest request)
    {
        ValidarValor(request.Valor);

        if (request.ContaOrigemId == request.ContaDestinoId)
            throw new ValidacaoException("A conta de origem e a conta de destino devem ser diferentes.");

        var origem = await BuscarContaAtivaAsync(request.ContaOrigemId);
        var destino = await BuscarContaAtivaAsync(request.ContaDestinoId);

        if (origem.Saldo < request.Valor)
            throw new SaldoInsuficienteException();

        var enviada = origem.Debitar(request.Valor, TipoTransacao.TransferenciaEnviada,
            $"Transferência enviada para a conta {destino.Numero}");
        destino.Creditar(request.Valor, TipoTransacao.TransferenciaRecebida,
            $"Transferência recebida da conta {origem.Numero}");

        // Um único SaveChanges grava as duas contas e as duas transações dentro da mesma
        // transação do banco: se qualquer parte falhar, nada é gravado (operação atômica).
        await _contaRepository.SalvarAsync();

        return new TransferenciaResponse
        {
            ContaOrigemId = origem.Id,
            ContaDestinoId = destino.Id,
            Valor = request.Valor,
            DataHora = enviada.DataHora,
            SaldoOrigem = origem.Saldo,
            SaldoDestino = destino.Saldo
        };
    }

    public async Task<ExtratoResponse> ObterExtratoAsync(int contaId, DateTime? de, DateTime? ate, TipoTransacao? tipo)
    {
        var conta = await _contaRepository.ObterPorIdAsync(contaId)
            ?? throw new NaoEncontradoException($"Conta {contaId} não encontrada.");

        if (de.HasValue && ate.HasValue && de.Value.Date > ate.Value.Date)
            throw new ValidacaoException("A data inicial (de) não pode ser maior que a data final (ate).");

        var transacoes = await _transacaoRepository.ListarPorContaAsync(contaId, de, ate, tipo);

        return new ExtratoResponse
        {
            ContaId = conta.Id,
            Numero = conta.Numero,
            SaldoAtual = conta.Saldo,
            Transacoes = transacoes.Select(TransacaoResponse.De).ToList()
        };
    }

    private async Task<Conta> BuscarContaAtivaAsync(int contaId)
    {
        var conta = await _contaRepository.ObterPorIdAsync(contaId)
            ?? throw new NaoEncontradoException($"Conta {contaId} não encontrada.");

        if (!conta.Ativa)
            throw new RegraNegocioException($"A conta {conta.Numero} está inativa.");

        return conta;
    }

    private static void ValidarValor(decimal valor)
    {
        if (valor <= 0)
            throw new ValidacaoException("O valor deve ser maior que zero.");
    }
}

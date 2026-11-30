using BancoAula.Api.Dtos;
using BancoAula.Api.Exceptions;
using BancoAula.Api.Models.Entities;
using BancoAula.Api.Models.Enums;
using BancoAula.Api.Repositories.Interfaces;
using BancoAula.Api.Services.Interfaces;

namespace BancoAula.Api.Services;

public class EmprestimoService : IEmprestimoService
{
    public const decimal TaxaJurosMensal = 0.02m;
    public const decimal ValorMinimo = 500m;
    public const decimal ValorMaximo = 50_000m;
    public const int ParcelasMinimo = 6;
    public const int ParcelasMaximo = 48;
    public const decimal PercentualSaldoMinimo = 0.10m;

    private readonly IEmprestimoRepository _emprestimoRepository;
    private readonly IContaRepository _contaRepository;
    private readonly IClienteRepository _clienteRepository;

    public EmprestimoService(
        IEmprestimoRepository emprestimoRepository,
        IContaRepository contaRepository,
        IClienteRepository clienteRepository)
    {
        _emprestimoRepository = emprestimoRepository;
        _contaRepository = contaRepository;
        _clienteRepository = clienteRepository;
    }

    public async Task<List<EmprestimoResponse>> ListarAsync(int? clienteId, StatusEmprestimo? status)
    {
        var emprestimos = await _emprestimoRepository.ListarAsync(clienteId, status);
        return emprestimos.Select(e => new EmprestimoResponse(e)).ToList();
    }

    public async Task<EmprestimoDetalheResponse> ObterPorIdAsync(int id)
    {
        var emprestimo = await BuscarEmprestimoAsync(id);
        return new EmprestimoDetalheResponse(emprestimo);
    }

    public async Task<EmprestimoDetalheResponse> SolicitarAsync(SolicitarEmprestimoRequest request)
    {
        ValidarValorEParcelas(request.ValorSolicitado, request.QuantidadeParcelas);

        if (!await _clienteRepository.ExisteAsync(request.ClienteId))
            throw new NaoEncontradoException($"Cliente {request.ClienteId} não encontrado.");

        var conta = await _contaRepository.ObterPorIdAsync(request.ContaId)
            ?? throw new NaoEncontradoException($"Conta {request.ContaId} não encontrada.");

        if (conta.ClienteId != request.ClienteId)
            throw new RegraNegocioException("A conta informada não pertence a esse cliente.");

        if (!conta.Ativa)
            throw new RegraNegocioException("A conta informada está inativa.");

        var emprestimo = new Emprestimo
        {
            ClienteId = request.ClienteId,
            ContaId = request.ContaId,
            ValorSolicitado = request.ValorSolicitado,
            TaxaJurosMensal = TaxaJurosMensal,
            QuantidadeParcelas = request.QuantidadeParcelas,
            DataSolicitacao = DateTime.Now
        };

        // análise automática: soma dos saldos das contas ativas >= 10% do valor pedido
        var saldoTotal = await _contaRepository.SomarSaldoContasAtivasAsync(request.ClienteId);
        var saldoExigido = request.ValorSolicitado * PercentualSaldoMinimo;

        if (saldoTotal < saldoExigido)
        {
            emprestimo.Status = StatusEmprestimo.Recusado;
            emprestimo.MotivoRecusa =
                $"O saldo somado das contas ativas (R$ {saldoTotal:N2}) é menor que 10% do valor solicitado (R$ {saldoExigido:N2}).";
        }
        else
        {
            emprestimo.Status = StatusEmprestimo.Aprovado;
            GerarParcelas(emprestimo);
            conta.Creditar(request.ValorSolicitado, TipoTransacao.Emprestimo, "Crédito de empréstimo aprovado");
        }

        // empréstimo, parcelas, saldo da conta e transação vão juntos no mesmo SaveChanges
        _emprestimoRepository.Adicionar(emprestimo);
        await _emprestimoRepository.SalvarAsync();

        return new EmprestimoDetalheResponse(emprestimo);
    }

    public async Task<PagamentoParcelaResponse> PagarParcelaAsync(int emprestimoId, int numeroParcela)
    {
        var emprestimo = await BuscarEmprestimoAsync(emprestimoId);

        if (emprestimo.Status == StatusEmprestimo.Recusado)
            throw new RegraNegocioException("Empréstimo recusado não possui parcelas para pagar.");

        if (emprestimo.Status == StatusEmprestimo.Quitado)
            throw new RegraNegocioException("Esse empréstimo já está quitado.");

        var parcela = emprestimo.Parcelas.FirstOrDefault(p => p.Numero == numeroParcela)
            ?? throw new NaoEncontradoException($"Parcela {numeroParcela} não encontrada nesse empréstimo.");

        if (parcela.Status == StatusParcela.Paga)
            throw new RegraNegocioException($"A parcela {numeroParcela} já foi paga.");

        // as parcelas precisam ser pagas em ordem
        var anteriorPendente = emprestimo.Parcelas
            .Where(p => p.Numero < numeroParcela && p.Status == StatusParcela.Pendente)
            .OrderBy(p => p.Numero)
            .FirstOrDefault();

        if (anteriorPendente != null)
            throw new RegraNegocioException($"A parcela {anteriorPendente.Numero} ainda está pendente. Pague as parcelas em ordem.");

        var conta = emprestimo.Conta;
        if (!conta.Ativa)
            throw new RegraNegocioException("A conta vinculada ao empréstimo está inativa.");

        if (conta.Saldo < parcela.Valor)
            throw new SaldoInsuficienteException();

        conta.Debitar(parcela.Valor, TipoTransacao.PagamentoParcela,
            $"Pagamento da parcela {parcela.Numero}/{emprestimo.QuantidadeParcelas} do empréstimo {emprestimo.Id}");

        parcela.Status = StatusParcela.Paga;
        parcela.DataPagamento = DateTime.Now;

        var restantes = emprestimo.Parcelas.Count(p => p.Status == StatusParcela.Pendente);
        if (restantes == 0)
            emprestimo.Status = StatusEmprestimo.Quitado;

        // débito, transação, parcela e status do empréstimo num único SaveChanges (atômico)
        await _emprestimoRepository.SalvarAsync();

        return new PagamentoParcelaResponse
        {
            EmprestimoId = emprestimo.Id,
            NumeroParcela = parcela.Numero,
            ValorPago = parcela.Valor,
            DataPagamento = parcela.DataPagamento.Value,
            ParcelasRestantes = restantes,
            StatusEmprestimo = emprestimo.Status,
            SaldoConta = conta.Saldo
        };
    }

    // Tabela Price: Parcela = V * i / (1 - (1 + i)^-n), arredondada para 2 casas
    public static decimal CalcularParcela(decimal valor, decimal taxa, int quantidadeParcelas)
    {
        // (1 + i)^n calculado com decimal para não perder precisão com double
        decimal fator = 1m;
        for (int i = 0; i < quantidadeParcelas; i++)
            fator *= 1 + taxa;

        // (1 + i)^-n é o mesmo que 1 / (1 + i)^n
        var parcela = valor * taxa / (1 - 1 / fator);
        return Math.Round(parcela, 2, MidpointRounding.AwayFromZero);
    }

    private static void GerarParcelas(Emprestimo emprestimo)
    {
        var valorParcela = CalcularParcela(emprestimo.ValorSolicitado, emprestimo.TaxaJurosMensal, emprestimo.QuantidadeParcelas);

        for (int numero = 1; numero <= emprestimo.QuantidadeParcelas; numero++)
        {
            emprestimo.Parcelas.Add(new Parcela
            {
                Numero = numero,
                Valor = valorParcela,
                DataVencimento = emprestimo.DataSolicitacao.Date.AddMonths(numero),
                Status = StatusParcela.Pendente
            });
        }
    }

    private static void ValidarValorEParcelas(decimal valor, int quantidadeParcelas)
    {
        if (valor < ValorMinimo || valor > ValorMaximo)
            throw new ValidacaoException($"O valor solicitado deve estar entre R$ {ValorMinimo:N2} e R$ {ValorMaximo:N2}.");

        if (decimal.Round(valor, 2) != valor)
            throw new ValidacaoException("O valor deve ter no máximo 2 casas decimais.");

        if (quantidadeParcelas < ParcelasMinimo || quantidadeParcelas > ParcelasMaximo)
            throw new ValidacaoException($"A quantidade de parcelas deve estar entre {ParcelasMinimo} e {ParcelasMaximo}.");
    }

    private async Task<Emprestimo> BuscarEmprestimoAsync(int id)
    {
        return await _emprestimoRepository.ObterComParcelasAsync(id)
            ?? throw new NaoEncontradoException($"Empréstimo {id} não encontrado.");
    }
}

using BancoAula.Api.Dtos;
using BancoAula.Api.Exceptions;
using BancoAula.Api.Models.Entities;
using BancoAula.Api.Models.Enums;
using BancoAula.Api.Repositories.Interfaces;
using BancoAula.Api.Services.Interfaces;

namespace BancoAula.Api.Services;

public class ContaService : IContaService
{
    private readonly IContaRepository _contaRepository;
    private readonly IClienteRepository _clienteRepository;
    private readonly IAgenciaRepository _agenciaRepository;
    private readonly IEmprestimoRepository _emprestimoRepository;
    private readonly ICartaoRepository _cartaoRepository;

    public ContaService(
        IContaRepository contaRepository,
        IClienteRepository clienteRepository,
        IAgenciaRepository agenciaRepository,
        IEmprestimoRepository emprestimoRepository,
        ICartaoRepository cartaoRepository)
    {
        _contaRepository = contaRepository;
        _clienteRepository = clienteRepository;
        _agenciaRepository = agenciaRepository;
        _emprestimoRepository = emprestimoRepository;
        _cartaoRepository = cartaoRepository;
    }

    public async Task<List<ContaResponse>> ListarAsync(int? clienteId, int? agenciaId, TipoConta? tipo, bool? ativa)
    {
        var contas = await _contaRepository.ListarAsync(clienteId, agenciaId, tipo, ativa);
        return contas.Select(ContaResponse.De).ToList();
    }

    public async Task<ContaDetalheResponse> ObterPorIdAsync(int id)
    {
        var conta = await _contaRepository.ObterComClienteEAgenciaAsync(id)
            ?? throw new NaoEncontradoException($"Conta {id} não encontrada.");

        return ContaDetalheResponse.De(conta);
    }

    public async Task<ContaDetalheResponse> AbrirAsync(AbrirContaRequest request)
    {
        if (!await _clienteRepository.ExisteAsync(request.ClienteId))
            throw new NaoEncontradoException($"Cliente {request.ClienteId} não encontrado.");

        if (!await _agenciaRepository.ExisteAsync(request.AgenciaId))
            throw new NaoEncontradoException($"Agência {request.AgenciaId} não encontrada.");

        var numero = request.Numero.Trim();
        if (await _contaRepository.NumeroExisteAsync(numero))
            throw new ConflitoException($"Já existe uma conta com o número {numero}.");

        // toda conta nasce com saldo zerado e ativa
        var conta = new Conta
        {
            ClienteId = request.ClienteId,
            AgenciaId = request.AgenciaId,
            Numero = numero,
            Tipo = request.Tipo!.Value,
            Saldo = 0m,
            Ativa = true
        };

        _contaRepository.Adicionar(conta);
        await _contaRepository.SalvarAsync();

        return await ObterPorIdAsync(conta.Id);
    }

    public async Task<ContaResponse> EncerrarAsync(int id)
    {
        var conta = await _contaRepository.ObterPorIdAsync(id)
            ?? throw new NaoEncontradoException($"Conta {id} não encontrada.");

        if (!conta.Ativa)
            throw new RegraNegocioException("A conta já está encerrada.");

        if (conta.Saldo != 0)
            throw new RegraNegocioException("Só é possível encerrar uma conta com saldo zero.");

        if (await _emprestimoRepository.ContaPossuiEmprestimoEmAbertoAsync(id))
            throw new RegraNegocioException("A conta possui empréstimo aprovado em aberto.");

        if (await _cartaoRepository.ContaPossuiCartaoAtivoAsync(id))
            throw new RegraNegocioException("A conta possui cartão de crédito ativo vinculado.");

        conta.Ativa = false;
        await _contaRepository.SalvarAsync();

        return ContaResponse.De(conta);
    }
}

using BancoAula.Api.Dtos;
using BancoAula.Api.Exceptions;
using BancoAula.Api.Models.Entities;
using BancoAula.Api.Repositories.Interfaces;
using BancoAula.Api.Services.Interfaces;

namespace BancoAula.Api.Services;

public class ClienteService : IClienteService
{
    private readonly IClienteRepository _clienteRepository;

    public ClienteService(IClienteRepository clienteRepository)
    {
        _clienteRepository = clienteRepository;
    }

    public async Task<List<ClienteResponse>> ListarAsync()
    {
        var clientes = await _clienteRepository.ListarAsync();
        return clientes.Select(ClienteResponse.De).ToList();
    }

    public async Task<ClienteResponse> ObterPorIdAsync(int id)
    {
        var cliente = await BuscarClienteAsync(id);
        return ClienteResponse.De(cliente);
    }

    public async Task<ClienteResponse> CriarAsync(ClienteRequest request)
    {
        if (await _clienteRepository.CpfExisteAsync(request.Cpf))
            throw new ConflitoException("Já existe um cliente cadastrado com esse CPF.");

        var cliente = new Cliente();
        PreencherDados(cliente, request);

        _clienteRepository.Adicionar(cliente);
        await _clienteRepository.SalvarAsync();

        return ClienteResponse.De(cliente);
    }

    public async Task<ClienteResponse> AtualizarAsync(int id, ClienteRequest request)
    {
        var cliente = await BuscarClienteAsync(id);

        if (await _clienteRepository.CpfExisteAsync(request.Cpf, id))
            throw new ConflitoException("Já existe outro cliente cadastrado com esse CPF.");

        PreencherDados(cliente, request);
        await _clienteRepository.SalvarAsync();

        return ClienteResponse.De(cliente);
    }

    public async Task RemoverAsync(int id)
    {
        var cliente = await BuscarClienteAsync(id);

        if (await _clienteRepository.PossuiContasAsync(id))
            throw new ConflitoException("Não é possível remover o cliente porque ele possui contas vinculadas.");

        if (await _clienteRepository.PossuiEmprestimosAsync(id))
            throw new ConflitoException("Não é possível remover o cliente porque ele possui empréstimos.");

        _clienteRepository.Remover(cliente);
        await _clienteRepository.SalvarAsync();
    }

    private async Task<Cliente> BuscarClienteAsync(int id)
    {
        return await _clienteRepository.ObterPorIdAsync(id)
            ?? throw new NaoEncontradoException($"Cliente {id} não encontrado.");
    }

    private static void PreencherDados(Cliente cliente, ClienteRequest request)
    {
        cliente.Nome = request.Nome.Trim();
        cliente.Cpf = request.Cpf;
        cliente.Email = request.Email?.Trim();
        cliente.Cidade = request.Cidade?.Trim();
    }
}

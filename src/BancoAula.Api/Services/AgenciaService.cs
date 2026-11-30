using BancoAula.Api.Dtos;
using BancoAula.Api.Exceptions;
using BancoAula.Api.Models.Entities;
using BancoAula.Api.Repositories.Interfaces;
using BancoAula.Api.Services.Interfaces;

namespace BancoAula.Api.Services;

public class AgenciaService : IAgenciaService
{
    private readonly IAgenciaRepository _agenciaRepository;

    public AgenciaService(IAgenciaRepository agenciaRepository)
    {
        _agenciaRepository = agenciaRepository;
    }

    public async Task<List<AgenciaResponse>> ListarAsync()
    {
        var agencias = await _agenciaRepository.ListarAsync();
        return agencias.Select(AgenciaResponse.De).ToList();
    }

    public async Task<AgenciaResponse> ObterPorIdAsync(int id)
    {
        var agencia = await BuscarAgenciaAsync(id);
        return AgenciaResponse.De(agencia);
    }

    public async Task<AgenciaResponse> CriarAsync(AgenciaRequest request)
    {
        var agencia = new Agencia
        {
            Nome = request.Nome.Trim(),
            Cidade = request.Cidade.Trim()
        };

        _agenciaRepository.Adicionar(agencia);
        await _agenciaRepository.SalvarAsync();

        return AgenciaResponse.De(agencia);
    }

    public async Task<AgenciaResponse> AtualizarAsync(int id, AgenciaRequest request)
    {
        var agencia = await BuscarAgenciaAsync(id);

        agencia.Nome = request.Nome.Trim();
        agencia.Cidade = request.Cidade.Trim();
        await _agenciaRepository.SalvarAsync();

        return AgenciaResponse.De(agencia);
    }

    public async Task RemoverAsync(int id)
    {
        var agencia = await BuscarAgenciaAsync(id);

        if (await _agenciaRepository.PossuiContasAsync(id))
            throw new ConflitoException("Não é possível remover a agência porque ela possui contas vinculadas.");

        _agenciaRepository.Remover(agencia);
        await _agenciaRepository.SalvarAsync();
    }

    private async Task<Agencia> BuscarAgenciaAsync(int id)
    {
        return await _agenciaRepository.ObterPorIdAsync(id)
            ?? throw new NaoEncontradoException($"Agência {id} não encontrada.");
    }
}

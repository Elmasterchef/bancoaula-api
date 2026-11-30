using BancoAula.Api.Dtos;
using BancoAula.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BancoAula.Api.Controllers;

[ApiController]
[Route("api/agencias")]
[Produces("application/json")]
public class AgenciasController : ControllerBase
{
    private readonly IAgenciaService _agenciaService;

    public AgenciasController(IAgenciaService agenciaService)
    {
        _agenciaService = agenciaService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<AgenciaResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<AgenciaResponse>>> Listar()
    {
        return Ok(await _agenciaService.ListarAsync());
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(AgenciaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AgenciaResponse>> BuscarPorId(int id)
    {
        return Ok(await _agenciaService.ObterPorIdAsync(id));
    }

    [HttpPost]
    [ProducesResponseType(typeof(AgenciaResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AgenciaResponse>> Criar(AgenciaRequest request)
    {
        var agencia = await _agenciaService.CriarAsync(request);
        return CreatedAtAction(nameof(BuscarPorId), new { id = agencia.Id }, agencia);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(AgenciaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AgenciaResponse>> Atualizar(int id, AgenciaRequest request)
    {
        return Ok(await _agenciaService.AtualizarAsync(id, request));
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Remover(int id)
    {
        await _agenciaService.RemoverAsync(id);
        return NoContent();
    }
}

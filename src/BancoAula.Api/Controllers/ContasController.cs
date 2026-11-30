using BancoAula.Api.Dtos;
using BancoAula.Api.Models.Enums;
using BancoAula.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BancoAula.Api.Controllers;

[ApiController]
[Route("api/contas")]
[Produces("application/json")]
public class ContasController : ControllerBase
{
    private readonly IContaService _contaService;

    public ContasController(IContaService contaService)
    {
        _contaService = contaService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<ContaResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ContaResponse>>> Listar(
        [FromQuery] int? clienteId,
        [FromQuery] int? agenciaId,
        [FromQuery] TipoConta? tipo,
        [FromQuery] bool? ativa)
    {
        return Ok(await _contaService.ListarAsync(clienteId, agenciaId, tipo, ativa));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ContaDetalheResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ContaDetalheResponse>> BuscarPorId(int id)
    {
        return Ok(await _contaService.ObterPorIdAsync(id));
    }

    [HttpPost]
    [ProducesResponseType(typeof(ContaDetalheResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ContaDetalheResponse>> Abrir(AbrirContaRequest request)
    {
        var conta = await _contaService.AbrirAsync(request);
        return CreatedAtAction(nameof(BuscarPorId), new { id = conta.Id }, conta);
    }

    [HttpPatch("{id:int}/encerrar")]
    [ProducesResponseType(typeof(ContaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<ContaResponse>> Encerrar(int id)
    {
        return Ok(await _contaService.EncerrarAsync(id));
    }
}

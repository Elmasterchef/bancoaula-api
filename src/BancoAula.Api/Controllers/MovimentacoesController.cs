using BancoAula.Api.Dtos;
using BancoAula.Api.Models.Enums;
using BancoAula.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BancoAula.Api.Controllers;

// Depósitos e saques são sub-recursos de contas, por isso as rotas ficam em cada action
[ApiController]
[Produces("application/json")]
public class MovimentacoesController : ControllerBase
{
    private readonly IMovimentacaoService _movimentacaoService;

    public MovimentacoesController(IMovimentacaoService movimentacaoService)
    {
        _movimentacaoService = movimentacaoService;
    }

    [HttpPost("api/contas/{id:int}/depositos")]
    [ProducesResponseType(typeof(OperacaoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<OperacaoResponse>> Depositar(int id, ValorRequest request)
    {
        var resultado = await _movimentacaoService.DepositarAsync(id, request.Valor);
        return Created($"/api/contas/{id}/extrato", resultado);
    }

    [HttpPost("api/contas/{id:int}/saques")]
    [ProducesResponseType(typeof(OperacaoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<OperacaoResponse>> Sacar(int id, ValorRequest request)
    {
        var resultado = await _movimentacaoService.SacarAsync(id, request.Valor);
        return Created($"/api/contas/{id}/extrato", resultado);
    }

    [HttpPost("api/transferencias")]
    [ProducesResponseType(typeof(TransferenciaResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<TransferenciaResponse>> Transferir(TransferenciaRequest request)
    {
        var resultado = await _movimentacaoService.TransferirAsync(request);
        return Created($"/api/contas/{resultado.ContaOrigemId}/extrato", resultado);
    }

    [HttpGet("api/contas/{id:int}/extrato")]
    [ProducesResponseType(typeof(ExtratoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ExtratoResponse>> Extrato(
        int id,
        [FromQuery] DateTime? de,
        [FromQuery] DateTime? ate,
        [FromQuery] TipoTransacao? tipo)
    {
        return Ok(await _movimentacaoService.ObterExtratoAsync(id, de, ate, tipo));
    }
}

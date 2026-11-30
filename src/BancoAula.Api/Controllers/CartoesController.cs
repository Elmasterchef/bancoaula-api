using BancoAula.Api.Dtos;
using BancoAula.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BancoAula.Api.Controllers;

[ApiController]
[Route("api/cartoes")]
[Produces("application/json")]
public class CartoesController : ControllerBase
{
    private readonly ICartaoService _cartaoService;

    public CartoesController(ICartaoService cartaoService)
    {
        _cartaoService = cartaoService;
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(CartaoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CartaoResponse>> BuscarPorId(int id)
    {
        return Ok(await _cartaoService.ObterPorIdAsync(id));
    }

    [HttpPost]
    [ProducesResponseType(typeof(CartaoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<CartaoResponse>> Emitir(EmitirCartaoRequest request)
    {
        var cartao = await _cartaoService.EmitirAsync(request);
        return CreatedAtAction(nameof(BuscarPorId), new { id = cartao.Id }, cartao);
    }

    [HttpPost("{id:int}/compras")]
    [ProducesResponseType(typeof(RegistroCompraResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<RegistroCompraResponse>> RegistrarCompra(int id, CompraRequest request)
    {
        var resultado = await _cartaoService.RegistrarCompraAsync(id, request);
        return Created($"/api/cartoes/{id}/fatura", resultado);
    }

    [HttpGet("{id:int}/fatura")]
    [ProducesResponseType(typeof(FaturaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FaturaResponse>> Fatura(int id, [FromQuery] int mes, [FromQuery] int ano)
    {
        return Ok(await _cartaoService.ObterFaturaAsync(id, mes, ano));
    }

    [HttpPost("{id:int}/faturas/pagamento")]
    [ProducesResponseType(typeof(PagamentoFaturaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<PagamentoFaturaResponse>> PagarFatura(int id, PagarFaturaRequest request)
    {
        return Ok(await _cartaoService.PagarFaturaAsync(id, request));
    }

    [HttpPatch("{id:int}/bloquear")]
    [ProducesResponseType(typeof(CartaoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<CartaoResponse>> Bloquear(int id)
    {
        return Ok(await _cartaoService.BloquearAsync(id));
    }

    [HttpPatch("{id:int}/desbloquear")]
    [ProducesResponseType(typeof(CartaoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<CartaoResponse>> Desbloquear(int id)
    {
        return Ok(await _cartaoService.DesbloquearAsync(id));
    }
}

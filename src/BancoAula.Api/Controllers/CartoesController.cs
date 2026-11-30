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
}

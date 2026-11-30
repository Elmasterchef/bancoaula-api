using BancoAula.Api.Dtos;
using BancoAula.Api.Models.Enums;
using BancoAula.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BancoAula.Api.Controllers;

[ApiController]
[Route("api/emprestimos")]
[Produces("application/json")]
public class EmprestimosController : ControllerBase
{
    private readonly IEmprestimoService _emprestimoService;

    public EmprestimosController(IEmprestimoService emprestimoService)
    {
        _emprestimoService = emprestimoService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<EmprestimoResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<EmprestimoResponse>>> Listar(
        [FromQuery] int? clienteId,
        [FromQuery] StatusEmprestimo? status)
    {
        return Ok(await _emprestimoService.ListarAsync(clienteId, status));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(EmprestimoDetalheResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EmprestimoDetalheResponse>> BuscarPorId(int id)
    {
        return Ok(await _emprestimoService.ObterPorIdAsync(id));
    }

    // aprovado ou recusado, o empréstimo é gravado e retorna 201 (com MotivoRecusa quando recusado)
    [HttpPost]
    [ProducesResponseType(typeof(EmprestimoDetalheResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<EmprestimoDetalheResponse>> Solicitar(SolicitarEmprestimoRequest request)
    {
        var emprestimo = await _emprestimoService.SolicitarAsync(request);
        return CreatedAtAction(nameof(BuscarPorId), new { id = emprestimo.Id }, emprestimo);
    }

    [HttpPost("{id:int}/parcelas/{numero:int}/pagamento")]
    [ProducesResponseType(typeof(PagamentoParcelaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<PagamentoParcelaResponse>> PagarParcela(int id, int numero)
    {
        return Ok(await _emprestimoService.PagarParcelaAsync(id, numero));
    }
}

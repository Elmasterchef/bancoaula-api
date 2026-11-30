using BancoAula.Api.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.Api.Middlewares;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ApiException ex)
        {
            await EscreverErroAsync(context, ex.StatusCode, ex.Message);
        }
        catch (DbUpdateConcurrencyException)
        {
            await EscreverErroAsync(context, StatusCodes.Status409Conflict,
                "Os dados foram alterados por outra operação ao mesmo tempo. Tente novamente.");
        }
        catch (Exception ex)
        {
            // o detalhe fica só no log, o cliente da API não recebe stack trace
            _logger.LogError(ex, "Erro não tratado em {Metodo} {Caminho}", context.Request.Method, context.Request.Path);
            await EscreverErroAsync(context, StatusCodes.Status500InternalServerError,
                "Ocorreu um erro inesperado. Tente novamente mais tarde.");
        }
    }

    private static Task EscreverErroAsync(HttpContext context, int statusCode, string detalhe)
    {
        var problema = new ProblemDetails
        {
            Status = statusCode,
            Title = ObterTitulo(statusCode),
            Detail = detalhe,
            Instance = context.Request.Path
        };

        context.Response.StatusCode = statusCode;
        return context.Response.WriteAsJsonAsync(problema, options: null, contentType: "application/problem+json");
    }

    private static string ObterTitulo(int statusCode)
    {
        return statusCode switch
        {
            StatusCodes.Status400BadRequest => "Requisição inválida",
            StatusCodes.Status404NotFound => "Recurso não encontrado",
            StatusCodes.Status409Conflict => "Conflito",
            StatusCodes.Status422UnprocessableEntity => "Regra de negócio não atendida",
            _ => "Erro interno no servidor"
        };
    }
}

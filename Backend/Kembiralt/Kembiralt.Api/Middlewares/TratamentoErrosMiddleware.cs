using Kembiralt.Application.Exceptions;
using System.Text.Json;

namespace Kembiralt.Api.Middlewares;

public class TratamentoErrosMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<TratamentoErrosMiddleware> _logger;

    public TratamentoErrosMiddleware(RequestDelegate next,
        ILogger<TratamentoErrosMiddleware> logger)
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
        catch (Exception ex)
        {
            var (status, mensagem) = ex switch
            {
                ValidacaoException => (StatusCodes.Status400BadRequest, ex.Message),
                NaoEncontradoException => (StatusCodes.Status404NotFound, ex.Message),
                ConflitoException => (StatusCodes.Status409Conflict, ex.Message),
                _ => (StatusCodes.Status500InternalServerError, "Erro interno inesperado.")
            };

            if (status == StatusCodes.Status500InternalServerError)
                _logger.LogError(ex, "Erro não tratado em {Path}", context.Request.Path);

            context.Response.StatusCode = status;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(
                JsonSerializer.Serialize(new { erro = mensagem }));
        }
    }
}

using Microsoft.AspNetCore.Http;

namespace Api.Middleware;

/// <summary>
/// Middleware que detecta rotas de execução de pesquisa (anônimas) e marca no contexto
/// para que o TenantContext não aplique filtros de tenant.
/// </summary>
public class SurveyExecutionBypassMiddleware
{
    private readonly RequestDelegate _next;
    private const string SurveyExecutionMarker = "x-survey-execution";

    public SurveyExecutionBypassMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value ?? string.Empty;

        // Detecta rotas de execução de pesquisa (anônimas)
        if (path.Contains("/api/pesquisas/contrato/") ||
            path.Contains("/api/pesquisas/iniciar") ||
            path.Contains("/api/pesquisas/responder") ||
            path.Contains("/api/pesquisas/finalizar"))
        {
            // Marca que é uma execução de pesquisa para bypass de tenant filters
            context.Items[SurveyExecutionMarker] = true;
            context.Response.Headers.Add("X-Survey-Execution", "true");
        }

        await _next(context);
    }

    /// <summary>
    /// Helper para verificar se a requisição é de execução de pesquisa
    /// </summary>
    public static bool IsSurveyExecution(HttpContext context)
    {
        return context?.Items?.ContainsKey(SurveyExecutionMarker) == true;
    }
}

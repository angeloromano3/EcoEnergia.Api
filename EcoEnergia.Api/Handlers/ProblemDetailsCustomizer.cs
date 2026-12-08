using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;

namespace EcoEnergia.Api.Handlers
{
    // Deixa TODA resposta de erro (400, 401, 403, 404, 500...) no mesmo formato ProblemDetails,
    // com título em português e o traceId pra rastrear o erro no log.
    public static class ProblemDetailsCustomizer
    {
        private static readonly Dictionary<int, string> Titulos = new()
        {
            [400] = "Requisição inválida.",
            [401] = "Não autenticado. Informe um token válido.",
            [403] = "Acesso negado.",
            [404] = "Recurso não encontrado.",
            [405] = "Método não permitido.",
            [409] = "Conflito.",
            [415] = "Tipo de conteúdo não suportado.",
            [500] = "Erro interno do servidor."
        };

        public static void Customizar(ProblemDetailsContext contexto)
        {
            var problema = contexto.ProblemDetails;
            var status = problema.Status ?? contexto.HttpContext.Response.StatusCode;
            problema.Status = status;

            if (problema is ValidationProblemDetails)
            {
                // 400 de validação (DataAnnotations / JSON inválido): lista de erros por campo
                problema.Title = "Um ou mais erros de validação ocorreram.";
            }
            else if (Titulos.TryGetValue(status, out var titulo) &&
                     (string.IsNullOrEmpty(problema.Title) ||
                      problema.Title == ReasonPhrases.GetReasonPhrase(status)))
            {
                // Só troca o título padrão em inglês ("Not Found"); títulos escritos pela
                // gente (ex.: "Consumo não encontrado.") são mantidos.
                problema.Title = titulo;
            }

            problema.Extensions["traceId"] =
                Activity.Current?.Id ?? contexto.HttpContext.TraceIdentifier;
        }
    }
}

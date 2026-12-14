using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace Finanzauto.Plaza.API.Filters
{
    // Acciones cuyo body no puede quedar en los logs (ej. denuncias de la línea ética)
    [AttributeUsage(AttributeTargets.Method)]
    public sealed class SensitiveBodyAttribute : Attribute;

    // Registra un Warning con el body cuando la acción devuelve >=400 o lanza; Order mínimo para ver también los 400 de [ApiController]
    public sealed class LogActionFilter : IAsyncActionFilter, IOrderedFilter
    {
        private const string Template =
            "Unsuccessfull operation: Method: {@Method}, Endpoint: {@Endpoint}, Status Code: {@StatusCode}, Response: {@Response}, Body: {@Body}";

        private readonly ILogger<LogActionFilter> _logger;

        public LogActionFilter(ILogger<LogActionFilter> logger) => _logger = logger;

        public int Order => int.MinValue;

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var executed = await next();
            var request = context.HttpContext.Request;
            var arguments = context.ActionDescriptor.EndpointMetadata.OfType<SensitiveBodyAttribute>().Any()
                ? []
                : GetArguments(context.ActionArguments.Values);

            if (executed.Exception is not null && !executed.ExceptionHandled)
            {
                _logger.LogWarning(executed.Exception, Template, request.Method, request.GetDisplayUrl(), 500, null,
                    arguments);
                return;
            }

            if (executed.Result is IStatusCodeActionResult { StatusCode: >= 400 } result)
            {
                _logger.LogWarning(Template, request.Method, request.GetDisplayUrl(), result.StatusCode,
                    (executed.Result as ObjectResult)?.Value,
                    arguments);
            }
        }

        // Excluye archivos/streams (pesados o sensibles)
        private static List<object?> GetArguments(IEnumerable<object?> arguments) =>
            arguments.Where(arg =>
            arg is not null and not IFormFile
            and not IFormFileCollection
            and not Stream
            and not CancellationToken
            ).ToList();
    }
}

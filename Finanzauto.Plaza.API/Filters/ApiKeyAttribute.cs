using System.Security.Cryptography;
using System.Text;

using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Configurations.Queries.GetConfigurationByKey;

using MediatR;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Finanzauto.Plaza.API.Filters
{
    // Exige el header "apiKey" igual a la configuración "ApiKey"
    public sealed class ApiKeyAttribute : TypeFilterAttribute
    {
        public ApiKeyAttribute() : base(typeof(ApiKeyFilter)) { }
    }

    public sealed class ApiKeyFilter : IAsyncActionFilter
    {
        private readonly IMediator _mediator;

        public ApiKeyFilter(IMediator mediator) => _mediator = mediator;

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // ponytail: sin cache, IMemoryCache si la consulta pesa
            var config = await _mediator.Send(new GetConfigurationByKeyQuery("ApiKey"));
            var received = context.HttpContext.Request.Headers["apiKey"].ToString();

            if (!CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(config.Value), Encoding.UTF8.GetBytes(received)))
                throw new BadRequestException("La apikey no es válida.");

            await next();
        }
    }
}

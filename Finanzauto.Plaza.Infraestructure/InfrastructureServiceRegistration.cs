using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Contracts.Services;
using Finanzauto.Plaza.Domain.Alfresco;
using Finanzauto.Plaza.Infrastructure.Persistence;
using Finanzauto.Plaza.Infrastructure.Repositories;
using Finanzauto.Plaza.Infrastructure.Services;
using Finanzauto.Plaza.Infrastructure.Services.Alfresco;
using Finanzauto.Plaza.Infrastructure.Services.ExternalApis;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Polly;
using Polly.Extensions.Http;
using Refit;
using System.Net;
using System.Net.Http.Headers;
using System.Text;

namespace Finanzauto.Plaza.Infrastructure
{
    public static class InfrastructureServiceRegistration
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<PlazaDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("ConnectionString")));

            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

            services.AddTransient<ICreditSimulatorService, CreditSimulatorService>();
            services.AddTransient<ICreditSimulatorAdapter, CreditSimulatorAdapter>();

            // Sin reintentos (no duplicar denuncias) y sin redirecciones (reenviarían la x-api-key a otro destino)
            services.AddHttpClient<ExternalApiProxy>(client => client.Timeout = TimeSpan.FromSeconds(30))
                .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false });

            #region Alfresco

            // Sin ValidateOnStart: si falta la configuración solo fallan los endpoints de Alfresco, no el arranque.
            services.AddOptions<AlfrescoSettings>().BindConfiguration(nameof(AlfrescoSettings))
                .ValidateDataAnnotations();

            services.AddRefitClient<IAlfrescoClient>(new RefitSettings
            {
                ContentSerializer = new SystemTextJsonContentSerializer()
            })
            .ConfigureHttpClient((sp, client) =>
            {
                var settings = sp.GetRequiredService<IOptions<AlfrescoSettings>>().Value;
                client.BaseAddress = new Uri(settings.Url.TrimEnd('/'));
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
                    "Basic",
                    Convert.ToBase64String(Encoding.ASCII.GetBytes($"{settings.Username}:{settings.Password}")));
                client.Timeout = TimeSpan.FromSeconds(settings.TimeOutInSeconds ?? 60);
            })
            .AddPolicyHandler(GetResiliencePolicy(
                retryAttempts: 1,
                HttpStatusCode.BadGateway, HttpStatusCode.InternalServerError));

            services.AddScoped<IAlfrescoService, AlfrescoService>();

            #endregion

            return services;
        }

        private static IAsyncPolicy<HttpResponseMessage> GetResiliencePolicy(int retryAttempts, params HttpStatusCode[] statusCodes)
        {
            var policyBuilder = HttpPolicyExtensions.HandleTransientHttpError();

            foreach (var statusCode in statusCodes)
            {
                policyBuilder = policyBuilder.OrResult(response => response.StatusCode == statusCode);
            }

            return policyBuilder.WaitAndRetryAsync(
                retryAttempts,
                retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));
        }
    }
}
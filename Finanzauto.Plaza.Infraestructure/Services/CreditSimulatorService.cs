using Finanzauto.Helpers.Rest;
using Finanzauto.Plaza.Application.Contracts.Services;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Models.Services.CreditSimulator;
using Finanzauto.Plaza.Application.Models.Services.CreditSimulator.Request;
using Finanzauto.Plaza.Application.Models.Services.CreditSimulator.Response;
using Finanzauto.Plaza.Domain;
using Finanzauto.Utils.Serialization.Json.Extensions;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Data.SqlTypes;
using System.Runtime;
using System.Security.AccessControl;
using System.Text.RegularExpressions;
using System.Xml.Serialization;

namespace Finanzauto.Plaza.Infrastructure.Services
{
    public class CreditSimulatorService : ICreditSimulatorService
    {
        private readonly CreditSimulatorSettings _settings;

        public CreditSimulatorService(IOptions<CreditSimulatorSettings> settings)
        {
            _settings = settings.Value;
        }

        public async Task<CreditSimulationResponse> GetAmortizationPlan(CreditSimulatorRequest request)
        {
            var jsonData = JsonConvert.SerializeObject(request);

            var requestConfiguration = new RestConfigurationBuilder(HttpMethod.Post)
                .WithUrl(_settings.BaseUrl, "PlanAmortizacion")
                .WithJsonBody(jsonData)
                .Build();
            var response = await RestHelper.MakeRequest(requestConfiguration);
            var responseContent = await response.Content.ReadAsStringAsync();

            responseContent = System.Text.RegularExpressions.Regex.Unescape(responseContent);
            responseContent = responseContent.Trim('\"');

            var serializer = new XmlSerializer(typeof(CreditSimulationResponse));
            using var reader = new StringReader(responseContent);
            var x = (CreditSimulationResponse)serializer.Deserialize(reader);
            return x;

            //if (!response.IsSuccessStatusCode)
            //    throw new BadRequestException("An error occurred during the call to the masiv service");
            //return responseContent.FromJson<MasivEmailResponse>();
        }

        public async Task<IReadOnlyList<RatesResponse>> GetRates(RatesRequest request)
        {
            var jsonData = JsonConvert.SerializeObject(request);

            var requestConfiguration = new RestConfigurationBuilder(HttpMethod.Post)
                .WithUrl(_settings.BaseUrl, "GetListRates")
                .WithJsonBody(jsonData)
                .Build();
            var response = await RestHelper.MakeRequest(requestConfiguration);
            var responseContent = await response.Content.ReadAsStringAsync();
            return responseContent.FromJson<IReadOnlyList<RatesResponse>>();
        }
    }
}

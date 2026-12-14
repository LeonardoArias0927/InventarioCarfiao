using Finanzauto.Plaza.API.Controllers;
using Finanzauto.Plaza.Application.Features.Configurations.Queries.GetConfigurationByKey;
using Finanzauto.Plaza.Application.Features.Shared.VMs;

using MediatR;

using Microsoft.AspNetCore.Mvc;

using NSubstitute;

using NUnit.Framework;

namespace Finanzauto.Plaza.Test.Test
{
    public class ConfigurationSecretsTests
    {
        private static async Task<ActionResult<ConfigurationVM>> Get(string storedKey)
        {
            var mediator = Substitute.For<IMediator>();
            mediator.Send(Arg.Any<GetConfigurationByKeyQuery>(), Arg.Any<CancellationToken>())
                .Returns(new ConfigurationVM { Key = storedKey, Value = "v" });

            return await new ConfigurationController(mediator).GetConfigurationByKey(storedKey);
        }

        [TestCase("ExternalApis:EthicsHotline:ApiKey")]
        [TestCase("externalapis:MasterServices:ApiKey")]
        public async Task External_api_keys_are_never_returned(string key)
        {
            var result = await Get(key);

            Assert.That(result.Result, Is.InstanceOf<NotFoundResult>());
            Assert.That(result.Value, Is.Null);
        }

        [NUnit.Framework.Test]
        public async Task Other_keys_are_still_returned()
        {
            Assert.That((await Get("routeImageVehicle")).Value!.Value, Is.EqualTo("v"));
        }
    }
}

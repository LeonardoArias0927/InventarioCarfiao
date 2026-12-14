using System.Net;

using Finanzauto.Plaza.Infrastructure.Services.ExternalApis;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;

using NUnit.Framework;

namespace Finanzauto.Plaza.Test.Test
{
    public class ExternalApiProxyTests
    {
        private sealed class FakeHandler(HttpStatusCode status) : HttpMessageHandler
        {
            public HttpRequestMessage? Request { get; private set; }

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                Request = request;
                return Task.FromResult(new HttpResponseMessage(status) { Content = new StringContent("upstream-body") });
            }
        }

        private static ExternalApiProxy CreateProxy(FakeHandler handler, string? apiKey = " secret ")
        {
            var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ExternalApis:MasterServices:BaseUrl"] = "https://upstream.test/api/v1/",
                ["ExternalApis:MasterServices:ApiKey"] = apiKey
            }).Build();

            return new ExternalApiProxy(new HttpClient(handler), configuration, NullLogger<ExternalApiProxy>.Instance);
        }

        private static Task<ExternalApiResponse> Get(ExternalApiProxy proxy, params string[] segments) =>
            proxy.SendAsync(ExternalApiProxy.MasterServices, HttpMethod.Get, segments);

        [NUnit.Framework.Test]
        public async Task Forwards_url_query_and_api_key()
        {
            var handler = new FakeHandler(HttpStatusCode.OK);

            var response = await CreateProxy(handler).SendAsync(ExternalApiProxy.MasterServices, HttpMethod.Get,
                ["VehicleType", "a b/c"], new() { ["brandId"] = "1&x=2", ["skip"] = null });

            Assert.That(handler.Request!.RequestUri!.AbsoluteUri,
                Is.EqualTo("https://upstream.test/api/v1/VehicleType/a%20b%2Fc?brandId=1%26x%3D2"));
            Assert.That(handler.Request.Headers.GetValues("x-api-key"), Is.EqualTo(new[] { "secret" }));
            Assert.That(response.StatusCode, Is.EqualTo(200));
            Assert.That(response.Body, Is.EqualTo("upstream-body"));
        }

        [TestCase(HttpStatusCode.BadRequest, 400)]
        [TestCase(HttpStatusCode.NotFound, 404)]
        [TestCase(HttpStatusCode.Unauthorized, 502)]
        [TestCase(HttpStatusCode.Forbidden, 502)]
        [TestCase(HttpStatusCode.Redirect, 502)]
        [TestCase(HttpStatusCode.InternalServerError, 502)]
        public async Task Maps_upstream_status(HttpStatusCode upstream, int expected)
        {
            var response = await Get(CreateProxy(new FakeHandler(upstream)), "Department");

            Assert.That(response.StatusCode, Is.EqualTo(expected));
            if (expected == 502) Assert.That(response.Body, Does.Not.Contain("upstream-body"));
        }

        [NUnit.Framework.Test]
        public async Task Missing_configuration_returns_503_without_calling_upstream()
        {
            var handler = new FakeHandler(HttpStatusCode.OK);

            var response = await Get(CreateProxy(handler, apiKey: null), "Department");

            Assert.That(response.StatusCode, Is.EqualTo(503));
            Assert.That(handler.Request, Is.Null);
        }

        [TestCase("..")]
        [TestCase(".")]
        [TestCase("")]
        public async Task Rejects_path_traversal_segments(string segment)
        {
            var handler = new FakeHandler(HttpStatusCode.OK);

            var response = await Get(CreateProxy(handler), "VehicleModel", segment);

            Assert.That(response.StatusCode, Is.EqualTo(400));
            Assert.That(handler.Request, Is.Null);
        }
    }
}

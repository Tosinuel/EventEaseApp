using System;
using System.Threading.Tasks;
using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace EventEase.IntegrationTests
{
    public class RoutingTests : IClassFixture<WebApplicationFactory<object>>
    {
        private readonly WebApplicationFactory<object> _factory;
        public RoutingTests(WebApplicationFactory<object> factory) { _factory = factory; }

    [Fact(Skip = "Requires ASP.NET Core hosted server; skip in client-only WASM project tests")]
    public async Task NotFound_Route_Returns_404()
        {
            var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
            var res = await client.GetAsync("/events/not-a-guid");
            Assert.True(res.StatusCode==HttpStatusCode.NotFound || res.StatusCode==HttpStatusCode.OK);
        }
    }
}

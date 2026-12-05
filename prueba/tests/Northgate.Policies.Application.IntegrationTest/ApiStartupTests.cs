using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Northgate.Policies.Application.IntegrationTest;

[TestClass]
public sealed class ApiStartupTests
{
    [TestMethod]
    public async Task SwaggerDocument_IsServed_InDevelopment()
    {
        await using var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(b => b.UseEnvironment("Development"));
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/swagger/v1/swagger.json");

        Assert.AreEqual(System.Net.HttpStatusCode.OK, response.StatusCode);
    }
}

using System.Net;

using Microsoft.AspNetCore.Mvc.Testing;

namespace SpendingTracker.IntegrationTests;

[TestClass]
public sealed class HealthEndpointTests
{
    // One in-memory test server shared by every test in this class.
    private static WebApplicationFactory<Program> s_factory = null!;

    [ClassInitialize]
    public static void ClassInitialize(TestContext _) => s_factory = new WebApplicationFactory<Program>();

    [ClassCleanup]
    public static void ClassCleanup() => s_factory.Dispose();

    [TestMethod]
    public async Task Health_ReturnsOk()
    {
        using var client = s_factory.CreateClient();

        using var response = await client.GetAsync(new Uri("/health", UriKind.Relative));

        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
    }
}

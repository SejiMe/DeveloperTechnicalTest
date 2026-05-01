using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Net;

namespace tests;

public class CoffeeBrewerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public CoffeeBrewerTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetCoffee_Returns_503_every5thCall()
    {
        using var client = CreateClient();

        await client.GetAsync("brew-coffee");
        await client.GetAsync("brew-coffee");
        await client.GetAsync("brew-coffee");
        await client.GetAsync("brew-coffee");

        var fifthResponse = await client.GetAsync("brew-coffee");

        Assert.Equal(HttpStatusCode.ServiceUnavailable, fifthResponse.StatusCode);
    }

    [Fact]
    public async Task GetCoffee_Returns_200()
    {
        using var client = CreateClient();

        var response = await client.GetAsync("brew-coffee");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetCoffee_Returns_418_onAprilFoolsDay()
    {
        using var client = CreateClient(new FixedTimeProvider(new DateTimeOffset(2026, 4, 1, 12, 0, 0, TimeSpan.Zero)));

        var response = await client.GetAsync("brew-coffee");

        Assert.Equal((HttpStatusCode)418, response.StatusCode);
    }

    private HttpClient CreateClient(TimeProvider? timeProvider = null)
    {
        return _factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureTestServices(services =>
            {
                if (timeProvider is not null)
                {
                    services.RemoveAll<TimeProvider>();
                    services.AddSingleton(timeProvider);
                }
            });
        }).CreateClient();
    }

    private sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }
}

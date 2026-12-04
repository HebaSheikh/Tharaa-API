using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

public class ApiSmokeTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public ApiSmokeTests(WebApplicationFactory<Program> factory)
    {
        // In-memory SQLite per factory, demo seed on, no real JWT secret needed for anonymous GETs.
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.UseSetting("Database:Provider", "Sqlite");
            builder.UseSetting("Database:ConnectionString", $"Data Source={Guid.NewGuid():N}.db");
            builder.UseSetting("Database:Migrate", "true");
            builder.UseSetting("Seed:Enabled", "true");
            builder.UseSetting("Jwt:Secret", "test-only-secret-0123456789-0123456789");
            builder.UseSetting("Jwt:Issuer", "Tharaa.Tests");
            builder.UseSetting("Jwt:Audience", "Tharaa.Tests");
        });
    }

    [Fact]
    public async Task Products_returns_the_seeded_demo_data()
    {
        var client = _factory.CreateClient();
        var products = await client.GetFromJsonAsync<List<Tharaa.Application.DTOs.ProductDto>>("/api/products");
        Assert.NotNull(products);
        Assert.True(products!.Count >= 3);
        Assert.Contains(products, p => p.Name == "Wireless Mouse");
    }

    [Fact]
    public async Task Register_then_login_over_http()
    {
        var client = _factory.CreateClient();
        var email = $"u{Guid.NewGuid():N}@test.dev";
        var register = await client.PostAsJsonAsync("/api/auth/register", new { username = "sara", email, password = "Passw0rd!" });
        Assert.Equal(HttpStatusCode.OK, register.StatusCode);
        var login = await client.PostAsJsonAsync("/api/auth/login", new { email, password = "Passw0rd!" });
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
    }
}

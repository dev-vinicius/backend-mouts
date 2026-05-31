using Ambev.DeveloperEvaluation.Functional.Support;
using FluentAssertions;
using System.Net;
using Xunit;
using static Ambev.DeveloperEvaluation.Functional.Support.HttpTestExtensions;

namespace Ambev.DeveloperEvaluation.Functional;

public class ApiFunctionalTests : IClassFixture<FunctionalTestWebApplicationFactory>
{
    private readonly FunctionalTestWebApplicationFactory _factory;

    public ApiFunctionalTests(FunctionalTestWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact(DisplayName = "Given valid user request when creating and authenticating then returns JWT token")]
    public async Task CreateUserAndAuthenticate_ReturnsToken()
    {
        var client = _factory.CreateClient();
        var credentials = CreateCredentials("admin", "Admin");

        var createResponse = await client.PostAsync("/api/users", Json(CreateUserRequest(credentials)));
        var authResponse = await client.PostAsync("/api/auth", Json(credentials));

        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        authResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        using var authJson = await authResponse.ReadJsonAsync();
        authJson.RootElement.FindString("token").Should().NotBeNullOrWhiteSpace();
    }

    [Fact(DisplayName = "Given missing token when listing sales then returns unauthorized")]
    public async Task GetSales_WithoutToken_ReturnsUnauthorized()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/sales");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact(DisplayName = "Given authenticated user when creating and listing sales then returns paged data")]
    public async Task CreateAndListSales_WithToken_ReturnsPagedData()
    {
        var client = _factory.CreateClient();
        client.UseBearerToken(TestAuthenticationHandler.ManagerToken);

        var createResponse = await client.PostAsync("/api/sales", Json(CreateSaleRequest("SALE-FUNCTIONAL")));
        var listResponse = await client.GetAsync("/api/sales?pageNumber=1&pageSize=10&saleNumber=SALE-FUNCTIONAL");

        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        listResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        using var json = await listResponse.ReadJsonAsync();
        json.RootElement.GetPropertyIgnoreCase("success").GetBoolean().Should().BeTrue();
        json.RootElement.FindInt32("totalCount").Should().BeGreaterThan(0);
    }

    [Fact(DisplayName = "Given customer token when cancelling sale then returns success")]
    public async Task CancelSale_WithCustomerToken_ReturnsSuccess()
    {
        var client = _factory.CreateClient();
        client.UseBearerToken(TestAuthenticationHandler.CustomerToken);
        var saleId = await CreateSaleAndGetIdAsync(client, "SALE-CUST");

        var response = await client.PatchAsync($"/api/sales/{saleId}/cancel", null);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        using var json = await response.ReadJsonAsync();
        json.RootElement.GetPropertyIgnoreCase("success").GetBoolean().Should().BeTrue();
    }

    [Fact(DisplayName = "Given manager token when cancelling sale then returns success")]
    public async Task CancelSale_WithManagerToken_ReturnsSuccess()
    {
        var client = _factory.CreateClient();
        client.UseBearerToken(TestAuthenticationHandler.ManagerToken);
        var saleId = await CreateSaleAndGetIdAsync(client, "SALE-MGR");

        var response = await client.PatchAsync($"/api/sales/{saleId}/cancel", null);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        using var json = await response.ReadJsonAsync();
        json.RootElement.GetPropertyIgnoreCase("success").GetBoolean().Should().BeTrue();
    }

    private sealed record TestCredentials(string Email, string Password, string Role);

    private static TestCredentials CreateCredentials(string prefix, string role)
    {
        var suffix = Guid.NewGuid().ToString("N");
        return new TestCredentials($"{prefix}.{suffix}@functional.test", "Password@123", role);
    }

    private static object CreateUserRequest(TestCredentials credentials)
    {
        return new
        {
            Username = $"Functional {credentials.Role} User",
            Password = credentials.Password,
            Phone = "+5511999999999",
            Email = credentials.Email,
            Status = "Active",
            Role = credentials.Role
        };
    }

    private static object CreateSaleRequest(string prefix)
    {
        return new
        {
            SaleNumber = $"{prefix}-{Guid.NewGuid():N}",
            SaleDate = DateTime.UtcNow,
            CustomerId = Guid.NewGuid(),
            CustomerName = "Functional Customer",
            BranchId = Guid.NewGuid(),
            BranchName = "Functional Branch",
            Items = new[]
            {
                new
                {
                    ProductId = Guid.NewGuid(),
                    ProductName = "Functional Product",
                    Quantity = 4,
                    UnitPrice = 10m
                }
            }
        };
    }

    private static async Task<string> CreateUserAndGetTokenAsync(HttpClient client, string prefix, string role)
    {
        var credentials = CreateCredentials(prefix, role);
        var createResponse = await client.PostAsync("/api/users", Json(CreateUserRequest(credentials)));
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var authResponse = await client.PostAsync("/api/auth", Json(credentials));
        authResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        using var json = await authResponse.ReadJsonAsync();
        return json.RootElement.FindString("token");
    }

    private static async Task<Guid> CreateSaleAndGetIdAsync(HttpClient client, string prefix)
    {
        var createResponse = await client.PostAsync("/api/sales", Json(CreateSaleRequest(prefix)));
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        using var json = await createResponse.ReadJsonAsync();
        return json.RootElement.FindGuid("id");
    }
}

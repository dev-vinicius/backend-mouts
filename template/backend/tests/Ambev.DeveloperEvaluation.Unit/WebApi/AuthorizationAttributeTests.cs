using Ambev.DeveloperEvaluation.WebApi.Features.Auth;
using Ambev.DeveloperEvaluation.WebApi.Features.Sales;
using Ambev.DeveloperEvaluation.WebApi.Features.Users;
using FluentAssertions;
using Microsoft.AspNetCore.Authorization;
using System.Reflection;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.WebApi;

public class AuthorizationAttributeTests
{
    [Fact(DisplayName = "Given users controller then only create user allows anonymous access")]
    public void UsersController_AuthorizationRules_AreConfigured()
    {
        typeof(UsersController).Should().BeDecoratedWith<AuthorizeAttribute>();
        typeof(UsersController).GetMethod(nameof(UsersController.CreateUser))
            .Should().BeDecoratedWith<AllowAnonymousAttribute>();
        typeof(UsersController).GetMethod(nameof(UsersController.GetUser))
            .Should().NotBeDecoratedWith<AllowAnonymousAttribute>();
        typeof(UsersController).GetMethod(nameof(UsersController.DeleteUser))
            .Should().NotBeDecoratedWith<AllowAnonymousAttribute>();
    }

    [Fact(DisplayName = "Given auth controller then authentication allows anonymous access")]
    public void AuthController_AuthorizationRules_AreConfigured()
    {
        typeof(AuthController).Should().BeDecoratedWith<AllowAnonymousAttribute>();
    }

    [Fact(DisplayName = "Given sales controller then all routes require authenticated users")]
    public void SalesController_RequiresAuthentication()
    {
        typeof(SalesController).Should().BeDecoratedWith<AuthorizeAttribute>();
    }

    [Fact(DisplayName = "Given delete sale action then only admin or manager roles are allowed")]
    public void DeleteSaleAction_RequiresAdminOrManagerRole()
    {
        var attribute = typeof(SalesController)
            .GetMethod(nameof(SalesController.DeleteSale))
            ?.GetCustomAttribute<AuthorizeAttribute>();

        attribute.Should().NotBeNull();
        attribute!.Roles.Should().Be("Admin,Manager");
    }

    [Theory(DisplayName = "Given cancellation action then controller authentication is enough")]
    [InlineData(nameof(SalesController.CancelSale))]
    [InlineData(nameof(SalesController.CancelSaleItem))]
    public void SalesCancellationActions_DoNotRequireRoleSpecificAuthorization(string actionName)
    {
        var attribute = typeof(SalesController)
            .GetMethod(actionName)
            ?.GetCustomAttribute<AuthorizeAttribute>();

        attribute.Should().BeNull();
    }
}

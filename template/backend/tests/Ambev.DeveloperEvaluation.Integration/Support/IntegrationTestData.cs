using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;

namespace Ambev.DeveloperEvaluation.Integration.Support;

public static class IntegrationTestData
{
    public static User CreateUser(string prefix)
    {
        var suffix = Guid.NewGuid().ToString("N");
        return new User
        {
            Id = Guid.NewGuid(),
            Username = $"{prefix}-{suffix}",
            Email = $"{prefix}.{suffix}@integration.test",
            Phone = "+5511999999999",
            Password = "Password@123",
            Role = UserRole.Admin,
            Status = UserStatus.Active
        };
    }

    public static Sale CreateSale(string prefix)
    {
        var sale = new Sale(
            $"{prefix}-{Guid.NewGuid():N}",
            DateTime.UtcNow,
            Guid.NewGuid(),
            "Integration Customer",
            Guid.NewGuid(),
            "Integration Branch");

        sale.AddItem(Guid.NewGuid(), "Integration Product", 4, 10);
        return sale;
    }
}

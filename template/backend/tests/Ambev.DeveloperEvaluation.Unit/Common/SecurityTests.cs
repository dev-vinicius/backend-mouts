using Ambev.DeveloperEvaluation.Common.Security;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Common;

public class SecurityTests
{
    [Fact(DisplayName = "Given password when hashing then verifies only matching password")]
    public void BCryptPasswordHasher_HashesAndVerifiesPassword()
    {
        var hasher = new BCryptPasswordHasher();

        var hash = hasher.HashPassword("Password@123");

        hash.Should().NotBe("Password@123");
        hasher.VerifyPassword("Password@123", hash).Should().BeTrue();
        hasher.VerifyPassword("Wrong@123", hash).Should().BeFalse();
    }

    [Fact(DisplayName = "Given user when generating jwt then token contains identity claims")]
    public void JwtTokenGenerator_GeneratesTokenWithExpectedClaims()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:SecretKey"] = "this-is-a-test-secret-key-with-enough-size"
            })
            .Build();
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "Test User",
            Role = UserRole.Admin
        };

        var token = new JwtTokenGenerator(configuration).GenerateToken(user);

        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
        jwt.Claims.Should().Contain(c => c.Type == "nameid" && c.Value == user.Id.ToString());
        jwt.Claims.Should().Contain(c => c.Type == "unique_name" && c.Value == user.Username);
        jwt.Claims.Should().Contain(c => c.Type == "role" && c.Value == user.Role.ToString());
        jwt.ValidTo.Should().BeAfter(DateTime.UtcNow.AddHours(7));
    }
}

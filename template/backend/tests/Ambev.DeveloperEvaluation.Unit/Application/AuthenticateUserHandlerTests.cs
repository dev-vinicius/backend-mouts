using Ambev.DeveloperEvaluation.Application.Auth.AuthenticateUser;
using Ambev.DeveloperEvaluation.Common.Security;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application;

public class AuthenticateUserHandlerTests
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly AuthenticateUserHandler _handler;

    public AuthenticateUserHandlerTests()
    {
        _userRepository = Substitute.For<IUserRepository>();
        _passwordHasher = Substitute.For<IPasswordHasher>();
        _jwtTokenGenerator = Substitute.For<IJwtTokenGenerator>();
        _handler = new AuthenticateUserHandler(_userRepository, _passwordHasher, _jwtTokenGenerator);
    }

    [Fact(DisplayName = "Given valid credentials when authenticating then returns token")]
    public async Task Handle_ValidCredentials_ReturnsToken()
    {
        var user = CreateActiveUser();
        var command = new AuthenticateUserCommand { Email = user.Email, Password = "plain-password" };

        _userRepository.GetByEmailAsync(command.Email, Arg.Any<CancellationToken>()).Returns(user);
        _passwordHasher.VerifyPassword(command.Password, user.Password).Returns(true);
        _jwtTokenGenerator.GenerateToken(user).Returns("jwt-token");

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Token.Should().Be("jwt-token");
        result.Email.Should().Be(user.Email);
        result.Name.Should().Be(user.Username);
        result.Role.Should().Be(user.Role.ToString());
    }

    [Fact(DisplayName = "Given invalid password when authenticating then throws unauthorized")]
    public async Task Handle_InvalidPassword_ThrowsUnauthorized()
    {
        var user = CreateActiveUser();
        var command = new AuthenticateUserCommand { Email = user.Email, Password = "wrong-password" };

        _userRepository.GetByEmailAsync(command.Email, Arg.Any<CancellationToken>()).Returns(user);
        _passwordHasher.VerifyPassword(command.Password, user.Password).Returns(false);

        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("Invalid credentials");
    }

    [Fact(DisplayName = "Given inactive user when authenticating then throws unauthorized")]
    public async Task Handle_InactiveUser_ThrowsUnauthorized()
    {
        var user = CreateActiveUser();
        user.Deactivate();
        var command = new AuthenticateUserCommand { Email = user.Email, Password = "plain-password" };

        _userRepository.GetByEmailAsync(command.Email, Arg.Any<CancellationToken>()).Returns(user);
        _passwordHasher.VerifyPassword(command.Password, user.Password).Returns(true);

        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("User is not active");
    }

    private static User CreateActiveUser()
    {
        return new User
        {
            Id = Guid.NewGuid(),
            Username = "Test User",
            Email = "test.user@email.com",
            Password = "hashed-password",
            Phone = "(11) 99999-9999",
            Role = UserRole.Customer,
            Status = UserStatus.Active
        };
    }
}

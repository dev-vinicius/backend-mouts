using Ambev.DeveloperEvaluation.Application.Auth.AuthenticateUser;
using Ambev.DeveloperEvaluation.WebApi.Features.Auth.AuthenticateUserFeature;
using AutoMapper;
using FluentAssertions;
using Xunit;
using WebApiAuthenticateUserProfile = Ambev.DeveloperEvaluation.WebApi.Features.Auth.AuthenticateUserFeature.AuthenticateUserProfile;

namespace Ambev.DeveloperEvaluation.Unit.WebApi;

public class AuthMappingTests
{
    private readonly IMapper _mapper;

    public AuthMappingTests()
    {
        var configuration = new MapperConfiguration(cfg =>
            cfg.AddProfile<WebApiAuthenticateUserProfile>());

        configuration.AssertConfigurationIsValid();
        _mapper = configuration.CreateMapper();
    }

    [Fact(DisplayName = "Given auth request when mapping then creates authenticate command")]
    public void Map_AuthenticateUserRequest_ToCommand()
    {
        var request = new AuthenticateUserRequest
        {
            Email = "user@email.com",
            Password = "Password@123"
        };

        var command = _mapper.Map<AuthenticateUserCommand>(request);

        command.Email.Should().Be(request.Email);
        command.Password.Should().Be(request.Password);
    }

    [Fact(DisplayName = "Given auth result when mapping then creates auth response")]
    public void Map_AuthenticateUserResult_ToResponse()
    {
        var result = new AuthenticateUserResult
        {
            Token = "jwt-token",
            Email = "user@email.com",
            Name = "User Name",
            Role = "Customer"
        };

        var response = _mapper.Map<AuthenticateUserResponse>(result);

        response.Should().BeEquivalentTo(result, options => options.ExcludingMissingMembers());
    }
}

using Ambev.DeveloperEvaluation.Application.Users.CreateUser;
using Ambev.DeveloperEvaluation.Application.Users.DeleteUser;
using Ambev.DeveloperEvaluation.Application.Users.GetUser;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.WebApi.Features.Users.CreateUser;
using Ambev.DeveloperEvaluation.WebApi.Features.Users.DeleteUser;
using Ambev.DeveloperEvaluation.WebApi.Features.Users.GetUser;
using AutoMapper;
using FluentAssertions;
using Xunit;
using WebApiCreateUserProfile = Ambev.DeveloperEvaluation.WebApi.Features.Users.CreateUser.CreateUserProfile;
using WebApiDeleteUserProfile = Ambev.DeveloperEvaluation.WebApi.Features.Users.DeleteUser.DeleteUserProfile;
using WebApiGetUserProfile = Ambev.DeveloperEvaluation.WebApi.Features.Users.GetUser.GetUserProfile;

namespace Ambev.DeveloperEvaluation.Unit.WebApi;

public class UserMappingTests
{
    private readonly IMapper _mapper;

    public UserMappingTests()
    {
        var configuration = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<WebApiCreateUserProfile>();
            cfg.AddProfile<WebApiGetUserProfile>();
            cfg.AddProfile<WebApiDeleteUserProfile>();
        });

        configuration.AssertConfigurationIsValid();
        _mapper = configuration.CreateMapper();
    }

    [Fact(DisplayName = "Given create user request when mapping then creates command")]
    public void Map_CreateUserRequest_ToCommand()
    {
        var request = new CreateUserRequest
        {
            Username = "Test User",
            Password = "Password@123",
            Phone = "(11) 99999-9999",
            Email = "test.user@email.com",
            Role = UserRole.Customer,
            Status = UserStatus.Active
        };

        var command = _mapper.Map<CreateUserCommand>(request);

        command.Should().BeEquivalentTo(request);
    }

    [Fact(DisplayName = "Given create user result when mapping then creates response")]
    public void Map_CreateUserResult_ToResponse()
    {
        var result = new CreateUserResult { Id = Guid.NewGuid() };

        var response = _mapper.Map<CreateUserResponse>(result);

        response.Id.Should().Be(result.Id);
    }

    [Fact(DisplayName = "Given user id when mapping then creates get user command")]
    public void Map_Guid_ToGetUserCommand()
    {
        var id = Guid.NewGuid();

        var command = _mapper.Map<GetUserCommand>(id);

        command.Id.Should().Be(id);
    }

    [Fact(DisplayName = "Given get user result when mapping then creates response")]
    public void Map_GetUserResult_ToResponse()
    {
        var result = new GetUserResult
        {
            Id = Guid.NewGuid(),
            Name = "Test User",
            Email = "test.user@email.com",
            Phone = "(11) 99999-9999",
            Role = UserRole.Admin,
            Status = UserStatus.Active
        };

        var response = _mapper.Map<GetUserResponse>(result);

        response.Should().BeEquivalentTo(result);
    }

    [Fact(DisplayName = "Given user id when mapping then creates delete user command")]
    public void Map_Guid_ToDeleteUserCommand()
    {
        var id = Guid.NewGuid();

        var command = _mapper.Map<DeleteUserCommand>(id);

        command.Id.Should().Be(id);
    }
}

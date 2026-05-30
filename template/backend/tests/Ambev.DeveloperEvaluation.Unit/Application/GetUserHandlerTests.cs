using Ambev.DeveloperEvaluation.Application.Users.GetUser;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using FluentAssertions;
using FluentValidation;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application;

public class GetUserHandlerTests
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;
    private readonly GetUserHandler _handler;

    public GetUserHandlerTests()
    {
        _userRepository = Substitute.For<IUserRepository>();
        _mapper = Substitute.For<IMapper>();
        _handler = new GetUserHandler(_userRepository, _mapper);
    }

    [Fact(DisplayName = "Given existing user when getting by id then returns mapped result")]
    public async Task Handle_ExistingUser_ReturnsMappedResult()
    {
        var user = CreateUser();
        var expected = new GetUserResult
        {
            Id = user.Id,
            Name = user.Username,
            Email = user.Email,
            Phone = user.Phone,
            Role = user.Role,
            Status = user.Status
        };

        _userRepository.GetByIdAsync(user.Id, Arg.Any<CancellationToken>()).Returns(user);
        _mapper.Map<GetUserResult>(user).Returns(expected);

        var result = await _handler.Handle(new GetUserCommand(user.Id), CancellationToken.None);

        result.Should().BeEquivalentTo(expected);
    }

    [Fact(DisplayName = "Given missing user when getting by id then throws not found")]
    public async Task Handle_MissingUser_ThrowsKeyNotFound()
    {
        var id = Guid.NewGuid();
        _userRepository.GetByIdAsync(id, Arg.Any<CancellationToken>()).Returns((User?)null);

        var act = () => _handler.Handle(new GetUserCommand(id), CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage($"User with ID {id} not found");
    }

    [Fact(DisplayName = "Given empty id when getting user then throws validation exception")]
    public async Task Handle_EmptyId_ThrowsValidationException()
    {
        var act = () => _handler.Handle(new GetUserCommand(Guid.Empty), CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>();
    }

    private static User CreateUser()
    {
        return new User
        {
            Id = Guid.NewGuid(),
            Username = "Test User",
            Email = "test.user@email.com",
            Password = "Password@123",
            Phone = "(11) 99999-9999",
            Role = UserRole.Customer,
            Status = UserStatus.Active
        };
    }
}

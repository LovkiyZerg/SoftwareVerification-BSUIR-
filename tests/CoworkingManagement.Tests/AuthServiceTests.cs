using CoworkingManagement.Application.Common;
using CoworkingManagement.Application.DTOs.Auth;
using CoworkingManagement.Application.Interfaces;
using CoworkingManagement.Application.Services;
using CoworkingManagement.Domain.Entities;
using CoworkingManagement.Domain.Enums;
using CoworkingManagement.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace CoworkingManagement.Tests;

public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _userRepoMock = new();
    private readonly Mock<IJwtTokenService> _jwtMock = new();
    private readonly Mock<IPasswordHasher> _hasherMock = new();
    private readonly AuthService _service;

    public AuthServiceTests()
    {
        _service = new AuthService(_userRepoMock.Object, _jwtMock.Object, _hasherMock.Object);
    }

    [Fact]
    public async Task RegisterAsync_WhenEmailAlreadyExists_ReturnsFailure()
    {
        var existing = new User { Id = Guid.NewGuid(), Email = "test@mail.com" };
        _userRepoMock.Setup(r => r.GetByEmailAsync("test@mail.com")).ReturnsAsync(existing);

        var result = await _service.RegisterAsync(new RegisterRequest("Test", "test@mail.com", "pass123"));

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(AppErrors.Auth.EmailAlreadyExists);
    }

    [Fact]
    public async Task RegisterAsync_WhenEmailIsFree_CreatesUserAndReturnsToken()
    {
        _userRepoMock.Setup(r => r.GetByEmailAsync(It.IsAny<string>())).ReturnsAsync((User?)null);
        _hasherMock.Setup(h => h.Hash("pass123")).Returns("hashed_pass");
        _userRepoMock.Setup(r => r.AddAsync(It.IsAny<User>())).Returns(Task.CompletedTask);
        _jwtMock.Setup(j => j.GenerateToken(It.IsAny<User>())).Returns("jwt_token");

        var result = await _service.RegisterAsync(new RegisterRequest("Alice", "alice@mail.com", "pass123"));

        result.IsSuccess.Should().BeTrue();
        result.Value!.Token.Should().Be("jwt_token");
        result.Value.Name.Should().Be("Alice");
        result.Value.Email.Should().Be("alice@mail.com");
        result.Value.Role.Should().Be("User");
    }

    [Fact]
    public async Task RegisterAsync_NormalizesEmailToLowercase()
    {
        _userRepoMock.Setup(r => r.GetByEmailAsync("alice@mail.com")).ReturnsAsync((User?)null);
        _hasherMock.Setup(h => h.Hash(It.IsAny<string>())).Returns("hash");
        _userRepoMock.Setup(r => r.AddAsync(It.IsAny<User>())).Returns(Task.CompletedTask);
        _jwtMock.Setup(j => j.GenerateToken(It.IsAny<User>())).Returns("token");

        var result = await _service.RegisterAsync(new RegisterRequest("Alice", "ALICE@MAIL.COM", "pass"));

        result.IsSuccess.Should().BeTrue();
        result.Value!.Email.Should().Be("alice@mail.com");
    }

    [Fact]
    public async Task RegisterAsync_CallsPasswordHasher()
    {
        _userRepoMock.Setup(r => r.GetByEmailAsync(It.IsAny<string>())).ReturnsAsync((User?)null);
        _hasherMock.Setup(h => h.Hash("mypassword")).Returns("hashed");
        _userRepoMock.Setup(r => r.AddAsync(It.IsAny<User>())).Returns(Task.CompletedTask);
        _jwtMock.Setup(j => j.GenerateToken(It.IsAny<User>())).Returns("token");

        await _service.RegisterAsync(new RegisterRequest("Bob", "bob@mail.com", "mypassword"));

        _hasherMock.Verify(h => h.Hash("mypassword"), Times.Once);
    }

    [Fact]
    public async Task LoginAsync_WhenUserNotFound_ReturnsInvalidCredentials()
    {
        _userRepoMock.Setup(r => r.GetByEmailAsync(It.IsAny<string>())).ReturnsAsync((User?)null);

        var result = await _service.LoginAsync(new LoginRequest("notexist@mail.com", "pass"));

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(AppErrors.Auth.InvalidCredentials);
    }

    [Fact]
    public async Task LoginAsync_WhenPasswordWrong_ReturnsInvalidCredentials()
    {
        var user = new User
        {
            Id = Guid.NewGuid(), Email = "user@mail.com",
            PasswordHash = "correct_hash", Role = UserRole.User
        };
        _userRepoMock.Setup(r => r.GetByEmailAsync("user@mail.com")).ReturnsAsync(user);
        _hasherMock.Setup(h => h.Verify("wrong_pass", "correct_hash")).Returns(false);

        var result = await _service.LoginAsync(new LoginRequest("user@mail.com", "wrong_pass"));

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(AppErrors.Auth.InvalidCredentials);
    }

    [Fact]
    public async Task LoginAsync_WhenCredentialsCorrect_ReturnsToken()
    {
        var user = new User
        {
            Id = Guid.NewGuid(), Name = "Bob", Email = "bob@mail.com",
            PasswordHash = "hash", Role = UserRole.User
        };
        _userRepoMock.Setup(r => r.GetByEmailAsync("bob@mail.com")).ReturnsAsync(user);
        _hasherMock.Setup(h => h.Verify("secret", "hash")).Returns(true);
        _jwtMock.Setup(j => j.GenerateToken(user)).Returns("jwt_token");

        var result = await _service.LoginAsync(new LoginRequest("bob@mail.com", "secret"));

        result.IsSuccess.Should().BeTrue();
        result.Value!.Token.Should().Be("jwt_token");
        result.Value.Name.Should().Be("Bob");
    }

    [Fact]
    public async Task LoginAsync_NormalizesEmailToLowercase()
    {
        var user = new User
        {
            Id = Guid.NewGuid(), Name = "Bob", Email = "bob@mail.com",
            PasswordHash = "hash", Role = UserRole.User
        };
        _userRepoMock.Setup(r => r.GetByEmailAsync("bob@mail.com")).ReturnsAsync(user);
        _hasherMock.Setup(h => h.Verify(It.IsAny<string>(), It.IsAny<string>())).Returns(true);
        _jwtMock.Setup(j => j.GenerateToken(It.IsAny<User>())).Returns("token");

        var result = await _service.LoginAsync(new LoginRequest("BOB@MAIL.COM", "secret"));

        result.IsSuccess.Should().BeTrue();
        _userRepoMock.Verify(r => r.GetByEmailAsync("bob@mail.com"), Times.Once);
    }

    [Fact]
    public async Task LoginAsync_WhenAdminUser_ReturnsAdminRole()
    {
        var admin = new User
        {
            Id = Guid.NewGuid(), Name = "Admin", Email = "admin@mail.com",
            PasswordHash = "hash", Role = UserRole.Admin
        };
        _userRepoMock.Setup(r => r.GetByEmailAsync("admin@mail.com")).ReturnsAsync(admin);
        _hasherMock.Setup(h => h.Verify(It.IsAny<string>(), It.IsAny<string>())).Returns(true);
        _jwtMock.Setup(j => j.GenerateToken(It.IsAny<User>())).Returns("admin_token");

        var result = await _service.LoginAsync(new LoginRequest("admin@mail.com", "adminpass"));

        result.IsSuccess.Should().BeTrue();
        result.Value!.Role.Should().Be("Admin");
    }
}

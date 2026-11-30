using CoworkingManagement.Application.Common;
using CoworkingManagement.Application.DTOs.Auth;
using CoworkingManagement.Application.Interfaces;
using CoworkingManagement.Application.Services.Interfaces;
using CoworkingManagement.Domain.Entities;
using CoworkingManagement.Domain.Enums;
using CoworkingManagement.Domain.Interfaces;

namespace CoworkingManagement.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IPasswordHasher _passwordHasher;

    public AuthService(
        IUserRepository userRepository,
        IJwtTokenService jwtTokenService,
        IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _jwtTokenService = jwtTokenService;
        _passwordHasher = passwordHasher;
    }

    public async Task<Result<AuthResponse>> RegisterAsync(RegisterRequest request)
    {
        var existing = await _userRepository.GetByEmailAsync(request.Email.ToLowerInvariant());
        if (existing != null)
            return Result.Failure<AuthResponse>(AppErrors.Auth.EmailAlreadyExists);

        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Email = request.Email.ToLowerInvariant(),
            PasswordHash = _passwordHasher.Hash(request.Password),
            Role = UserRole.User
        };

        await _userRepository.AddAsync(user);

        var token = _jwtTokenService.GenerateToken(user);
        return Result.Success(new AuthResponse(token, user.Id.ToString(), user.Name, user.Email, user.Role.ToString()));
    }

    public async Task<Result<AuthResponse>> LoginAsync(LoginRequest request)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email.ToLowerInvariant());
        if (user == null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
            return Result.Failure<AuthResponse>(AppErrors.Auth.InvalidCredentials);

        var token = _jwtTokenService.GenerateToken(user);
        return Result.Success(new AuthResponse(token, user.Id.ToString(), user.Name, user.Email, user.Role.ToString()));
    }
}

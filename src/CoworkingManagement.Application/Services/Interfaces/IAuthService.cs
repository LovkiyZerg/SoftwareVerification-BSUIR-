using CoworkingManagement.Application.Common;
using CoworkingManagement.Application.DTOs.Auth;

namespace CoworkingManagement.Application.Services.Interfaces;

public interface IAuthService
{
    Task<Result<AuthResponse>> RegisterAsync(RegisterRequest request);
    Task<Result<AuthResponse>> LoginAsync(LoginRequest request);
}

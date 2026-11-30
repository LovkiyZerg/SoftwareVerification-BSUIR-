namespace CoworkingManagement.Application.DTOs.Auth;

public record AuthResponse(string Token, string UserId, string Name, string Email, string Role);

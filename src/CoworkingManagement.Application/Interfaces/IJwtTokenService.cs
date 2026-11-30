using CoworkingManagement.Domain.Entities;

namespace CoworkingManagement.Application.Interfaces;

public interface IJwtTokenService
{
    string GenerateToken(User user);
}

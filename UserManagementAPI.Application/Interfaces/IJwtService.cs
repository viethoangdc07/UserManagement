using UserManagementAPI.Domain.Entities;

namespace UserManagementAPI.Application.Interfaces;

public interface IJwtService
{
    string GenerateToken(User user);
}
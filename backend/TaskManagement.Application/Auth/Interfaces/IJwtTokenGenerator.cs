using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Auth.Interfaces;

public interface IJwtTokenGenerator
{
    (string Token, DateTimeOffset ExpiresAt) Generate(AppUser user);
}

using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Auth.Interfaces;

public interface IUserRepository
{
    Task<AppUser?> FindByNormalizedEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default);
    Task<AppUser>  AddAsync(AppUser user, CancellationToken cancellationToken = default);
    Task<AppUser?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
}

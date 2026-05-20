using Microsoft.EntityFrameworkCore;
using TaskManagement.Application.Auth.Interfaces;
using TaskManagement.Domain.Entities;
using TaskManagement.Infrastructure.Data;

namespace TaskManagement.Infrastructure.Repositories;

public sealed class UserRepository(TaskManagementDbContext db) : IUserRepository
{
    public Task<AppUser?> FindByNormalizedEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default)
        => db.AppUsers.FirstOrDefaultAsync(u => u.Email == normalizedEmail, cancellationToken);

    public async Task<AppUser> AddAsync(AppUser user, CancellationToken cancellationToken = default)
    {
        db.AppUsers.Add(user);
        await db.SaveChangesAsync(cancellationToken);
        return user;
    }

    public async Task<AppUser?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => await db.AppUsers.FindAsync(new object[] { id }, cancellationToken);
}

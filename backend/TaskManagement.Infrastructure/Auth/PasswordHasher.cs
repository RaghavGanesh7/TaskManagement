using Microsoft.AspNetCore.Identity;
using TaskManagement.Application.Auth.Interfaces;
using TaskManagement.Domain.Entities;

using MsPasswordHasher = Microsoft.AspNetCore.Identity.PasswordHasher<TaskManagement.Domain.Entities.AppUser>;

namespace TaskManagement.Infrastructure.Auth;

public sealed class PasswordHasher : IPasswordHasher
{
    private readonly MsPasswordHasher _inner = new();

    public string Hash(string password) =>
        _inner.HashPassword(null!, password);

    public bool Verify(string password, string hash) =>
        _inner.VerifyHashedPassword(null!, hash, password) != PasswordVerificationResult.Failed;
}

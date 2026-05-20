using TaskManagement.Application.Auth.Dtos;
using TaskManagement.Application.Auth.Interfaces;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Exceptions;

namespace TaskManagement.Application.Auth.Services;

public sealed class AuthService(
    IUserRepository    userRepository,
    IPasswordHasher    passwordHasher,
    IJwtTokenGenerator jwtTokenGenerator) : IAuthService
{
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = request.Email.Trim().ToUpperInvariant();
        var existing = await userRepository.FindByNormalizedEmailAsync(normalizedEmail, cancellationToken);
        if (existing is not null)
            throw new DomainException("A user with this email already exists.");

        var hash    = passwordHasher.Hash(request.Password);
        var user    = new AppUser(request.Email, request.DisplayName, hash, DateTimeOffset.UtcNow);
        var created = await userRepository.AddAsync(user, cancellationToken);

        var (token, expiresAt) = jwtTokenGenerator.Generate(created);
        return new AuthResponse(token, created.Email, created.DisplayName, expiresAt);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = request.Email.Trim().ToUpperInvariant();
        var user = await userRepository.FindByNormalizedEmailAsync(normalizedEmail, cancellationToken)
            ?? throw new DomainValidationException("Invalid email or password.");

        if (!user.IsActive)
            throw new DomainException("User account is inactive.");

        if (!passwordHasher.Verify(request.Password, user.PasswordHash))
            throw new DomainValidationException("Invalid email or password.");

        var (token, expiresAt) = jwtTokenGenerator.Generate(user);
        return new AuthResponse(token, user.Email, user.DisplayName, expiresAt);
    }

    public async Task<UserResponse> GetCurrentUserAsync(int userId, CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetByIdAsync(userId, cancellationToken)
            ?? throw new KeyNotFoundException($"User with id {userId} was not found.");

        return new UserResponse(user.Id, user.Email, user.DisplayName, user.CreatedDate, user.IsActive);
    }
}

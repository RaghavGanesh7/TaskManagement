using TaskManagement.Domain.Exceptions;

namespace TaskManagement.Domain.Entities;

public sealed class AppUser
{
    public const int MaxEmailLength        = 256;
    public const int MaxDisplayNameLength  = 100;
    public const int MaxPasswordHashLength = 512;

    // Required by EF Core for entity materialization.
    private AppUser() { }

    public AppUser(string email, string displayName, string passwordHash, DateTimeOffset createdDate)
    {
        ValidateEmail(email);
        ValidateDisplayName(displayName);
        ValidatePasswordHash(passwordHash);

        Email        = email.Trim().ToUpperInvariant();
        DisplayName  = displayName.Trim();
        PasswordHash = passwordHash;
        CreatedDate  = createdDate;
        IsActive     = true;
    }

    public int            Id           { get; private set; }
    public string         Email        { get; private set; } = string.Empty;
    public string         DisplayName  { get; private set; } = string.Empty;
    public string         PasswordHash { get; private set; } = string.Empty;
    public DateTimeOffset CreatedDate  { get; private set; }
    public bool           IsActive     { get; private set; }

    private static void ValidateEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new DomainValidationException("Email is required.");
        if (email.Trim().Length > MaxEmailLength)
            throw new DomainValidationException($"Email must not exceed {MaxEmailLength} characters.");
    }

    private static void ValidateDisplayName(string displayName)
    {
        if (string.IsNullOrWhiteSpace(displayName))
            throw new DomainValidationException("Display name is required.");
        if (displayName.Trim().Length > MaxDisplayNameLength)
            throw new DomainValidationException(
                $"Display name must not exceed {MaxDisplayNameLength} characters.");
    }

    private static void ValidatePasswordHash(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new DomainValidationException("Password hash is required.");
    }
}

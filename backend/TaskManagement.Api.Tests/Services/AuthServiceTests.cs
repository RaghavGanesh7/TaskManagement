using Moq;
using TaskManagement.Application.Auth.Dtos;
using TaskManagement.Application.Auth.Interfaces;
using TaskManagement.Application.Auth.Services;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Exceptions;

namespace TaskManagement.Api.Tests.Services;

[TestFixture]
public sealed class AuthServiceTests
{
    private Mock<IUserRepository>    _repoMock    = null!;
    private Mock<IPasswordHasher>    _hasherMock  = null!;
    private Mock<IJwtTokenGenerator> _jwtMock     = null!;
    private AuthService              _authService = null!;

    [SetUp]
    public void SetUp()
    {
        _repoMock    = new Mock<IUserRepository>();
        _hasherMock  = new Mock<IPasswordHasher>();
        _jwtMock     = new Mock<IJwtTokenGenerator>();
        _authService = new AuthService(_repoMock.Object, _hasherMock.Object, _jwtMock.Object);
    }

    private static AppUser MakeUser(
        string email       = "user@example.com",
        string displayName = "Test User",
        string hash        = "hashedpw")
        => new(email, displayName, hash, DateTimeOffset.UtcNow);

    private void SetupJwt(string token = "jwt-token")
        => _jwtMock
            .Setup(j => j.Generate(It.IsAny<AppUser>()))
            .Returns((token, DateTimeOffset.UtcNow.AddHours(1)));

    // ── RegisterAsync ─────────────────────────────────────────────────────────

    [Test]
    public async Task RegisterAsync_ReturnsAuthResponse_WhenEmailIsNew()
    {
        var user = MakeUser();
        _repoMock.Setup(r => r.FindByNormalizedEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                 .ReturnsAsync((AppUser?)null);
        _hasherMock.Setup(h => h.Hash(It.IsAny<string>())).Returns("hashedpw");
        _repoMock.Setup(r => r.AddAsync(It.IsAny<AppUser>(), It.IsAny<CancellationToken>()))
                 .ReturnsAsync((AppUser u, CancellationToken _) => u);
        SetupJwt("tok123");

        var result = await _authService.RegisterAsync(
            new RegisterRequest("user@example.com", "Test User", "plainpass"),
            CancellationToken.None);

        Assert.Multiple(() =>
        {
            Assert.That(result.Token,       Is.EqualTo("tok123"));
            Assert.That(result.DisplayName, Is.EqualTo("Test User"));
        });
    }

    [Test]
    public void RegisterAsync_ThrowsDomainException_WhenEmailAlreadyTaken()
    {
        _repoMock.Setup(r => r.FindByNormalizedEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                 .ReturnsAsync(MakeUser());

        Assert.ThrowsAsync<DomainException>(() =>
            _authService.RegisterAsync(
                new RegisterRequest("user@example.com", "Test User", "pass"),
                CancellationToken.None));
    }

    [Test]
    public async Task RegisterAsync_NormalizesEmail_BeforeLookup()
    {
        _repoMock.Setup(r => r.FindByNormalizedEmailAsync("USER@EXAMPLE.COM", It.IsAny<CancellationToken>()))
                 .ReturnsAsync((AppUser?)null);
        _hasherMock.Setup(h => h.Hash(It.IsAny<string>())).Returns("hash");
        _repoMock.Setup(r => r.AddAsync(It.IsAny<AppUser>(), It.IsAny<CancellationToken>()))
                 .ReturnsAsync((AppUser u, CancellationToken _) => u);
        SetupJwt();

        await _authService.RegisterAsync(
            new RegisterRequest("user@example.com", "Test User", "pass"),
            CancellationToken.None);

        _repoMock.Verify(r => r.FindByNormalizedEmailAsync("USER@EXAMPLE.COM", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task RegisterAsync_HashesPasswordBeforeCreatingUser()
    {
        _repoMock.Setup(r => r.FindByNormalizedEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                 .ReturnsAsync((AppUser?)null);
        _hasherMock.Setup(h => h.Hash("plainpass")).Returns("hashedpw");
        _repoMock.Setup(r => r.AddAsync(It.IsAny<AppUser>(), It.IsAny<CancellationToken>()))
                 .ReturnsAsync((AppUser u, CancellationToken _) => u);
        SetupJwt();

        await _authService.RegisterAsync(
            new RegisterRequest("user@example.com", "Test User", "plainpass"),
            CancellationToken.None);

        _hasherMock.Verify(h => h.Hash("plainpass"), Times.Once);
    }

    [Test]
    public async Task RegisterAsync_PropagatesCancellationToken()
    {
        using var cts = new CancellationTokenSource();
        _repoMock.Setup(r => r.FindByNormalizedEmailAsync(It.IsAny<string>(), cts.Token))
                 .ReturnsAsync((AppUser?)null);
        _hasherMock.Setup(h => h.Hash(It.IsAny<string>())).Returns("hash");
        _repoMock.Setup(r => r.AddAsync(It.IsAny<AppUser>(), cts.Token))
                 .ReturnsAsync((AppUser u, CancellationToken _) => u);
        SetupJwt();

        await _authService.RegisterAsync(
            new RegisterRequest("user@example.com", "Test User", "pass"),
            cts.Token);

        _repoMock.Verify(r => r.FindByNormalizedEmailAsync(It.IsAny<string>(), cts.Token), Times.Once);
        _repoMock.Verify(r => r.AddAsync(It.IsAny<AppUser>(), cts.Token), Times.Once);
    }

    // ── LoginAsync ────────────────────────────────────────────────────────────

    [Test]
    public async Task LoginAsync_ReturnsAuthResponse_WhenCredentialsAreValid()
    {
        var user = MakeUser();
        _repoMock.Setup(r => r.FindByNormalizedEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                 .ReturnsAsync(user);
        _hasherMock.Setup(h => h.Verify("plainpass", user.PasswordHash)).Returns(true);
        SetupJwt("login-token");

        var result = await _authService.LoginAsync(
            new LoginRequest("user@example.com", "plainpass"),
            CancellationToken.None);

        Assert.That(result.Token, Is.EqualTo("login-token"));
    }

    [Test]
    public void LoginAsync_ThrowsDomainValidationException_WhenEmailNotFound()
    {
        _repoMock.Setup(r => r.FindByNormalizedEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                 .ReturnsAsync((AppUser?)null);

        Assert.ThrowsAsync<DomainValidationException>(() =>
            _authService.LoginAsync(
                new LoginRequest("unknown@example.com", "pass"),
                CancellationToken.None));
    }

    [Test]
    public void LoginAsync_ThrowsDomainException_WhenUserIsInactive()
    {
        var user = MakeUser();
        typeof(AppUser).GetProperty(nameof(AppUser.IsActive))!
            .GetSetMethod(nonPublic: true)!
            .Invoke(user, [false]);
        _repoMock.Setup(r => r.FindByNormalizedEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                 .ReturnsAsync(user);

        Assert.ThrowsAsync<DomainException>(() =>
            _authService.LoginAsync(
                new LoginRequest("user@example.com", "pass"),
                CancellationToken.None));
    }

    [Test]
    public void LoginAsync_ThrowsDomainValidationException_WhenPasswordIsIncorrect()
    {
        var user = MakeUser();
        _repoMock.Setup(r => r.FindByNormalizedEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                 .ReturnsAsync(user);
        _hasherMock.Setup(h => h.Verify(It.IsAny<string>(), It.IsAny<string>())).Returns(false);

        Assert.ThrowsAsync<DomainValidationException>(() =>
            _authService.LoginAsync(
                new LoginRequest("user@example.com", "wrongpass"),
                CancellationToken.None));
    }

    // ── GetCurrentUserAsync ───────────────────────────────────────────────────

    [Test]
    public async Task GetCurrentUserAsync_ReturnsUserResponse_WhenUserExists()
    {
        var user = MakeUser("alice@example.com", "Alice");
        _repoMock.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                 .ReturnsAsync(user);

        var result = await _authService.GetCurrentUserAsync(1, CancellationToken.None);

        Assert.Multiple(() =>
        {
            Assert.That(result.DisplayName, Is.EqualTo("Alice"));
            Assert.That(result.IsActive,    Is.True);
        });
    }

    [Test]
    public void GetCurrentUserAsync_ThrowsKeyNotFoundException_WhenUserNotFound()
    {
        _repoMock.Setup(r => r.GetByIdAsync(99, It.IsAny<CancellationToken>()))
                 .ReturnsAsync((AppUser?)null);

        Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _authService.GetCurrentUserAsync(99, CancellationToken.None));
    }
}

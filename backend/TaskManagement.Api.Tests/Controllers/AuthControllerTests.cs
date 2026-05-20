using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using TaskManagement.Api.Controllers;
using TaskManagement.Application.Auth.Dtos;
using TaskManagement.Application.Auth.Interfaces;
using TaskManagement.Domain.Exceptions;

namespace TaskManagement.Api.Tests.Controllers;

[TestFixture]
public sealed class AuthControllerTests
{
    private Mock<IAuthService> _serviceMock = null!;
    private AuthController     _controller  = null!;

    [SetUp]
    public void SetUp()
    {
        _serviceMock = new Mock<IAuthService>();
        _controller  = new AuthController(_serviceMock.Object);
    }

    private void SetUserClaim(int userId)
    {
        var claims   = new[] { new Claim(ClaimTypes.NameIdentifier, userId.ToString()) };
        var identity = new ClaimsIdentity(claims, "Test");
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
        };
    }

    private static AuthResponse SampleAuthResponse() =>
        new("jwt-token", "USER@EXAMPLE.COM", "Test User", DateTimeOffset.UtcNow.AddHours(1));

    private static UserResponse SampleUserResponse(int id = 42) =>
        new(id, "USER@EXAMPLE.COM", "Test User", DateTimeOffset.UtcNow, true);

    // ── Register ──────────────────────────────────────────────────────────────

    [Test]
    public async Task Register_Returns201CreatedAtAction_WhenSuccessful()
    {
        var response = SampleAuthResponse();
        _serviceMock
            .Setup(s => s.RegisterAsync(It.IsAny<RegisterRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        var result = await _controller.Register(
            new RegisterRequest("test@example.com", "Test User", "pass"),
            CancellationToken.None);

        Assert.That(result, Is.InstanceOf<CreatedAtActionResult>());
        var created = (CreatedAtActionResult)result;
        Assert.Multiple(() =>
        {
            Assert.That(created.ActionName, Is.EqualTo(nameof(AuthController.GetMe)));
            Assert.That(created.Value,      Is.EqualTo(response));
        });
    }

    [Test]
    public void Register_BubblesUpDomainException_WhenEmailAlreadyTaken()
    {
        _serviceMock
            .Setup(s => s.RegisterAsync(It.IsAny<RegisterRequest>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new DomainException("A user with this email already exists."));

        Assert.ThrowsAsync<DomainException>(() =>
            _controller.Register(
                new RegisterRequest("taken@example.com", "Test User", "pass"),
                CancellationToken.None));
    }

    // ── Login ─────────────────────────────────────────────────────────────────

    [Test]
    public async Task Login_Returns200OkWithAuthResponse_WhenSuccessful()
    {
        var response = SampleAuthResponse();
        _serviceMock
            .Setup(s => s.LoginAsync(It.IsAny<LoginRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        var result = await _controller.Login(
            new LoginRequest("user@example.com", "pass"),
            CancellationToken.None);

        Assert.That(result, Is.InstanceOf<OkObjectResult>());
        Assert.That(((OkObjectResult)result).Value, Is.EqualTo(response));
    }

    [Test]
    public void Login_BubblesUpDomainValidationException_WhenCredentialsAreInvalid()
    {
        _serviceMock
            .Setup(s => s.LoginAsync(It.IsAny<LoginRequest>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new DomainValidationException("Invalid email or password."));

        Assert.ThrowsAsync<DomainValidationException>(() =>
            _controller.Login(
                new LoginRequest("user@example.com", "wrongpass"),
                CancellationToken.None));
    }

    // ── GetMe ─────────────────────────────────────────────────────────────────

    [Test]
    public async Task GetMe_Returns200OkWithUserResponse_WhenAuthenticated()
    {
        SetUserClaim(42);
        var userResponse = SampleUserResponse(42);
        _serviceMock
            .Setup(s => s.GetCurrentUserAsync(42, It.IsAny<CancellationToken>()))
            .ReturnsAsync(userResponse);

        var result = await _controller.GetMe(CancellationToken.None);

        Assert.That(result, Is.InstanceOf<OkObjectResult>());
        Assert.That(((OkObjectResult)result).Value, Is.EqualTo(userResponse));
    }

    [Test]
    public void GetMe_BubblesUpKeyNotFoundException_WhenUserNotFound()
    {
        SetUserClaim(99);
        _serviceMock
            .Setup(s => s.GetCurrentUserAsync(99, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException("User with id 99 was not found."));

        Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _controller.GetMe(CancellationToken.None));
    }
}

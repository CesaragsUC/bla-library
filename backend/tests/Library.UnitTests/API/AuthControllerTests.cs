using System.Security.Claims;
using ErrorOr;
using Library.API.Controllers;
using Library.Application.Auth;
using Library.Domain.Users;
using Library.Infrastructure.Auth;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using NSubstitute;

namespace Library.UnitTests.API;

public class AuthControllerTests
{
    private readonly IAuthService _authService = Substitute.For<IAuthService>();

    [Fact]
    public async Task Register_ReturnsCreatedWithTheUser()
    {
        var request = SignUpRequest();
        var member = Member();
        _authService.RegisterAsync(request, Arg.Any<CancellationToken>()).Returns(member);

        var result = await Controller().Register(request, CancellationToken.None);

        var created = Assert.IsType<ObjectResult>(result);
        Assert.Equal(StatusCodes.Status201Created, created.StatusCode);
        Assert.Same(member, created.Value);
    }

    [Fact]
    public async Task Register_WhenEmailIsAlreadyInUse_ReturnsConflict()
    {
        _authService.RegisterAsync(Arg.Any<RegisterRequest>(), Arg.Any<CancellationToken>())
            .Returns(UserErrors.EmailAlreadyInUse);

        var result = await Controller().Register(SignUpRequest(), CancellationToken.None);

        var conflict = Assert.IsType<ObjectResult>(result);
        Assert.Equal(StatusCodes.Status409Conflict, conflict.StatusCode);
    }

    [Fact]
    public async Task Login_ReturnsOkWithTheToken()
    {
        var request = new LoginRequest("pedro@library.com", "Member123");
        var login = new LoginResponse("token", new DateTime(2026, 12, 1, 14, 0, 0, DateTimeKind.Utc), Member());
        _authService.LoginAsync(request, Arg.Any<CancellationToken>()).Returns(login);

        var result = await Controller().Login(request, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Same(login, ok.Value);
    }

    [Fact]
    public async Task Login_WithWrongCredentials_ReturnsUnauthorized()
    {
        _authService.LoginAsync(Arg.Any<LoginRequest>(), Arg.Any<CancellationToken>())
            .Returns(Error.Unauthorized(description: "Invalid email or password."));

        var result = await Controller().Login(new LoginRequest("pedro@library.com", "Wrong123"), CancellationToken.None);

        var unauthorized = Assert.IsType<ObjectResult>(result);
        Assert.Equal(StatusCodes.Status401Unauthorized, unauthorized.StatusCode);
    }

    [Fact]
    public void Me_ReturnsTheSignedInUserFromTheToken()
    {
        var member = Member();
        var controller = Controller();
        controller.ControllerContext.HttpContext = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(new ClaimsIdentity(
            [
                new Claim(JwtRegisteredClaimNames.Sub, member.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Name, member.Name),
                new Claim(JwtRegisteredClaimNames.Email, member.Email),
                new Claim(JwtTokenGenerator.RoleClaim, member.Role),
            ])),
        };

        var result = controller.Me();

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(member, ok.Value);
    }

    private AuthController Controller() => new(_authService);

    private static RegisterRequest SignUpRequest() => new("Pedro Alves", "pedro@library.com", "Member123");

    private static UserResponse Member() =>
        new(Guid.NewGuid(), "Pedro Alves", "pedro@library.com", nameof(UserRole.Member));
}

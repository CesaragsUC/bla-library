using System.Security.Claims;
using Library.Application.Auth;
using Library.Infrastructure.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Library.API.Controllers;

[Route("api/auth")]
public sealed class AuthController(IAuthService authService) : ApiControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request, CancellationToken cancellationToken)
    {
        var result = await authService.RegisterAsync(request, cancellationToken);
        return result.IsError ? Problem(result.Errors) : StatusCode(StatusCodes.Status201Created, result.Value);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var result = await authService.LoginAsync(request, cancellationToken);
        return result.IsError ? Problem(result.Errors) : Ok(result.Value);
    }

    // Reads the user from the token itself, so there is no database call and no CancellationToken.
    [Authorize]
    [HttpGet("me")]
    public IActionResult Me() => Ok(new UserResponse(
        Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!),
        User.FindFirstValue(JwtRegisteredClaimNames.Name)!,
        User.FindFirstValue(JwtRegisteredClaimNames.Email)!,
        User.FindFirstValue(JwtTokenGenerator.RoleClaim)!));
}

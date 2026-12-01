using ErrorOr;
using Library.Domain.Users;

namespace Library.Application.Auth;

public sealed class AuthService(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    ITokenGenerator tokenGenerator,
    TimeProvider timeProvider) : IAuthService
{
    private const int PasswordMinLength = 8;

    private static readonly TimeSpan TokenLifetime = TimeSpan.FromHours(2);

    private static readonly Error PasswordTooShort =
        Error.Validation("password", $"Password must have at least {PasswordMinLength} characters.");

    // The same error for an unknown email and a wrong password, so nobody can find out which emails exist.
    private static readonly Error InvalidCredentials = Error.Unauthorized(description: "Invalid email or password.");

    public async Task<ErrorOr<UserResponse>> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        if (request.Password.Length < PasswordMinLength)
        {
            return PasswordTooShort;
        }

        if (await userRepository.GetByEmailAsync(request.Email.ToLowerInvariant(), cancellationToken) is not null)
        {
            return UserErrors.EmailAlreadyInUse;
        }

        // Sign-up is open to anyone, so it always creates a member. Librarians come only from the seed.
        var user = User.Create(
            request.Name,
            request.Email,
            passwordHasher.Hash(request.Password),
            UserRole.Member,
            timeProvider.GetUtcNow().UtcDateTime);
        if (user.IsError)
        {
            return user.Errors;
        }

        await userRepository.AddAsync(user.Value, cancellationToken);
        return UserResponse.From(user.Value);
    }

    public async Task<ErrorOr<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByEmailAsync(request.Email.ToLowerInvariant(), cancellationToken);
        if (user is null || !passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            return InvalidCredentials;
        }

        var expiresAt = timeProvider.GetUtcNow().UtcDateTime.Add(TokenLifetime);
        return new LoginResponse(tokenGenerator.Generate(user, expiresAt), expiresAt, UserResponse.From(user));
    }
}

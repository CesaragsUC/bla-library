using Library.Domain.Users;
using Library.Infrastructure.Auth;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Library.UnitTests.Infrastructure;

public class JwtTokenGeneratorTests
{
    private static readonly DateTime Now = new(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);

    private readonly JwtTokenGenerator _tokenGenerator = new(
        Options.Create(new JwtOptions
        {
            Key = "test-signing-key-with-at-least-32-characters",
            Issuer = "bla-library",
            Audience = "bla-library",
        }),
        new FakeTimeProvider(Now));

    [Fact]
    public void Generate_PutsTheUserAndTheRoleInTheToken()
    {
        var user = CreateUser(UserRole.Admin);

        var token = new JsonWebToken(_tokenGenerator.Generate(user, Now.AddHours(2)));

        Assert.Equal(user.Id.ToString(), token.Subject);
        Assert.Equal("ana@library.com", token.GetClaim(JwtRegisteredClaimNames.Email).Value);
        Assert.Equal("Ana Souza", token.GetClaim(JwtRegisteredClaimNames.Name).Value);
        Assert.Equal("Admin", token.GetClaim(JwtTokenGenerator.RoleClaim).Value);
    }

    [Fact]
    public void Generate_ExpiresAtTheGivenTime()
    {
        var token = new JsonWebToken(_tokenGenerator.Generate(CreateUser(UserRole.Member), Now.AddHours(2)));

        Assert.Equal(Now.AddHours(2), token.ValidTo);
    }

    private static User CreateUser(UserRole role) =>
        User.Create("Ana Souza", "ana@library.com", "hashed-password", role, Now).Value;
}

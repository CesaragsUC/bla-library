using Library.Infrastructure.Auth;

namespace Library.UnitTests.Infrastructure;

public class BcryptPasswordHasherTests
{
    private readonly BcryptPasswordHasher _passwordHasher = new();

    [Fact]
    public void Verify_WithTheRightPassword_ReturnsTrue()
    {
        var hash = _passwordHasher.Hash("12345678");

        Assert.True(_passwordHasher.Verify("12345678", hash));
    }

    [Fact]
    public void Verify_WithAWrongPassword_ReturnsFalse()
    {
        var hash = _passwordHasher.Hash("12345678");

        Assert.False(_passwordHasher.Verify("87654321", hash));
    }

    [Fact]
    public void Hash_SamePasswordTwice_ReturnsDifferentHashes()
    {
        var firstHash = _passwordHasher.Hash("12345678");
        var secondHash = _passwordHasher.Hash("12345678");

        Assert.NotEqual(firstHash, secondHash);
    }
}

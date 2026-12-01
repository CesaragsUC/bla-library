using ErrorOr;
using Library.Domain.Users;

namespace Library.UnitTests.Domain;

public class UserTests
{
    private static readonly DateTime Now = new(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Create_WithValidData_ReturnsUser()
    {
        var result = CreateUser();

        Assert.False(result.IsError);
        Assert.NotEqual(Guid.Empty, result.Value.Id);
        Assert.Equal("Ana Souza", result.Value.Name);
        Assert.Equal("ana@library.com", result.Value.Email);
        Assert.Equal("password-hash", result.Value.PasswordHash);
        Assert.Equal(UserRole.Member, result.Value.Role);
        Assert.Equal(Now, result.Value.CreatedAt);
    }

    [Fact]
    public void Create_WithUppercaseEmail_StoresTheEmailInLowercase()
    {
        var result = CreateUser(email: "Ana@Library.COM");

        Assert.Equal("ana@library.com", result.Value.Email);
    }

    private static ErrorOr<User> CreateUser(string name = "Ana Souza", string email = "ana@library.com") =>
        User.Create(name, email, "password-hash", UserRole.Member, Now);
}

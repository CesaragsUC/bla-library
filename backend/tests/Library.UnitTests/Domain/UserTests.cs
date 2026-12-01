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

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithEmptyName_ReturnsNameError(string name)
    {
        var result = CreateUser(name: name);

        ErrorAssert.HasValidationError(result, "name");
    }

    [Fact]
    public void Create_WithNameLongerThan100Characters_ReturnsNameError()
    {
        var result = CreateUser(name: new string('a', 101));

        ErrorAssert.HasValidationError(result, "name");
    }

    private static ErrorOr<User> CreateUser(string name = "Ana Souza", string email = "ana@library.com") =>
        User.Create(name, email, "password-hash", UserRole.Member, Now);
}

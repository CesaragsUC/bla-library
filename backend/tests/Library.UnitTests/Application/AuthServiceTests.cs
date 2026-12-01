using ErrorOr;
using Library.Application.Auth;
using Library.Domain.Users;
using NSubstitute;

namespace Library.UnitTests.Application;

public class AuthServiceTests
{
    private static readonly DateTime Now = new(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);

    private readonly IUserRepository _userRepository = Substitute.For<IUserRepository>();
    private readonly IPasswordHasher _passwordHasher = Substitute.For<IPasswordHasher>();
    private readonly ITokenGenerator _tokenGenerator = Substitute.For<ITokenGenerator>();

    [Fact]
    public async Task Register_WithValidData_CreatesAMember()
    {
        var result = await Service().RegisterAsync(ValidRegisterRequest(), CancellationToken.None);

        Assert.False(result.IsError);
        Assert.Equal("Ana Souza", result.Value.Name);
        Assert.Equal("ana@library.com", result.Value.Email);
        Assert.Equal("Member", result.Value.Role);
        await _userRepository.Received(1).AddAsync(
            Arg.Is<User>(user => user.Id == result.Value.Id && user.Role == UserRole.Member && user.CreatedAt == Now),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Register_WithValidData_StoresOnlyThePasswordHash()
    {
        _passwordHasher.Hash("12345678").Returns("hashed-password");

        await Service().RegisterAsync(ValidRegisterRequest(), CancellationToken.None);

        await _userRepository.Received(1).AddAsync(
            Arg.Is<User>(user => user.PasswordHash == "hashed-password"),
            Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData("")]
    [InlineData("1234567")]
    public async Task Register_WithPasswordShorterThan8Characters_ReturnsPasswordError(string password)
    {
        var result = await Service().RegisterAsync(ValidRegisterRequest() with { Password = password }, CancellationToken.None);

        ErrorAssert.HasValidationError(result, "password");
        await _userRepository.DidNotReceiveWithAnyArgs().AddAsync(default!, default);
    }

    [Fact]
    public async Task Register_WithInvalidData_ReturnsErrorsAndAddsNothing()
    {
        var result = await Service().RegisterAsync(ValidRegisterRequest() with { Name = "" }, CancellationToken.None);

        ErrorAssert.HasValidationError(result, "name");
        await _userRepository.DidNotReceiveWithAnyArgs().AddAsync(default!, default);
    }

    [Fact]
    public async Task Register_WhenEmailAlreadyExists_ReturnsConflict()
    {
        _userRepository.GetByEmailAsync("ana@library.com", Arg.Any<CancellationToken>()).Returns(CreateUser());

        var result = await Service().RegisterAsync(ValidRegisterRequest(), CancellationToken.None);

        Assert.Equal(UserErrors.EmailAlreadyInUse, result.FirstError);
        await _userRepository.DidNotReceiveWithAnyArgs().AddAsync(default!, default);
    }

    [Fact]
    public async Task Login_WithValidCredentials_ReturnsTheTokenAndTheUser()
    {
        var user = CreateUser();
        _userRepository.GetByEmailAsync("ana@library.com", Arg.Any<CancellationToken>()).Returns(user);
        _passwordHasher.Verify("12345678", "hashed-password").Returns(true);
        _tokenGenerator.Generate(user, Now.AddHours(2)).Returns("access-token");

        var result = await Service().LoginAsync(new LoginRequest("ana@library.com", "12345678"), CancellationToken.None);

        Assert.False(result.IsError);
        Assert.Equal("access-token", result.Value.AccessToken);
        Assert.Equal(Now.AddHours(2), result.Value.ExpiresAt);
        Assert.Equal(user.Id, result.Value.User.Id);
    }

    [Fact]
    public async Task Login_WithEmailInUppercase_FindsTheUser()
    {
        _userRepository.GetByEmailAsync("ana@library.com", Arg.Any<CancellationToken>()).Returns(CreateUser());
        _passwordHasher.Verify("12345678", "hashed-password").Returns(true);

        var result = await Service().LoginAsync(new LoginRequest("Ana@Library.com", "12345678"), CancellationToken.None);

        Assert.False(result.IsError);
    }

    [Fact]
    public async Task Login_WithUnknownEmailOrWrongPassword_ReturnsTheSameUnauthorizedError()
    {
        _userRepository.GetByEmailAsync("ana@library.com", Arg.Any<CancellationToken>()).Returns(CreateUser());

        var unknownEmail = await Service().LoginAsync(new LoginRequest("nobody@library.com", "12345678"), CancellationToken.None);
        var wrongPassword = await Service().LoginAsync(new LoginRequest("ana@library.com", "wrong-password"), CancellationToken.None);

        Assert.Equal(ErrorType.Unauthorized, unknownEmail.FirstError.Type);
        Assert.Equal(unknownEmail.FirstError, wrongPassword.FirstError);
    }

    private AuthService Service() =>
        new(_userRepository, _passwordHasher, _tokenGenerator, new FakeTimeProvider(Now));

    private static RegisterRequest ValidRegisterRequest() => new("Ana Souza", "ana@library.com", "12345678");

    private static User CreateUser() =>
        User.Create("Ana Souza", "ana@library.com", "hashed-password", UserRole.Member, Now).Value;
}

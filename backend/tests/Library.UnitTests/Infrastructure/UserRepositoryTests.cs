using Library.Domain.Users;
using Library.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Library.UnitTests.Infrastructure;

public sealed class UserRepositoryTests : IDisposable
{
    private static readonly DateTime Now = new(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);

    private readonly TestDatabase _database = new();

    public void Dispose() => _database.Dispose();

    [Fact]
    public async Task Add_SavesTheUser()
    {
        var user = CreateUser("ana@library.com", UserRole.Admin);

        await Repository().AddAsync(user, CancellationToken.None);

        var saved = await Repository().GetByEmailAsync("ana@library.com", CancellationToken.None);
        Assert.NotNull(saved);
        Assert.Equal(user.Id, saved.Id);
        Assert.Equal("Ana Souza", saved.Name);
        Assert.Equal("hashed-password", saved.PasswordHash);
        Assert.Equal(UserRole.Admin, saved.Role);
        Assert.Equal(Now, saved.CreatedAt);
    }

    [Fact]
    public async Task Add_WhenEmailAlreadyExists_Throws()
    {
        await Repository().AddAsync(CreateUser("ana@library.com"), CancellationToken.None);

        await Assert.ThrowsAsync<DbUpdateException>(() =>
            Repository().AddAsync(CreateUser("ana@library.com"), CancellationToken.None));
    }

    [Fact]
    public async Task GetByEmail_WithUnknownEmail_ReturnsNull()
    {
        await Repository().AddAsync(CreateUser("ana@library.com"), CancellationToken.None);

        var user = await Repository().GetByEmailAsync("bia@library.com", CancellationToken.None);

        Assert.Null(user);
    }

    private UserRepository Repository() => new(_database.CreateDbContext());

    private static User CreateUser(string email, UserRole role = UserRole.Member) =>
        User.Create("Ana Souza", email, "hashed-password", role, Now).Value;
}

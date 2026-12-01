using Library.Domain.Users;
using Library.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Library.UnitTests.Infrastructure;

public sealed class DemoDataTests : IDisposable
{
    private readonly TestDatabase _database = new();

    public void Dispose() => _database.Dispose();

    [Fact]
    public async Task Seed_OnAnEmptyDatabase_AddsALibrarianAMemberAndTwelveBooks()
    {
        await DemoData.SeedAsync(_database.CreateDbContext(), CancellationToken.None);

        var dbContext = _database.CreateDbContext();
        var librarian = await dbContext.Users.SingleAsync(user => user.Email == DemoData.LibrarianEmail);
        var member = await dbContext.Users.SingleAsync(user => user.Email == DemoData.MemberEmail);
        Assert.Equal(UserRole.Admin, librarian.Role);
        Assert.Equal(UserRole.Member, member.Role);
        Assert.Equal(12, await dbContext.Books.CountAsync());
    }

    [Fact]
    public async Task Seed_RunTwice_AddsTheDataOnlyOnce()
    {
        await DemoData.SeedAsync(_database.CreateDbContext(), CancellationToken.None);
        await DemoData.SeedAsync(_database.CreateDbContext(), CancellationToken.None);

        var dbContext = _database.CreateDbContext();
        Assert.Equal(2, await dbContext.Users.CountAsync());
        Assert.Equal(12, await dbContext.Books.CountAsync());
    }
}

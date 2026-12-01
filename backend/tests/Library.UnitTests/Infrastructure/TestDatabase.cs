using Library.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Library.UnitTests.Infrastructure;

// A real database (SQLite) that lives in memory while the connection is open.
public sealed class TestDatabase : IDisposable
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    public TestDatabase()
    {
        _connection.Open();
        using var dbContext = CreateDbContext();
        dbContext.Database.EnsureCreated();
    }

    // Each call gives a new context, like a new request, so reads come from the database and not from memory.
    public LibraryDbContext CreateDbContext() =>
        new(new DbContextOptionsBuilder<LibraryDbContext>().UseSqlite(_connection).Options);

    public void Dispose() => _connection.Dispose();
}

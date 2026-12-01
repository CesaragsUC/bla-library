using Library.Domain.Books;
using Library.Domain.Users;
using Library.Infrastructure.Auth;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Persistence;

// Data for running the app locally: a librarian, a member and 12 books, enough for two pages in the list.
public static class DemoData
{
    public const string LibrarianEmail = "librarian@library.com";
    public const string LibrarianPassword = "Librarian123";
    public const string MemberEmail = "member@library.com";
    public const string MemberPassword = "Member123";

    private static readonly (string Title, string Author, string Isbn, int PublishedYear)[] DemoBooks =
    [
        ("Clean Code", "Robert C. Martin", "9780132350884", 2008),
        ("Clean Architecture", "Robert C. Martin", "9780134494166", 2017),
        ("The Pragmatic Programmer", "David Thomas and Andrew Hunt", "9780135957059", 2019),
        ("Refactoring", "Martin Fowler", "9780134757599", 2018),
        ("Design Patterns", "Erich Gamma, Richard Helm, Ralph Johnson and John Vlissides", "9780201633610", 1994),
        ("Domain-Driven Design", "Eric Evans", "9780321125217", 2003),
        ("Code Complete", "Steve McConnell", "9780735619678", 2004),
        ("Test Driven Development: By Example", "Kent Beck", "9780321146533", 2002),
        ("Working Effectively with Legacy Code", "Michael Feathers", "9780131177055", 2004),
        ("Patterns of Enterprise Application Architecture", "Martin Fowler", "9780321127426", 2002),
        ("The Mythical Man-Month", "Frederick P. Brooks Jr.", "9780201835953", 1995),
        ("Designing Data-Intensive Applications", "Martin Kleppmann", "9781449373320", 2017),
    ];

    public static async Task SeedAsync(LibraryDbContext dbContext, CancellationToken cancellationToken)
    {
        if (await dbContext.Users.AnyAsync(cancellationToken))
        {
            return;
        }

        var now = DateTime.UtcNow;
        var passwordHasher = new BcryptPasswordHasher();

        dbContext.Users.AddRange(
            User.Create("Laura Mendes", LibrarianEmail, passwordHasher.Hash(LibrarianPassword), UserRole.Admin, now).Value,
            User.Create("Pedro Alves", MemberEmail, passwordHasher.Hash(MemberPassword), UserRole.Member, now).Value);

        dbContext.Books.AddRange(DemoBooks.Select(book =>
            Book.Create(book.Title, book.Author, book.Isbn, book.PublishedYear, now).Value));

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}

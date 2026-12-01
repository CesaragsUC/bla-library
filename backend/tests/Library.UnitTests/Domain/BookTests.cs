using ErrorOr;
using Library.Domain.Books;

namespace Library.UnitTests.Domain;

public class BookTests
{
    private static readonly DateTime Now = new(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Create_WithValidData_ReturnsBook()
    {
        var result = CreateBook();

        Assert.False(result.IsError);
        Assert.NotEqual(Guid.Empty, result.Value.Id);
        Assert.Equal("Dom Casmurro", result.Value.Title);
        Assert.Equal("Machado de Assis", result.Value.Author);
        Assert.Equal("9788535902044", result.Value.Isbn);
        Assert.Equal(1899, result.Value.PublishedYear);
        Assert.Equal(Now, result.Value.CreatedAt);
    }

    private static ErrorOr<Book> CreateBook(
        string title = "Dom Casmurro",
        string author = "Machado de Assis",
        string isbn = "9788535902044",
        int publishedYear = 1899) =>
        Book.Create(title, author, isbn, publishedYear, Now);
}

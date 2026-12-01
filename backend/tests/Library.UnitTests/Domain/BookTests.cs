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

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithEmptyTitle_ReturnsTitleError(string title)
    {
        var result = CreateBook(title: title);

        AssertValidationError(result, "title");
    }

    [Fact]
    public void Create_WithTitleLongerThan200Characters_ReturnsTitleError()
    {
        var result = CreateBook(title: new string('a', 201));

        AssertValidationError(result, "title");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithEmptyAuthor_ReturnsAuthorError(string author)
    {
        var result = CreateBook(author: author);

        AssertValidationError(result, "author");
    }

    [Fact]
    public void Create_WithAuthorLongerThan150Characters_ReturnsAuthorError()
    {
        var result = CreateBook(author: new string('a', 151));

        AssertValidationError(result, "author");
    }

    [Theory]
    [InlineData("")]
    [InlineData("978853590204")]
    [InlineData("97885359020440")]
    [InlineData("978-8535902044")]
    [InlineData("978853590204X")]
    public void Create_WithIsbnThatIsNot13Digits_ReturnsIsbnError(string isbn)
    {
        var result = CreateBook(isbn: isbn);

        AssertValidationError(result, "isbn");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2027)]
    public void Create_WithPublishedYearOutOfRange_ReturnsPublishedYearError(int publishedYear)
    {
        var result = CreateBook(publishedYear: publishedYear);

        AssertValidationError(result, "publishedYear");
    }

    [Fact]
    public void Create_WithPublishedYearEqualToCurrentYear_ReturnsBook()
    {
        var result = CreateBook(publishedYear: Now.Year);

        Assert.False(result.IsError);
    }

    [Fact]
    public void Create_WithSeveralInvalidFields_ReturnsAllErrors()
    {
        var result = Book.Create("", "", "123", 0, Now);

        Assert.True(result.IsError);
        Assert.Equal(new[] { "title", "author", "isbn", "publishedYear" }, result.Errors.Select(error => error.Code));
    }

    [Fact]
    public void Update_WithValidData_ChangesTheBook()
    {
        var book = CreateBook().Value;
        var originalId = book.Id;

        var result = book.Update("Quincas Borba", "Machado de Assis", "9788572326972", 1891, Now.AddDays(1));

        Assert.False(result.IsError);
        Assert.Equal(originalId, book.Id);
        Assert.Equal("Quincas Borba", book.Title);
        Assert.Equal("Machado de Assis", book.Author);
        Assert.Equal("9788572326972", book.Isbn);
        Assert.Equal(1891, book.PublishedYear);
        Assert.Equal(Now, book.CreatedAt);
    }

    [Fact]
    public void Update_WithInvalidData_ReturnsErrorsAndKeepsTheBook()
    {
        var book = CreateBook().Value;

        var result = book.Update("", "Machado de Assis", "9788535902044", 1899, Now);

        AssertValidationError(result, "title");
        Assert.Equal("Dom Casmurro", book.Title);
    }

    private static void AssertValidationError<T>(ErrorOr<T> result, string field)
    {
        Assert.True(result.IsError);
        Assert.Contains(result.Errors, error => error.Type == ErrorType.Validation && error.Code == field);
    }

    private static ErrorOr<Book> CreateBook(
        string title = "Dom Casmurro",
        string author = "Machado de Assis",
        string isbn = "9788535902044",
        int publishedYear = 1899) =>
        Book.Create(title, author, isbn, publishedYear, Now);
}

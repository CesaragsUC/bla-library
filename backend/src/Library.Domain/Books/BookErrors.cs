using ErrorOr;

namespace Library.Domain.Books;

public static class BookErrors
{
    public static readonly Error TitleRequired = Error.Validation("title", "Title is required.");

    public static readonly Error TitleTooLong =
        Error.Validation("title", $"Title must have at most {Book.TitleMaxLength} characters.");

    public static readonly Error AuthorRequired = Error.Validation("author", "Author is required.");

    public static readonly Error AuthorTooLong =
        Error.Validation("author", $"Author must have at most {Book.AuthorMaxLength} characters.");

    public static readonly Error InvalidIsbn =
        Error.Validation("isbn", $"ISBN must have exactly {Book.IsbnLength} digits.");

    public static readonly Error InvalidPublishedYear =
        Error.Validation("publishedYear", $"Published year must be between {Book.MinPublishedYear} and the current year.");

    public static readonly Error NotFound = Error.NotFound(description: "Book not found.");

    public static readonly Error IsbnAlreadyInUse = Error.Conflict(description: "A book with this ISBN already exists.");
}

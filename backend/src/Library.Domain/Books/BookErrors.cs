using ErrorOr;

namespace Library.Domain.Books;

public static class BookErrors
{
    public static readonly Error TitleRequired = Error.Validation("title", "Title is required.");

    public static readonly Error TitleTooLong =
        Error.Validation("title", $"Title must have at most {Book.TitleMaxLength} characters.");
}

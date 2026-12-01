using ErrorOr;

namespace Library.Domain.Books;

public sealed class Book
{
    public const int TitleMaxLength = 200;
    public const int AuthorMaxLength = 150;
    public const int IsbnLength = 13;
    public const int MinPublishedYear = 1;

    public Guid Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Author { get; private set; } = string.Empty;
    public string Isbn { get; private set; } = string.Empty;
    public int PublishedYear { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private Book()
    {
    }

    public static ErrorOr<Book> Create(string title, string author, string isbn, int publishedYear, DateTime now)
    {
        var errors = Validate(title, author, isbn, publishedYear, now);
        if (errors.Count > 0)
        {
            return errors;
        }

        return new Book
        {
            Id = Guid.CreateVersion7(),
            Title = title,
            Author = author,
            Isbn = isbn,
            PublishedYear = publishedYear,
            CreatedAt = now,
        };
    }

    public ErrorOr<Updated> Update(string title, string author, string isbn, int publishedYear, DateTime now)
    {
        var errors = Validate(title, author, isbn, publishedYear, now);
        if (errors.Count > 0)
        {
            return errors;
        }

        Title = title;
        Author = author;
        Isbn = isbn;
        PublishedYear = publishedYear;
        return Result.Updated;
    }

    private static List<Error> Validate(string title, string author, string isbn, int publishedYear, DateTime now)
    {
        var errors = new List<Error>();

        if (string.IsNullOrWhiteSpace(title))
        {
            errors.Add(BookErrors.TitleRequired);
        }
        else if (title.Length > TitleMaxLength)
        {
            errors.Add(BookErrors.TitleTooLong);
        }

        if (string.IsNullOrWhiteSpace(author))
        {
            errors.Add(BookErrors.AuthorRequired);
        }
        else if (author.Length > AuthorMaxLength)
        {
            errors.Add(BookErrors.AuthorTooLong);
        }

        if (isbn.Length != IsbnLength || !isbn.All(char.IsAsciiDigit))
        {
            errors.Add(BookErrors.InvalidIsbn);
        }

        if (publishedYear < MinPublishedYear || publishedYear > now.Year)
        {
            errors.Add(BookErrors.InvalidPublishedYear);
        }

        return errors;
    }
}

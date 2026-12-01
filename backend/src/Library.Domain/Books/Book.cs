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
        if (string.IsNullOrWhiteSpace(title))
        {
            return BookErrors.TitleRequired;
        }

        if (title.Length > TitleMaxLength)
        {
            return BookErrors.TitleTooLong;
        }

        if (string.IsNullOrWhiteSpace(author))
        {
            return BookErrors.AuthorRequired;
        }

        if (author.Length > AuthorMaxLength)
        {
            return BookErrors.AuthorTooLong;
        }

        if (isbn.Length != IsbnLength || !isbn.All(char.IsAsciiDigit))
        {
            return BookErrors.InvalidIsbn;
        }

        if (publishedYear < MinPublishedYear || publishedYear > now.Year)
        {
            return BookErrors.InvalidPublishedYear;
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
}

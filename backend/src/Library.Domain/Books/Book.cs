using ErrorOr;

namespace Library.Domain.Books;

public sealed class Book
{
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

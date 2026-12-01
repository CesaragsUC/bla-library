using Library.Domain.Books;

namespace Library.Application.Books;

public sealed record BookResponse(Guid Id, string Title, string Author, string Isbn, int PublishedYear)
{
    public static BookResponse From(Book book) =>
        new(book.Id, book.Title, book.Author, book.Isbn, book.PublishedYear);
}

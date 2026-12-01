using ErrorOr;
using Library.Domain.Books;

namespace Library.Application.Books;

public sealed class BookService(IBookRepository bookRepository)
{
    private const int MaxPageSize = 50;

    private static readonly Error InvalidPage = Error.Validation("page", "Page must be 1 or greater.");

    private static readonly Error InvalidPageSize =
        Error.Validation("pageSize", $"Page size must be between 1 and {MaxPageSize}.");

    public async Task<ErrorOr<BookPageResponse>> GetPageAsync(int page, int pageSize, CancellationToken cancellationToken)
    {
        if (page < 1)
        {
            return InvalidPage;
        }

        if (pageSize < 1 || pageSize > MaxPageSize)
        {
            return InvalidPageSize;
        }

        var books = await bookRepository.GetPageAsync(page, pageSize, cancellationToken);
        var totalCount = await bookRepository.CountAsync(cancellationToken);

        return new BookPageResponse(books.Select(BookResponse.From).ToList(), page, pageSize, totalCount);
    }

    public async Task<ErrorOr<BookResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var book = await bookRepository.GetByIdAsync(id, cancellationToken);
        if (book is null)
        {
            return BookErrors.NotFound;
        }

        return BookResponse.From(book);
    }
}

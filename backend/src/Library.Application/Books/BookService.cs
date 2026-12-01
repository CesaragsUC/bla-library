using ErrorOr;
using Library.Domain.Books;

namespace Library.Application.Books;

public sealed class BookService(IBookRepository bookRepository, TimeProvider timeProvider) : IBookService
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

    public async Task<ErrorOr<BookResponse>> CreateAsync(BookRequest request, CancellationToken cancellationToken)
    {
        if (await bookRepository.GetByIsbnAsync(request.Isbn, cancellationToken) is not null)
        {
            return BookErrors.IsbnAlreadyInUse;
        }

        var book = Book.Create(
            request.Title, request.Author, request.Isbn, request.PublishedYear, timeProvider.GetUtcNow().UtcDateTime);
        if (book.IsError)
        {
            return book.Errors;
        }

        await bookRepository.AddAsync(book.Value, cancellationToken);
        return BookResponse.From(book.Value);
    }

    public async Task<ErrorOr<Updated>> UpdateAsync(Guid id, BookRequest request, CancellationToken cancellationToken)
    {
        var book = await bookRepository.GetByIdAsync(id, cancellationToken);
        if (book is null)
        {
            return BookErrors.NotFound;
        }

        var bookWithSameIsbn = await bookRepository.GetByIsbnAsync(request.Isbn, cancellationToken);
        if (bookWithSameIsbn is not null && bookWithSameIsbn.Id != id)
        {
            return BookErrors.IsbnAlreadyInUse;
        }

        var updated = book.Update(
            request.Title, request.Author, request.Isbn, request.PublishedYear, timeProvider.GetUtcNow().UtcDateTime);
        if (updated.IsError)
        {
            return updated.Errors;
        }

        await bookRepository.UpdateAsync(book, cancellationToken);
        return Result.Updated;
    }

    public async Task<ErrorOr<Deleted>> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var book = await bookRepository.GetByIdAsync(id, cancellationToken);
        if (book is null)
        {
            return BookErrors.NotFound;
        }

        await bookRepository.DeleteAsync(book, cancellationToken);
        return Result.Deleted;
    }
}

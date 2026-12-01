using ErrorOr;

namespace Library.Application.Books;

public interface IBookService
{
    Task<ErrorOr<BookPageResponse>> GetPageAsync(int page, int pageSize, CancellationToken cancellationToken);

    Task<ErrorOr<BookResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<ErrorOr<BookResponse>> CreateAsync(BookRequest request, CancellationToken cancellationToken);

    Task<ErrorOr<Updated>> UpdateAsync(Guid id, BookRequest request, CancellationToken cancellationToken);

    Task<ErrorOr<Deleted>> DeleteAsync(Guid id, CancellationToken cancellationToken);
}

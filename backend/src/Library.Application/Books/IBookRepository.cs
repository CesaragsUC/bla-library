using Library.Domain.Books;

namespace Library.Application.Books;

public interface IBookRepository
{
    Task<IReadOnlyList<Book>> GetPageAsync(int page, int pageSize, CancellationToken cancellationToken);

    Task<int> CountAsync(CancellationToken cancellationToken);

    Task<Book?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
}

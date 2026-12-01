using Library.Application.Books;
using Library.Domain.Books;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Persistence;

public sealed class BookRepository(LibraryDbContext dbContext) : IBookRepository
{
    public async Task<IReadOnlyList<Book>> GetPageAsync(int page, int pageSize, CancellationToken cancellationToken) =>
        await dbContext.Books
            .AsNoTracking()
            .OrderBy(book => book.Title)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

    public Task<int> CountAsync(CancellationToken cancellationToken) =>
        dbContext.Books.CountAsync(cancellationToken);

    public Task<Book?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.Books.FirstOrDefaultAsync(book => book.Id == id, cancellationToken);

    public Task<Book?> GetByIsbnAsync(string isbn, CancellationToken cancellationToken) =>
        dbContext.Books.FirstOrDefaultAsync(book => book.Isbn == isbn, cancellationToken);

    public async Task AddAsync(Book book, CancellationToken cancellationToken)
    {
        dbContext.Books.Add(book);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Book book, CancellationToken cancellationToken)
    {
        dbContext.Books.Update(book);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Book book, CancellationToken cancellationToken)
    {
        dbContext.Books.Remove(book);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}

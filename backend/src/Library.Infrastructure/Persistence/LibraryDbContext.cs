using Library.Domain.Books;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Persistence;

public sealed class LibraryDbContext(DbContextOptions<LibraryDbContext> options) : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>(entity =>
        {
            entity.Property(book => book.Title).HasMaxLength(Book.TitleMaxLength);
            entity.Property(book => book.Author).HasMaxLength(Book.AuthorMaxLength);
            entity.Property(book => book.Isbn).HasMaxLength(Book.IsbnLength);
            entity.HasIndex(book => book.Isbn).IsUnique();
        });
    }
}

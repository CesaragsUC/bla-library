using Library.Domain.Books;
using Library.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Persistence;

public sealed class LibraryDbContext(DbContextOptions<LibraryDbContext> options) : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();

    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>(entity =>
        {
            entity.Property(book => book.Title).HasMaxLength(Book.TitleMaxLength);
            entity.Property(book => book.Author).HasMaxLength(Book.AuthorMaxLength);
            entity.Property(book => book.Isbn).HasMaxLength(Book.IsbnLength);
            entity.HasIndex(book => book.Isbn).IsUnique();
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(user => user.Name).HasMaxLength(User.NameMaxLength);
            entity.Property(user => user.Email).HasMaxLength(User.EmailMaxLength);
            entity.HasIndex(user => user.Email).IsUnique();
            entity.Property(user => user.Role).HasConversion<string>();
        });
    }
}

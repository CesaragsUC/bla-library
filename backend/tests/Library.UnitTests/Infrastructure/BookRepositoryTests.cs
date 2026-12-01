using Library.Domain.Books;
using Library.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Library.UnitTests.Infrastructure;

public sealed class BookRepositoryTests : IDisposable
{
    private static readonly DateTime Now = new(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);

    private readonly TestDatabase _database = new();

    public void Dispose() => _database.Dispose();

    [Fact]
    public async Task Add_SavesTheBook()
    {
        var book = CreateBook("Dom Casmurro", "9788535902044");

        await Repository().AddAsync(book, CancellationToken.None);

        var saved = await Repository().GetByIdAsync(book.Id, CancellationToken.None);
        Assert.NotNull(saved);
        Assert.Equal("Dom Casmurro", saved.Title);
        Assert.Equal("Machado de Assis", saved.Author);
        Assert.Equal("9788535902044", saved.Isbn);
        Assert.Equal(1899, saved.PublishedYear);
        Assert.Equal(Now, saved.CreatedAt);
    }

    [Fact]
    public async Task Add_WhenIsbnAlreadyExists_Throws()
    {
        await Repository().AddAsync(CreateBook("Dom Casmurro", "9788535902044"), CancellationToken.None);

        await Assert.ThrowsAsync<DbUpdateException>(() =>
            Repository().AddAsync(CreateBook("Another title", "9788535902044"), CancellationToken.None));
    }

    [Fact]
    public async Task GetByIsbn_ReturnsTheBookWithThatIsbn()
    {
        await Repository().AddAsync(CreateBook("Dom Casmurro", "9788535902044"), CancellationToken.None);
        await Repository().AddAsync(CreateBook("Quincas Borba", "9788572326972"), CancellationToken.None);

        var book = await Repository().GetByIsbnAsync("9788572326972", CancellationToken.None);

        Assert.Equal("Quincas Borba", book?.Title);
    }

    [Fact]
    public async Task GetPage_ReturnsTheBooksOfThePageOrderedByTitle()
    {
        await Repository().AddAsync(CreateBook("Quincas Borba", "9788572326972"), CancellationToken.None);
        await Repository().AddAsync(CreateBook("Dom Casmurro", "9788535902044"), CancellationToken.None);
        await Repository().AddAsync(CreateBook("Helena", "9788572327009"), CancellationToken.None);

        var firstPage = await Repository().GetPageAsync(1, 2, CancellationToken.None);
        var secondPage = await Repository().GetPageAsync(2, 2, CancellationToken.None);

        Assert.Equal(new[] { "Dom Casmurro", "Helena" }, firstPage.Select(book => book.Title));
        Assert.Equal(new[] { "Quincas Borba" }, secondPage.Select(book => book.Title));
    }

    [Fact]
    public async Task GetPage_WithAHugePageNumber_ReturnsNoBooks()
    {
        await Repository().AddAsync(CreateBook("Dom Casmurro", "9788535902044"), CancellationToken.None);

        // (page - 1) * pageSize no longer fits in an int.
        var books = await Repository().GetPageAsync(int.MaxValue, 50, CancellationToken.None);

        Assert.Empty(books);
    }

    [Fact]
    public async Task Count_ReturnsHowManyBooksExist()
    {
        await Repository().AddAsync(CreateBook("Dom Casmurro", "9788535902044"), CancellationToken.None);
        await Repository().AddAsync(CreateBook("Quincas Borba", "9788572326972"), CancellationToken.None);

        var count = await Repository().CountAsync(CancellationToken.None);

        Assert.Equal(2, count);
    }

    [Fact]
    public async Task Update_SavesTheChanges()
    {
        var book = CreateBook("Dom Casmurro", "9788535902044");
        await Repository().AddAsync(book, CancellationToken.None);

        var repository = Repository();
        var loaded = await repository.GetByIdAsync(book.Id, CancellationToken.None);
        loaded!.Update("Dom Casmurro (illustrated)", "Machado de Assis", "9788535902044", 1899, Now);
        await repository.UpdateAsync(loaded, CancellationToken.None);

        var saved = await Repository().GetByIdAsync(book.Id, CancellationToken.None);
        Assert.Equal("Dom Casmurro (illustrated)", saved?.Title);
    }

    [Fact]
    public async Task Delete_RemovesTheBook()
    {
        var book = CreateBook("Dom Casmurro", "9788535902044");
        await Repository().AddAsync(book, CancellationToken.None);

        var repository = Repository();
        var loaded = await repository.GetByIdAsync(book.Id, CancellationToken.None);
        await repository.DeleteAsync(loaded!, CancellationToken.None);

        Assert.Null(await Repository().GetByIdAsync(book.Id, CancellationToken.None));
    }

    private BookRepository Repository() => new(_database.CreateDbContext());

    private static Book CreateBook(string title, string isbn) =>
        Book.Create(title, "Machado de Assis", isbn, 1899, Now).Value;
}

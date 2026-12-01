using Library.Application.Books;
using Library.Domain.Books;
using NSubstitute;

namespace Library.UnitTests.Application;

public class BookServiceTests
{
    private static readonly DateTime Now = new(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);

    private readonly IBookRepository _bookRepository = Substitute.For<IBookRepository>();

    [Fact]
    public async Task GetPage_ReturnsTheBooksOfThePageAndTheTotalCount()
    {
        var book = CreateBook();
        _bookRepository.GetPageAsync(2, 10, Arg.Any<CancellationToken>()).Returns([book]);
        _bookRepository.CountAsync(Arg.Any<CancellationToken>()).Returns(11);

        var result = await Service().GetPageAsync(2, 10, CancellationToken.None);

        Assert.False(result.IsError);
        var item = Assert.Single(result.Value.Items);
        Assert.Equal(book.Id, item.Id);
        Assert.Equal("Dom Casmurro", item.Title);
        Assert.Equal(2, result.Value.Page);
        Assert.Equal(10, result.Value.PageSize);
        Assert.Equal(11, result.Value.TotalCount);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task GetPage_WithPageLessThan1_ReturnsPageError(int page)
    {
        var result = await Service().GetPageAsync(page, 10, CancellationToken.None);

        ErrorAssert.HasValidationError(result, "page");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(51)]
    public async Task GetPage_WithPageSizeOutOf1To50_ReturnsPageSizeError(int pageSize)
    {
        var result = await Service().GetPageAsync(1, pageSize, CancellationToken.None);

        ErrorAssert.HasValidationError(result, "pageSize");
    }

    [Fact]
    public async Task GetPage_WithPageSizeEqualTo50_ReturnsThePage()
    {
        var result = await Service().GetPageAsync(1, 50, CancellationToken.None);

        Assert.False(result.IsError);
    }

    [Fact]
    public async Task GetById_WhenBookExists_ReturnsTheBook()
    {
        var book = CreateBook();
        _bookRepository.GetByIdAsync(book.Id, Arg.Any<CancellationToken>()).Returns(book);

        var result = await Service().GetByIdAsync(book.Id, CancellationToken.None);

        Assert.False(result.IsError);
        Assert.Equal(book.Id, result.Value.Id);
        Assert.Equal("Dom Casmurro", result.Value.Title);
    }

    [Fact]
    public async Task GetById_WhenBookDoesNotExist_ReturnsNotFound()
    {
        var result = await Service().GetByIdAsync(Guid.NewGuid(), CancellationToken.None);

        Assert.Equal(BookErrors.NotFound, result.FirstError);
    }

    [Fact]
    public async Task Create_WithValidData_AddsTheBook()
    {
        var result = await Service().CreateAsync(ValidRequest(), CancellationToken.None);

        Assert.False(result.IsError);
        Assert.Equal("Dom Casmurro", result.Value.Title);
        await _bookRepository.Received(1).AddAsync(
            Arg.Is<Book>(book => book.Id == result.Value.Id && book.Isbn == "9788535902044" && book.CreatedAt == Now),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Create_WithInvalidData_ReturnsErrorsAndAddsNothing()
    {
        var result = await Service().CreateAsync(ValidRequest() with { Title = "" }, CancellationToken.None);

        ErrorAssert.HasValidationError(result, "title");
        await _bookRepository.DidNotReceiveWithAnyArgs().AddAsync(default!, default);
    }

    [Fact]
    public async Task Create_WhenIsbnAlreadyExists_ReturnsConflict()
    {
        _bookRepository.GetByIsbnAsync("9788535902044", Arg.Any<CancellationToken>()).Returns(CreateBook());

        var result = await Service().CreateAsync(ValidRequest(), CancellationToken.None);

        Assert.Equal(BookErrors.IsbnAlreadyInUse, result.FirstError);
        await _bookRepository.DidNotReceiveWithAnyArgs().AddAsync(default!, default);
    }

    [Fact]
    public async Task Update_WithValidData_SavesTheChanges()
    {
        var book = CreateBook();
        _bookRepository.GetByIdAsync(book.Id, Arg.Any<CancellationToken>()).Returns(book);

        var result = await Service().UpdateAsync(book.Id, ValidRequest() with { Title = "Quincas Borba" }, CancellationToken.None);

        Assert.False(result.IsError);
        Assert.Equal("Quincas Borba", book.Title);
        await _bookRepository.Received(1).UpdateAsync(book, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Update_WhenBookDoesNotExist_ReturnsNotFound()
    {
        var result = await Service().UpdateAsync(Guid.NewGuid(), ValidRequest(), CancellationToken.None);

        Assert.Equal(BookErrors.NotFound, result.FirstError);
        await _bookRepository.DidNotReceiveWithAnyArgs().UpdateAsync(default!, default);
    }

    [Fact]
    public async Task Update_WithInvalidData_ReturnsErrorsAndSavesNothing()
    {
        var book = CreateBook();
        _bookRepository.GetByIdAsync(book.Id, Arg.Any<CancellationToken>()).Returns(book);

        var result = await Service().UpdateAsync(book.Id, ValidRequest() with { Title = "" }, CancellationToken.None);

        ErrorAssert.HasValidationError(result, "title");
        await _bookRepository.DidNotReceiveWithAnyArgs().UpdateAsync(default!, default);
    }

    [Fact]
    public async Task Update_WhenIsbnBelongsToAnotherBook_ReturnsConflict()
    {
        var book = CreateBook();
        _bookRepository.GetByIdAsync(book.Id, Arg.Any<CancellationToken>()).Returns(book);
        _bookRepository.GetByIsbnAsync("9788572326972", Arg.Any<CancellationToken>())
            .Returns(CreateBook(isbn: "9788572326972"));

        var result = await Service().UpdateAsync(book.Id, ValidRequest() with { Isbn = "9788572326972" }, CancellationToken.None);

        Assert.Equal(BookErrors.IsbnAlreadyInUse, result.FirstError);
        await _bookRepository.DidNotReceiveWithAnyArgs().UpdateAsync(default!, default);
    }

    [Fact]
    public async Task Update_WhenIsbnIsUnchanged_SavesTheChanges()
    {
        var book = CreateBook();
        _bookRepository.GetByIdAsync(book.Id, Arg.Any<CancellationToken>()).Returns(book);
        _bookRepository.GetByIsbnAsync(book.Isbn, Arg.Any<CancellationToken>()).Returns(book);

        var result = await Service().UpdateAsync(book.Id, ValidRequest() with { PublishedYear = 1900 }, CancellationToken.None);

        Assert.False(result.IsError);
        await _bookRepository.Received(1).UpdateAsync(book, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Delete_WhenBookExists_DeletesTheBook()
    {
        var book = CreateBook();
        _bookRepository.GetByIdAsync(book.Id, Arg.Any<CancellationToken>()).Returns(book);

        var result = await Service().DeleteAsync(book.Id, CancellationToken.None);

        Assert.False(result.IsError);
        await _bookRepository.Received(1).DeleteAsync(book, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Delete_WhenBookDoesNotExist_ReturnsNotFound()
    {
        var result = await Service().DeleteAsync(Guid.NewGuid(), CancellationToken.None);

        Assert.Equal(BookErrors.NotFound, result.FirstError);
        await _bookRepository.DidNotReceiveWithAnyArgs().DeleteAsync(default!, default);
    }

    private BookService Service() => new(_bookRepository, new FakeTimeProvider(Now));

    private static BookRequest ValidRequest() => new("Dom Casmurro", "Machado de Assis", "9788535902044", 1899);

    private static Book CreateBook(string isbn = "9788535902044") =>
        Book.Create("Dom Casmurro", "Machado de Assis", isbn, 1899, Now).Value;
}

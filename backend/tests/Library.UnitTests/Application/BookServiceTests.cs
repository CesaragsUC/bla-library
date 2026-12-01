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

    private BookService Service() => new(_bookRepository, new FakeTimeProvider(Now));

    private static BookRequest ValidRequest() => new("Dom Casmurro", "Machado de Assis", "9788535902044", 1899);

    private static Book CreateBook(string isbn = "9788535902044") =>
        Book.Create("Dom Casmurro", "Machado de Assis", isbn, 1899, Now).Value;
}

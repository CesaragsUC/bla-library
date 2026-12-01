using ErrorOr;
using Library.API.Controllers;
using Library.Application.Books;
using Library.Domain.Books;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;

namespace Library.UnitTests.API;

public class BooksControllerTests
{
    private readonly IBookService _bookService = Substitute.For<IBookService>();

    [Fact]
    public async Task GetPage_ReturnsOkWithThePage()
    {
        var page = new BookPageResponse([Book()], 2, 10, 11);
        _bookService.GetPageAsync(2, 10, Arg.Any<CancellationToken>()).Returns(page);

        var result = await Controller().GetPage(2, 10, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Same(page, ok.Value);
    }

    [Fact]
    public async Task GetPage_WhenThePageIsInvalid_ReturnsBadRequestWithTheField()
    {
        _bookService.GetPageAsync(0, 10, Arg.Any<CancellationToken>())
            .Returns(Error.Validation("page", "Page must be 1 or greater."));

        var result = await Controller().GetPage(0, 10, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        var problem = Assert.IsType<ValidationProblemDetails>(badRequest.Value);
        Assert.Equal("page", Assert.Single(problem.Errors).Key);
    }

    [Fact]
    public async Task GetById_WhenBookExists_ReturnsOkWithTheBook()
    {
        var book = Book();
        _bookService.GetByIdAsync(book.Id, Arg.Any<CancellationToken>()).Returns(book);

        var result = await Controller().GetById(book.Id, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Same(book, ok.Value);
    }

    [Fact]
    public async Task GetById_WhenBookDoesNotExist_ReturnsNotFoundWithTheMessage()
    {
        _bookService.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns(BookErrors.NotFound);

        var result = await Controller().GetById(Guid.NewGuid(), CancellationToken.None);

        var notFound = Assert.IsType<ObjectResult>(result);
        Assert.Equal(StatusCodes.Status404NotFound, notFound.StatusCode);
        Assert.Equal("Book not found.", Assert.IsType<ProblemDetails>(notFound.Value).Title);
    }

    private BooksController Controller() => new(_bookService);

    private static BookResponse Book() =>
        new(Guid.NewGuid(), "Clean Code", "Robert C. Martin", "9780132350884", 2008);
}

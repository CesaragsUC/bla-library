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

    [Fact]
    public async Task Create_ReturnsCreatedWithTheBookAndWhereToFindIt()
    {
        var request = Request();
        var book = Book();
        _bookService.CreateAsync(request, Arg.Any<CancellationToken>()).Returns(book);

        var result = await Controller().Create(request, CancellationToken.None);

        var created = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(nameof(BooksController.GetById), created.ActionName);
        Assert.Equal(book.Id, created.RouteValues!["id"]);
        Assert.Same(book, created.Value);
    }

    [Fact]
    public async Task Create_WithInvalidFields_ReturnsBadRequestWithEveryField()
    {
        _bookService.CreateAsync(Arg.Any<BookRequest>(), Arg.Any<CancellationToken>())
            .Returns(new List<Error> { BookErrors.TitleRequired, BookErrors.InvalidIsbn });

        var result = await Controller().Create(Request(), CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        var problem = Assert.IsType<ValidationProblemDetails>(badRequest.Value);
        Assert.Equal(["isbn", "title"], problem.Errors.Keys.Order());
    }

    [Fact]
    public async Task Create_WhenIsbnIsAlreadyInUse_ReturnsConflict()
    {
        _bookService.CreateAsync(Arg.Any<BookRequest>(), Arg.Any<CancellationToken>())
            .Returns(BookErrors.IsbnAlreadyInUse);

        var result = await Controller().Create(Request(), CancellationToken.None);

        var conflict = Assert.IsType<ObjectResult>(result);
        Assert.Equal(StatusCodes.Status409Conflict, conflict.StatusCode);
    }

    [Fact]
    public async Task Update_ReturnsNoContent()
    {
        var id = Guid.NewGuid();
        var request = Request();
        _bookService.UpdateAsync(id, request, Arg.Any<CancellationToken>()).Returns(Result.Updated);

        var result = await Controller().Update(id, request, CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
        await _bookService.Received().UpdateAsync(id, request, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Update_WhenBookDoesNotExist_ReturnsNotFound()
    {
        _bookService.UpdateAsync(Arg.Any<Guid>(), Arg.Any<BookRequest>(), Arg.Any<CancellationToken>())
            .Returns(BookErrors.NotFound);

        var result = await Controller().Update(Guid.NewGuid(), Request(), CancellationToken.None);

        var notFound = Assert.IsType<ObjectResult>(result);
        Assert.Equal(StatusCodes.Status404NotFound, notFound.StatusCode);
    }

    [Fact]
    public async Task Delete_ReturnsNoContent()
    {
        var id = Guid.NewGuid();
        _bookService.DeleteAsync(id, Arg.Any<CancellationToken>()).Returns(Result.Deleted);

        var result = await Controller().Delete(id, CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
        await _bookService.Received().DeleteAsync(id, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Delete_WhenBookDoesNotExist_ReturnsNotFound()
    {
        _bookService.DeleteAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns(BookErrors.NotFound);

        var result = await Controller().Delete(Guid.NewGuid(), CancellationToken.None);

        var notFound = Assert.IsType<ObjectResult>(result);
        Assert.Equal(StatusCodes.Status404NotFound, notFound.StatusCode);
    }

    private BooksController Controller() => new(_bookService);

    private static BookRequest Request() => new("Clean Code", "Robert C. Martin", "9780132350884", 2008);

    private static BookResponse Book() =>
        new(Guid.NewGuid(), "Clean Code", "Robert C. Martin", "9780132350884", 2008);
}

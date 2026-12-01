using Library.Application.Books;
using Microsoft.AspNetCore.Mvc;

namespace Library.API.Controllers;

[Route("api/books")]
public sealed class BooksController(IBookService bookService) : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetPage(
        int page = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var result = await bookService.GetPageAsync(page, pageSize, cancellationToken);
        return result.IsError ? Problem(result.Errors) : Ok(result.Value);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await bookService.GetByIdAsync(id, cancellationToken);
        return result.IsError ? Problem(result.Errors) : Ok(result.Value);
    }
}

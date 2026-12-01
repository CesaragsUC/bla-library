using Library.Application.Books;
using Library.Domain.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library.API.Controllers;

[Authorize]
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

    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Admin))]
    public async Task<IActionResult> Create(BookRequest request, CancellationToken cancellationToken)
    {
        var result = await bookService.CreateAsync(request, cancellationToken);
        return result.IsError
            ? Problem(result.Errors)
            : CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, result.Value);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    public async Task<IActionResult> Update(Guid id, BookRequest request, CancellationToken cancellationToken)
    {
        var result = await bookService.UpdateAsync(id, request, cancellationToken);
        return result.IsError ? Problem(result.Errors) : NoContent();
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await bookService.DeleteAsync(id, cancellationToken);
        return result.IsError ? Problem(result.Errors) : NoContent();
    }
}

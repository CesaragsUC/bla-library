namespace Library.Application.Books;

public sealed record BookPageResponse(IReadOnlyList<BookResponse> Items, int Page, int PageSize, int TotalCount);

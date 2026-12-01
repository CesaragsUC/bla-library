# Generative AI tools

The task: generate a RESTful API for a simple task management system. Each task has a title, a description, a
status and a due date, and belongs to a user. I used Claude Code.

## The prompt

```markdown
Build a RESTful API for a simple task management system in .NET 10, test-first.

## Context
- Follow the architecture and conventions of `backend/` in this repository: Domain, Application,
  Infrastructure and API projects, one folder per feature (read `Books/` as the example), ErrorOr
  results, primary constructors, one repository per aggregate, a CancellationToken on every async
  call, and controllers that turn errors into ProblemDetails through `ApiControllerBase`.
- A User already exists in the real system. Add only a minimal `User` (Id, Email) so the foreign
  key exists, and seed two demo users in development. Don't build sign-up or login.
- Requests carry a JWT bearer token, and the user id is its `sub` claim. Read the issuer, audience
  and signing key from configuration.
- Use SQLite through EF Core with one migration, so it runs without Docker.
- Don't add MediatR, AutoMapper, a generic repository or anything this prompt doesn't ask for.

## Task
- Id (Guid), Title (required, up to 200 characters), Description (optional, up to 2,000), Status
  (Todo, InProgress or Done; a new task starts as Todo), DueDate (optional DateOnly), UserId,
  CreatedAt and UpdatedAt.
- JSON uses camelCase (`dueDate`), and `status` is a string such as `"Done"`.

## Endpoints (signed-in users only)
- `GET /api/tasks?status=Done&page=1&pageSize=20`: only the caller's tasks, soonest due date
  first, tasks without a date last.
- `GET /api/tasks/{id}`
- `POST /api/tasks`: 201 with the Location header.
- `PUT /api/tasks/{id}`: 204.
- `DELETE /api/tasks/{id}`: 204.

## Rules
- A user only sees and changes their own tasks. Someone else's task answers 404, not 403, so the
  API doesn't reveal which ids exist.
- The owner always comes from the token, never from the request body.
- On create, DueDate can't be before today (UTC, through TimeProvider). On update, a past DueDate
  is only rejected when it changed, so an overdue task can still be edited.
- Invalid input answers 400 with the field names, including an unknown status. Never a 500.
- `page` starts at 1 and `pageSize` goes from 1 to 100. Anything else is a 400.

## How to work
1. Tests first (xUnit and NSubstitute): the domain rules, the service (ownership, not found,
   validation) and the status code of each endpoint. Then the code that makes them pass.
2. Done means `dotnet build` with no warnings and every test green.
3. When something is ambiguous, pick the simplest option and list your assumptions at the end.
```

Why it is written this way:

- **It points to real code** (`Books/`) instead of describing a style in words, so the AI copies a pattern that
  already works.
- **It states the rules an AI would otherwise guess**: 404 for someone else's task, the owner from the token, an
  overdue task that can still be edited, an unknown status that is a 400 and not a 500.
- **It says what not to add.** MediatR, AutoMapper and a generic repository are the usual extras.
- **It gives a definition of done the tool can check by itself**: no warnings, all tests green.
- **It asks for the assumptions**, so the AI's guesses become a list to review instead of hidden decisions.

## The output

Claude Code created four projects and 68 tests, covering the domain, the service, the controller, route access and
the repository. The repository tests run against an in-memory SQLite with the real migration. The full code is not
part of this repository; these excerpts show the main decisions.

The domain checks the due date only when it changes:

```csharp
public ErrorOr<Updated> Update(string title, string? description, TaskItemStatus status, DateOnly? dueDate, DateTime now)
{
    var errors = Validate(title, description);

    // Only a changed due date is checked, so an overdue task can still be edited.
    if (dueDate != DueDate && IsBeforeToday(dueDate, now))
    {
        errors.Add(TaskErrors.DueDateBeforeToday);
    }

    if (errors.Count > 0)
    {
        return errors;
    }

    Title = title;
    Description = description;
    Status = status;
    DueDate = dueDate;
    UpdatedAt = now;
    return Result.Updated;
}
```

The service treats someone else's task as missing:

```csharp
// Someone else's task is treated as missing (404, not 403), so the API never reveals which ids exist.
private async Task<TaskItem?> FindTaskOfUserAsync(Guid userId, Guid id, CancellationToken cancellationToken)
{
    var task = await taskRepository.GetByIdAsync(id, cancellationToken);
    return task?.UserId == userId ? task : null;
}
```

The owner comes only from the token. The create request has no `userId` and no `status`:

```csharp
public sealed record CreateTaskRequest(string Title, string? Description, DateOnly? DueDate);

[Authorize]
[Route("api/tasks")]
public sealed class TasksController(ITaskService taskService) : ApiControllerBase
{
    // The owner always comes from the token, never from the request.
    private Guid UserId => Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);

    [HttpPost]
    public async Task<IActionResult> Create(CreateTaskRequest request, CancellationToken cancellationToken)
    {
        var result = await taskService.CreateAsync(UserId, request, cancellationToken);
        return result.IsError
            ? Problem(result.Errors)
            : CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, result.Value);
    }

    // GetPage, GetById, Update and Delete follow the same shape.
}
```

One of the tests:

```csharp
[Fact]
public async Task Update_WhenTaskIsAnotherUsers_ReturnsNotFoundAndChangesNothing()
{
    var task = CreateTask(OtherUserId);
    _taskRepository.GetByIdAsync(task.Id, Arg.Any<CancellationToken>()).Returns(task);

    var result = await Service().UpdateAsync(UserId, task.Id, ValidUpdateRequest(), CancellationToken.None);

    Assert.Equal(TaskErrors.NotFound, result.FirstError);
    Assert.Equal("Pay the electricity bill", task.Title);
    await _taskRepository.DidNotReceiveWithAnyArgs().UpdateAsync(default!, default);
}
```

## How I validated it

1. I read every file against the prompt.
2. I rebuilt it and ran the tests myself instead of trusting the AI's report: 0 warnings, 68 of 68 tests passing.
3. I ran the API and called it as two users from a script: 44 checks, all passing.

| Area | What was tried | Answer |
|---|---|---|
| Authentication | no token, expired, signed with another key, another audience, unsigned (`alg: none`) | 401 |
| Ownership | user B reads, edits or deletes user A's task | 404 |
| Ownership | a `userId` sent in the body | ignored |
| Validation | blank title, 201 characters, due date yesterday, impossible date, unknown status (text or number), page 0, page size 101 | 400 with the field name |
| Rules | list order, today as due date, editing an overdue task, moving it to another past date | as the prompt says |

To test the overdue task I moved its due date to the past straight in the database, because the API never allows
that.

## What was corrected

All 67 tests at that point were green, but running the API showed a bug: `page=2147483647` returned the first page. The offset
`(page - 1) * pageSize` overflowed `int` into a negative number, and SQLite treats a negative offset as 0. The AI
wrote a failing test for it first, then calculated the offset in `long`:

```csharp
// In int, a huge page number overflows into a negative offset, and SQLite then returns the first page.
private static int TasksBefore(int page, int pageSize) => (int)Math.Min((page - 1L) * pageSize, int.MaxValue);
```

The lesson: green tests are not enough. Run the app and try what a real client would send.

## What I left as it is, on purpose

- **Tokens our own sign-in never issues answer 500.** This happens when the `sub` is missing or is not a Guid, or
  when the user no longer exists. The prompt assumes every token belongs to an existing user, and an attacker can't
  sign a token without the key. Checking the user on every request would cost a database call. The real answer is
  short-lived tokens that the sign-in revokes when an account is deleted.
- **A value of the wrong type** (`"dueDate": "tomorrow"`) is rejected by ASP.NET before our code. It is still a 400,
  but the field shows as `$.dueDate` and the message names an internal class. If that matters, one setting
  (`AllowInputFormatterExceptionMessages = false`) hides the message.
- **Status is case-sensitive**, so `"done"` is a 400. It is simple and predictable.

## Edge cases, authentication and validation

- **Authentication:** ASP.NET validates the token's signature, issuer, audience and expiry. The user id comes only
  from the token, and the API only returns or changes that user's tasks.
- **Validation:** the domain checks the business rules (title, description, due date). The service checks the
  request (status, page, page size). ASP.NET rejects broken JSON and wrong types.
- **Edge cases:** an overdue task stays editable, today is a valid due date, tasks without a date come last, the id
  breaks ties so pages never repeat a task, and a huge page number returns an empty page instead of the first one.

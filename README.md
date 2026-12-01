# bla-library

A small library app. Librarians manage the book catalog; members sign up, sign in and browse it.

## User story

- **As a librarian**, I want to add, edit and remove books, so that members always find what the library has.
- **As a member**, I want to create my account, sign in and browse the catalog, so that I can find books to read.

### Acceptance criteria

1. A book needs a title, an author, a 13-digit ISBN and a year that is not in the future.
2. Two books can't share the same ISBN.
3. Only librarians can add, edit or remove books.
4. Anyone can sign up, and new accounts are always members.

## Stack

- **Backend:** .NET 10, ASP.NET Core Web API, EF Core, PostgreSQL
- **Frontend:** Angular 22, Angular Material
- **Tests:** xUnit, NSubstitute

## Architecture

| Project | Responsibility |
|---|---|
| `Library.Domain` | Entities and their rules |
| `Library.Application` | Services and the interfaces they need |
| `Library.Infrastructure` | Database, repositories, password hashing and tokens |
| `Library.API` | Controllers |

Dependencies point inward: the domain depends on nothing, and the application depends only on the domain.

## API

| Method | Route | Access |
|---|---|---|
| `POST` | `/api/auth/register` | public |
| `POST` | `/api/auth/login` | public |
| `GET` | `/api/auth/me` | signed in |
| `GET` | `/api/books?page=1&pageSize=10` | signed in |
| `GET` | `/api/books/{id}` | signed in |
| `POST` | `/api/books` | librarian |
| `PUT` | `/api/books/{id}` | librarian |
| `DELETE` | `/api/books/{id}` | librarian |

## Running locally

Requirements: .NET 10 SDK, Node.js LTS and Docker.

```bash
docker compose up -d                           # database
dotnet run --project backend/src/Library.API   # API, creates the tables and demo data
cd frontend && npm install && npm start        # frontend
```

App: http://localhost:4300 (sign in with one of the demo logins below).

API docs: http://localhost:5171/swagger. Sign in with `POST /api/auth/login`, then paste the `accessToken` in **Authorize**.

### Demo logins

| Role | Email | Password |
|---|---|---|
| Librarian | `librarian@library.com` | `Librarian123` |
| Member | `member@library.com` | `Member123` |

The connection string and the JWT key in `appsettings.Development.json` are for local use only.

## Tests

```bash
dotnet test backend/Library.slnx
```

Built with TDD: each rule starts as a failing test (`test:` commit), followed by the code that makes it pass (`feat:` commit).

## Generative AI

The prompt, the generated code and how it was reviewed: [docs/genai.md](docs/genai.md).

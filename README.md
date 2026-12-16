# MyBookShelf

[![CI](https://github.com/blazej-stanisz/MCP-My-Book-Shelf/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/blazej-stanisz/MCP-My-Book-Shelf/actions/workflows/ci.yml)

A small ASP.NET Core application that presents my home book shelf: the books I own, a web page to
browse and add them, a documented REST API and a disposable PostgreSQL database that seeds itself
from scratch on every start.

## What it does

- Home page with a welcome, the database connection status and a description of the project
- MyShelf page with the books: Title, Author, Category and ISBN, plus an "Add book" button that
  opens a form in a modal window
- REST API over the same data: list, read, create, update, delete
- Swagger UI with the API documentation
- Start books inserted automatically whenever the database is empty
- Health checks for liveness and readiness
- Unit tests
- The whole stack starts with a single `docker compose up`

## Stack

| Layer | Technology |
|---|---|
| Web app | ASP.NET Core MVC, .NET 8 |
| Data | PostgreSQL 16, EF Core 8, Npgsql |
| API | ASP.NET Core controllers, Swashbuckle (OpenAPI) |
| Tests | xUnit |
| CI | GitHub Actions |
| Runtime | Docker, Docker Compose |

## Quick start

```bash
cd MyBookShelf
cp .env.example .env
docker compose up -d --build
```

| What | Address |
|---|---|
| Web app | http://localhost:8080 |
| MyShelf | http://localhost:8080/myshelf |
| Swagger UI | http://localhost:8080/swagger |
| Readiness check | http://localhost:8080/health/ready |
| PostgreSQL | localhost:5432, database `bookshelf`, user `app` |

Stop the stack with `docker compose down`. The database keeps no volume, so a new database
container starts empty and the app inserts the start books again.

## Books

The database is filled on start-up whenever the `books` table is empty. The seed keeps nine books.
The ISBN of each book points to one Polish edition (publisher and year are listed in
`MyBookShelf/WebUI/Data/BookSeedData.cs`).

| Title | Author | Category | ISBN | Edition |
|---|---|---|---|---|
| Nowy wspaniały świat | Aldous Huxley | Dystopia / Science Fiction | 9788328722941 | Muza, 2022 |
| 21 lekcji na XXI wiek | Yuval Noah Harari | Esej / Historia / Nauki społeczne | 9788308089064 | Wydawnictwo Literackie, 2026 |
| David Copperfield | Charles Dickens | Powieść klasyczna | 9788383570167 | Filia, 2023 |
| Sapiens. Od zwierząt do bogów | Yuval Noah Harari | Historia / Popularnonaukowa | 9788308083697 | Wydawnictwo Literackie, 2024 |
| Homo deus. Krótka historia jutra | Yuval Noah Harari | Popularnonaukowa / Futurologia | 9788308088456 | Wydawnictwo Literackie, 2026 |
| Opowieść o dwóch miastach | Charles Dickens | Powieść historyczna | 9788382025705 | Zysk i S-ka, 2022 |
| Oliver Twist | Charles Dickens | Powieść społeczno-obyczajowa | 9788382890938 | Świat Książki, 2024 |
| Pani Bovary | Gustave Flaubert | Powieść obyczajowa | 9788367948036 | Officyna, 2024 |
| Stoner | John Williams | Powieść obyczajowa | 9788396674821 | Filtry, 2023 |

## Tests

```bash
dotnet test MyBookShelf/UnitTests/UnitTests.csproj
```

The command runs from the repository root and executes 52 test cases. They need no database and no
network.

## API

| Method | Path | Result |
|---|---|---|
| GET | `/api/books` | list of books |
| GET | `/api/books/{id}` | single book or 404 |
| POST | `/api/books` | 201 with the created book |
| PUT | `/api/books/{id}` | 204 or 404 |
| DELETE | `/api/books/{id}` | 204 or 404 |

```bash
curl -X POST http://localhost:8080/api/books \
  -H "Content-Type: application/json" \
  -d '{"title":"Stoner","author":"John Williams","category":"Powieść obyczajowa","isbn":"9788396674821"}'
```

`isbn` is optional. When given, it must be a valid ISBN-10 or ISBN-13; hyphens and spaces are
removed before it is stored.

## Notes

- The database container has no volume, so data is lost on restart, on a new database container and
  in the cloud when the app scales to zero.
- The API, Swagger UI and the pages are public. This is a demo with disposable data.
- The schema is created on startup with `EnsureCreated`, so there are no EF Core migrations yet.

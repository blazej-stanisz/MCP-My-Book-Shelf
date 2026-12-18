# MyBookShelf

[![CI](https://github.com/blazej-stanisz/MCP-My-Book-Shelf/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/blazej-stanisz/MCP-My-Book-Shelf/actions/workflows/ci.yml)
[![CD](https://github.com/blazej-stanisz/MCP-My-Book-Shelf/actions/workflows/cd.yml/badge.svg?branch=main)](https://github.com/blazej-stanisz/MCP-My-Book-Shelf/actions/workflows/cd.yml)

A small ASP.NET Core application that presents my home book shelf: the books I own, a web page to
browse and add them, a documented REST API, MCP servers for AI clients (a local stdio host and a
standalone HTTP server) and a disposable PostgreSQL database that seeds itself from scratch on every
start.

## Live environment

| What | Address |
|---|---|
| Application | https://ca-mybookshelf-dev.ashywave-e3fe58ca.polandcentral.azurecontainerapps.io |
| MyShelf | https://ca-mybookshelf-dev.ashywave-e3fe58ca.polandcentral.azurecontainerapps.io/myshelf |
| Swagger UI | https://ca-mybookshelf-dev.ashywave-e3fe58ca.polandcentral.azurecontainerapps.io/swagger |
| MCP guide | https://ca-mybookshelf-dev.ashywave-e3fe58ca.polandcentral.azurecontainerapps.io/mcp |
| MCP endpoint | https://ca-mybookshelf-mcp.ashywave-e3fe58ca.polandcentral.azurecontainerapps.io/mcp |

The app and its PostgreSQL run as two containers of one Azure Container App in Poland Central; the
MCP server is a second Container App in the same environment. Both scale to zero, so the first
request after idle takes a few seconds and the shelf starts again from the nine seed books.

## What it does

- Home page with a welcome, the database connection status and a description of the project
- MyShelf page with the books: Title, Author, Category and ISBN, plus an "Add book" button that
  opens a form in a modal window
- REST API over the same data: list, read, create, update, delete
- Swagger UI with the API documentation
- MCP servers for AI clients: a stdio host for local tools and a standalone Streamable HTTP server
  at `/mcp`; the MCP page in the main menu lists the endpoint, client configuration and code samples
- Start books inserted automatically whenever the database is empty
- Health checks for liveness and readiness
- Unit tests
- The whole stack starts with a single `docker compose up`

## Stack

| Layer | Technology |
|---|---|
| Web app | ASP.NET Core MVC, .NET 10 |
| Data | PostgreSQL 16, EF Core 8, Npgsql |
| API | ASP.NET Core controllers, Swashbuckle (OpenAPI) |
| MCP | ModelContextProtocol 2.5.0 (.NET 10): stdio host and Streamable HTTP server (ASP.NET Core) |
| Tests | xUnit |
| CI/CD | GitHub Actions, Docker Hub, Azure OIDC |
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
| MCP page | http://localhost:8080/mcp |
| MCP endpoint | http://localhost:8081/mcp |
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

The command runs from the repository root and executes 75 test cases. They need no database and no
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

## MCP servers

The shelf is exposed to AI clients through the Model Context Protocol (package `ModelContextProtocol`
2.5.0). The tools live in the small `MyBookShelf/Mcp` class library and are served by two hosts:

| Project | Transport | How it reaches the shelf |
|---|---|---|
| `MyBookShelf/McpServer.Http` | Streamable HTTP, stateless, standalone ASP.NET Core app | HTTP calls to the REST API under `BOOKSHELF_API_URL` (default: the live Azure address) |
| `MyBookShelf/McpServer` | stdio, started by the client | HTTP calls to the REST API under `BOOKSHELF_API_URL` (default: the live Azure address) |

`MyBookShelf/Mcp` holds the API client, the models and `BookTools`. Neither host touches the database
or holds any credentials, so validation and storage stay in one place: the REST API.

| Tool | Arguments | What it does |
|---|---|---|
| `list_books` | none | all books as a JSON array |
| `get_book` | `id` | one book as JSON |
| `add_book` | `title`, `author`, `category`, optional `isbn` | adds a book and returns the stored book |
| `update_book` | `id`, `title`, `author`, `category`, optional `isbn` | replaces the fields of a book |
| `delete_book` | `id` | deletes a book |

`list_books` and `get_book` are marked read-only, `delete_book` destructive, and `update_book` and
`delete_book` idempotent, so clients can ask for confirmation before changing data. API failures
(validation errors, a missing book, an unreachable API) come back as tool errors carrying the API
message.

### HTTP server

`MyBookShelf/McpServer.Http` is a small standalone ASP.NET Core app that serves only two routes:
the stateless MCP endpoint at `POST /mcp` (JSON-RPC; answers come in the Streamable HTTP frame,
`text/event-stream` with `event: message`) and `GET /health` for the container probe. No
authentication, like the REST API.

The setup guide is a page of the web app at `/mcp`, linked as **MCP** in the main menu. It shows the
endpoint, client configuration for Hermes, VS Code, Cursor and Claude Code, and code examples in
Python, TypeScript, C# and curl, filled in with this deployment's addresses. The endpoint is built
from `Mcp:BaseUrl` (`Mcp__BaseUrl` in the environment): `appsettings.json` points at the local
compose service `http://localhost:8081`, and the CD workflow sets it to the MCP Container App FQDN,
so the page always shows the address a client should use. The API address on the page is built from
the current request.

The local compose stack starts the MCP server next to the web app with
`BOOKSHELF_API_URL=http://app:8080`; the browser reaches the endpoint at
`http://localhost:8081/mcp`. The image is built from the `MyBookShelf` context, because the server
needs the shared `Mcp` library:
`docker build --file MyBookShelf/McpServer.Http/Dockerfile MyBookShelf`. From source:
`dotnet run --project MyBookShelf/McpServer.Http`.

### Stdio host

Run it from a source checkout:

```bash
dotnet run --project MyBookShelf/McpServer
```

Client configuration (stdio transport), for example for Claude Desktop or VS Code:

```json
{
  "mcpServers": {
    "mybookshelf": {
      "command": "dotnet",
      "args": ["run", "--project", "<path-to-repo>/MyBookShelf/McpServer"]
    }
  }
}
```

The server logs to stderr because stdout carries the MCP protocol messages. Set `BOOKSHELF_API_URL`
to `http://localhost:8080` to use the local compose stack instead of Azure.

## Azure setup

No infrastructure as code. The environment was configured by hand with the Azure CLI:

| Resource | Name | Notes |
|---|---|---|
| Resource group | `rg-mybookshelf-dev` | Poland Central, next to the shared Container Apps environment in `rg-global` |
| Container App | `ca-mybookshelf-dev` | containers `web` and `db` (PostgreSQL 16 sidecar), external ingress on port 8080, 0 to 1 replica, probes on `/health` and `/health/ready` |
| Container App | `ca-mybookshelf-mcp` | container `mcp`, image `blazejs/mybookshelf_mcp`, external ingress on port 8080, 0 to 1 replica, probe on `/health`, environment variable `BOOKSHELF_API_URL` pointing at the web app; no secrets and no managed identity |
| Key Vault | `kv-bookshelf-dev-4811` | secrets `postgres-password` and `db-connection-string`, RBAC authorization |
| Managed identity | `id-bookshelf-dev` | user-assigned, role Key Vault Secrets User on the vault; the Container App reads both secrets through it |

The MCP Container App is created once, after the `blazejs/mybookshelf_mcp` image exists on Docker
Hub (the first successful CD run pushes it):

```bash
az containerapp create \
  --name ca-mybookshelf-mcp \
  --resource-group rg-mybookshelf-dev \
  --environment "$(az containerapp env show --name managedEnvironment-rgmynettestapp2-93c7 --resource-group rg-global --query id -o tsv)" \
  --image blazejs/mybookshelf_mcp:latest \
  --container-name mcp \
  --ingress external \
  --target-port 8080 \
  --min-replicas 0 \
  --max-replicas 1 \
  --cpu 0.5 \
  --memory 1Gi \
  --env-vars BOOKSHELF_API_URL=https://ca-mybookshelf-dev.ashywave-e3fe58ca.polandcentral.azurecontainerapps.io
```

Every push to `main` deploys automatically. The `CD` workflow (`.github/workflows/cd.yml`) runs the
CI workflow, builds both images (`mybookshelf_ui` and `mybookshelf_mcp`), pushes them to Docker Hub
tagged with the first 12 characters of the commit SHA and `latest`, and then calls
`.github/workflows/deploy.yml`. That workflow logs in to Azure with OIDC (no Azure credentials are
stored in GitHub), updates the `web` and `mcp` containers to the new tag (and sets `Mcp__BaseUrl` on
the `web` container from the MCP app FQDN), waits for both revisions to become ready, smoke tests
`/health/ready`, `/api/books` and the `/mcp` guide page on the web app plus `/health` and a
`tools/list` call on `/mcp` of the MCP server. The `Deploy` workflow can also be started by hand
with an existing image tag.

| Kind | Name | Used for |
|---|---|---|
| Secret | `DOCKERHUB_USERNAME`, `DOCKERHUB_TOKEN` | pushing the image to Docker Hub |
| Variable | `AZURE_CLIENT_ID`, `AZURE_TENANT_ID`, `AZURE_SUBSCRIPTION_ID` | OIDC login of the app registration `gh-mysimpleapp-deploy` |

The app registration has a federated credential for `main` in this repository and the Contributor
role on `rg-mybookshelf-dev`.

## Notes

- The database container has no volume, so data is lost on restart, on a new database container and
  in the cloud when the app scales to zero.
- The API, Swagger UI, the pages and the MCP endpoint are public and have no authentication. This is
  a demo with disposable data.
- The schema is created on startup with `EnsureCreated`, so there are no EF Core migrations yet.

# Darijapp

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker](https://docs.docker.com/get-docker/) with Docker Compose
- The Entity Framework Core CLI:
  ```
  dotnet tool install --global dotnet-ef
  ```

## 1. Start the database

Create a `.env` file based on the `.env.example` file in the root of the repo:
```
# Linux / macOS / Git Bash
cp .env.example .env
# PowerShell
Copy-Item .env.example .env
```

Then start PostgreSQL:
```
docker compose up -d
```

To stop it: `docker compose down` (add `-v` to also delete the data volume).

## 2. Connection string for the API

Use the same values as in your `.env` file:
```
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=appdb;Username=app;Password=devpassword" --project src/Api
```

## 3. Key for token generation for auth

Generate a key:
```
# Linux / macOS / Git Bash
openssl rand -base64 48
# PowerShell
[Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(48))
```

Then store it:
```
dotnet user-secrets set "Jwt:Key" "generated output" --project src/Api
```

## 4. Apply the migrations

The project has one `DbContext` per module, so each one is migrated separately:
```
dotnet ef database update --project src/Modules/Identity/Identity.Infrastructure --startup-project src/Api --context AuthDbContext
dotnet ef database update --project src/Modules/Content/Content.Infrastructure --startup-project src/Api --context TestDbContext
```

Run these again whenever you pull new migrations.

## 5. Run the API

```
dotnet run --project src/Api
```

The API listens on http://localhost:5140. Requests ready to send are in `src/Api/Api.http`.

## Adding a migration

```
dotnet ef migrations add <Name> --project src/Modules/<Module>/<Module>.Infrastructure --startup-project src/Api --context <DbContext>
```

## Running a release

Each version tag (`v0.1.0`, …) produces a GitHub Release with a `darijapp-<version>.zip` attached, containing:

- `api/`: the published API
- `migrations/`: idempotent SQL scripts, one per module

The release contains the application only. The database is infrastructure: it is set up once and kept from one release to the next.

### Prerequisites

- [ASP.NET Core 10 Runtime](https://dotnet.microsoft.com/download) (the SDK also works)
- A PostgreSQL database. For a local test, use the one from this repo: `docker compose up -d` (see section 1)

### 1. Get the release

Download the zip from the **Releases** page of the repository and extract it.

### 2. Apply the migrations

The scripts check what is already applied, so they can be run on an empty database or on an existing one, in this order:

1. `01-identity.sql`
2. `02-content.sql`

With `psql` installed:
```
psql -h localhost -U app -d appdb -f migrations/01-identity.sql
psql -h localhost -U app -d appdb -f migrations/02-content.sql
```

Or through the Docker container, from the repo folder (adjust the path to the extracted zip):
```
# Linux / macOS / Git Bash
docker compose exec -T postgres psql -U app -d appdb < path/to/migrations/01-identity.sql
docker compose exec -T postgres psql -U app -d appdb < path/to/migrations/02-content.sql
# PowerShell
Get-Content path\to\migrations\01-identity.sql -Raw | docker compose exec -T postgres psql -U app -d appdb
Get-Content path\to\migrations\02-content.sql -Raw | docker compose exec -T postgres psql -U app -d appdb
```

### 3. Configure

User secrets are only loaded in Development, and a release runs in Production, so configuration comes from environment variables. A `:` in a setting name becomes `__`.

| Variable | Value |
| --- | --- |
| `ConnectionStrings__Default` | connection string to the database |
| `Jwt__Key` | key used to sign tokens (`openssl rand -base64 48`) |
| `ASPNETCORE_URLS` | optional, defaults to `http://localhost:5000` |

```
# Linux / macOS / Git Bash
export ConnectionStrings__Default="Host=localhost;Port=5432;Database=appdb;Username=app;Password=devpassword"
export Jwt__Key="generated key"
export ASPNETCORE_URLS="http://localhost:5140"
# PowerShell
$env:ConnectionStrings__Default = "Host=localhost;Port=5432;Database=appdb;Username=app;Password=devpassword"
$env:Jwt__Key = "generated key"
$env:ASPNETCORE_URLS = "http://localhost:5140"
```

These variables only last for the current terminal.

### 4. Run

From the `api/` folder:
```
dotnet Api.dll
```

### Upgrading to a new release

1. Stop the API.
2. Replace the `api/` folder with the new one.
3. Run the new migration scripts (step 2).
4. Start the API again.

The database and its data stay in place.

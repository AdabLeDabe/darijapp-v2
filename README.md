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

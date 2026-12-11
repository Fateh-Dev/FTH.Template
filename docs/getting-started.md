# Getting started

## Prerequisites

- .NET 10 SDK (see `global.json`)
- Node.js 22+ and npm
- Docker (optional, for the full stack)

## Quick start (Docker)

```bash
cp .env.example .env          # set JWT_SIGNING_KEY to a 32+ byte secret
docker compose up -d
open http://localhost:3000
```

This starts Postgres, Redis, the API on :5000, and the web app on :3000.

## Quick start (local dev)

### 1. Database + Redis

```bash
docker compose up -d postgres redis
```

### 2. Backend

```powershell
$env:TEMPLATE_ADMIN_PASSWORD = 'Choose-A-Private-Password'
dotnet run --project .\src\TemplateApp.DbMigrator\TemplateApp.DbMigrator.csproj
dotnet run --project .\src\TemplateApp.HttpApi.Host\TemplateApp.HttpApi.Host.csproj
```

The API listens on `http://localhost:5000`. The dev JWT signing key is in
`appsettings.Development.json`; override it with the `Jwt__SigningKey`
environment variable if you want.

### 3. Frontend

```powershell
cd angular
npm install
npm start
```

Open `http://localhost:3000`. The dev environment points the API base URL at
`http://localhost:5000` (see `src/environments/environment.development.ts`).

## Tests

```bash
dotnet test TemplateApp.slnx
cd angular && npm run test:ci   # once a test runner is configured
```

## Next steps

- Read [architecture.md](./architecture.md) for layering rules.
- Read [ROADMAP.md](../ROADMAP.md) for the migration plan off the legacy renderer.

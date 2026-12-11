# Roadmap

This template ships with a clean layered backend and a half-migrated Angular
frontend. The work below converts it into a fully TypeScript-native starter.

## Done

- Layered .NET 10 backend (Domain / Application / EF / HttpApi / Host)
- SQLite + PostgreSQL provider selection via connection string
- JWT auth with strict validation, 30-min inactivity lock
- SignalR + Redis backplane with graceful dev fallback
- Angular 21 standalone shell with Material + Tailwind
- FR + ar-DZ localization with full RTL
- Central package management, Docker dev stack, CI scaffolding

## In progress

- [ ] Migrate dashboard, employees, leave, archive, messages screens out of
      the legacy renderer into typed Angular feature routes
- [ ] Replace `features/legacy/` once the last screen is migrated
- [ ] Add unit tests for `Application` services (NSubstitute) and domain
      entities (LeaveRequest state machine)
- [ ] Add integration tests for `HttpApi` via `WebApplicationFactory`
- [ ] Configure Angular test runner (`karma`/`vitest`) and add first specs

## Backlog

- [ ] OpenAPI spec generation + typed client codegen for Angular
- [ ] Health checks UI (`/health` endpoint + `AspNetCore.Diagnostics.HealthChecks`)
- [ ] Structured logging sink (Serilog or OTel exporter)
- [ ] EF Core FluentValidation pipeline in `Application`
- [ ] Background worker for `LocalEmail` dispatch
- [ ] Delete `server/GrhAdmin.Api/` once production traffic is fully on
      `HttpApi.Host` and the old SQLite file is retired

## Exit criteria for `features/legacy/`

The legacy renderer can be removed when **all** of these are true:

1. Every screen it currently renders has a typed Angular feature component.
2. Navigation is driven entirely by `app.routes.ts`.
3. No production code imports anything from `features/legacy/`.

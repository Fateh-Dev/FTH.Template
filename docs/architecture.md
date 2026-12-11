# Architecture

This document describes the layering rules, dependencies, and conventions of
`TemplateApp`. New code must respect these rules; deviations need a documented
exception.

## Layer diagram

```mermaid
flowchart TD
    Shared[Domain.Shared]
    Domain[Domain]
    Contracts[Application.Contracts]
    App[Application]
    EF[EntityFrameworkCore]
    HttpApi[HttpApi]
    Host[HttpApi.Host]
    Migrator[DbMigrator]

    Shared --> Domain
    Domain --> Contracts
    Shared --> Contracts
    Contracts --> App
    Domain --> App
    Shared --> App
    Domain --> EF
    Shared --> EF
    Contracts --> HttpApi
    App --> Host
    EF --> Host
    HttpApi --> Host
    Domain --> Host
    Shared --> Host
    EF --> Migrator
```

## Rules

1. **Domain is pure.** `TemplateApp.Domain` has zero project references and
   zero package references. No `Microsoft.AspNetCore.*`, no EF Core, no
   third-party libraries.

2. **Dependencies point inward.** `HttpApi` may reference `Application.Contracts`
   but never `Application` or `EntityFrameworkCore`. The concrete `Application`
   implementation is only composed in `HttpApi.Host`.

3. **The Host is a composition root.** `HttpApi.Host` wires everything together
   and owns infra packages (Redis, SignalR, JwtBearer) that no other layer
   needs. It must stay thin — no business logic.

4. **EF layer owns persistence packages.** `Sqlite` and `Npgsql` live in
   `EntityFrameworkCore.csproj`. The Host does not duplicate them.

5. **Typed options over string keys.** Read strongly-typed `IOptions<T>`
   objects in `Program.cs` and application services. Never call
   `Configuration["Jwt:Issuer"]` inline.

6. **Secrets never ship in `appsettings.json`.** The base `appsettings.json`
   contains only shape and defaults. Dev secrets go in
   `appsettings.Development.json` or `dotnet user-secrets`. Production reads
   from environment variables.

7. **Angular follows `core/` / `features/` / `shared/`.** Singletons live in
   `core/`, vertical feature slices in `features/`, dumb reusable components
   in `shared/`. Never import `features/*` from `shared/*`.

8. **No JavaScript in the Angular app.** All new code is TypeScript. The
   `features/legacy/` renderer is the only exception and is scheduled for
   removal (see `ROADMAP.md`).

## When to add a new layer

Don't. If you need a new namespace, add it inside an existing project. A new
`.csproj` is justified only when:

- It would have a different TFM, runtime, or test runner.
- It enforces a hard boundary that the layering rules above cannot express.
- It enables a separate deployment artifact (e.g. a worker service).

Otherwise, prefer folders over projects.

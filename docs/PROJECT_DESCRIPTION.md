# Template App — Project Description

## Purpose

Template App is a generic workspace starter for account administration, role-based access, file archiving, theme configuration, and live team updates. It is intended to become the base for later industry-specific branches. The visible starter experience is not tied to a particular business area.

## Technology

- Angular 21 frontend in `angular/`.
- ASP.NET Core 10 API using Entity Framework Core.
- SQLite or PostgreSQL database, selected from the configured database connection string.
- Redis distributed cache and SignalR Redis backplane.
- JWT bearer authentication for API and SignalR user sessions.

## Backend architecture

| Project | Responsibility |
| --- | --- |
| `TemplateApp.Domain.Shared` | Shared permission keys and constants. |
| `TemplateApp.Domain` | Domain entities and repository contracts. |
| `TemplateApp.Application.Contracts` | DTOs, application service interfaces, and realtime event contracts. |
| `TemplateApp.Application` | Application workflows, validation, permissions, and mappings. |
| `TemplateApp.EntityFrameworkCore` | EF Core context, repositories, provider selection, and migrations. |
| `TemplateApp.HttpApi` | Thin API controllers and the authenticated SignalR hub. |
| `TemplateApp.HttpApi.Host` | API startup, dependency injection, authentication, CORS, Redis, and SignalR setup. |
| `TemplateApp.DbMigrator` | Database migrations and seed data, run separately from the API. |

The Angular shell and toolbar are under `angular/src/app/layout/`. Singleton API and realtime clients are under `core/`; reusable HTML helpers are under `shared/`; archive and compatibility UI code are under `features/`. The existing screen renderer remains in `features/legacy/` while screens are migrated incrementally.

## Database provider selection

Configure `ConnectionStrings:Database` in both:

- `src/TemplateApp.HttpApi.Host/appsettings.json`
- `src/TemplateApp.DbMigrator/appsettings.json`

The same value must be used by the API and migrator. A connection string containing a `Host=` keyword selects PostgreSQL through Npgsql. Otherwise the value is treated as a SQLite connection string. For SQLite, a relative `Data Source` path is resolved under the selected application data directory. The existing legacy SQLite database is kept as the default when it is present.

Examples:

```text
Data Source=grh-admin.db
Host=localhost;Port=5432;Database=templateapp;Username=postgres;Password=change-me
```

Override the configured value in a deployment with `ConnectionStrings__Database`. Create the PostgreSQL database before running the migrator. The migrator creates and updates its tables in that database.

SQLite-specific legacy schema adoption is kept for existing SQLite installations; PostgreSQL uses the PostgreSQL branch of the initial migration.

## Main functionality

JWTs are signed by the API using the configured `Jwt:SigningKey`, and validated for issuer, audience, signature, and expiration. The browser verifies the saved token before rendering authenticated content, stores the access token in per-tab `sessionStorage`, and attaches it as a bearer token to API requests. SignalR receives the same token through its access-token factory. A manual or idle lock clears the browser token; unlock authenticates the password and receives a new token. Configure a unique signing key through deployment secrets/environment configuration; do not use the development example key in a deployed environment. Signing out clears the browser token immediately. JWT logout is client-side because the current tokens are stateless and are not blacklisted server-side; a copied token remains usable until expiry.

- **Dashboard:** generic workspace indicators for users, active accounts, roles, and archived items.
- **User administration:** create user accounts and assign roles.
- **Role access:** configure permissions for dashboard, archive, settings, user administration, and role administration.
- **Archive:** persist private files and folders, search/filter the collection, upload files, and preview images. Users see their own items and items shared with them. Owners with the `archive.share` permission can grant archive access to selected active users and revoke it later. Unowned legacy items remain stored but hidden because their original owner cannot be determined. The API limits an uploaded file to 15 MB.
- **Reusable dialogs:** themed confirmation and input dialogs replace browser-native prompts for archive and record actions. An alert dialog helper is available for consistent application notices.
- **Profile:** update name, email, phone, profile image, or password. Profile images are kept in browser-local storage in this starter.
- **Theme:** customize primary and secondary workspace colors. The toolbar uses the primary color.
- **Messaging:** authenticated users can select another active user, send persisted direct messages, and attach a file up to 10 MB. Conversation and attachment endpoints restrict access to participants; SignalR sends recipient-specific live updates.
- **Local email:** the toolbar mailbox supports inbox and sent views, searchable recipient suggestions matched by partial name or login/email, a subject, body, and one optional attachment up to 10 MB. Mail and attachments are persisted in the configured database, with participant-only access and recipient-specific SignalR updates.
- **Realtime:** notifications and archive change/file-share updates use SignalR. Local Development falls back to in-memory SignalR when Redis is unavailable; Redis supplies the cross-instance backplane.
- **Redis cache:** cache dashboard aggregates briefly and invalidate the cache when relevant records change. If Redis cache operations fail, the dashboard reads from the database.
- **Session lock:** lock manually from the profile menu or automatically after 30 minutes without activity. Unlocking requires the account password. The idle timestamp is retained for the current browser tab across reloads.

## Local startup

1. Set `TEMPLATE_ADMIN_PASSWORD` before the first database seed.
2. Set the same database connection string in both appsettings files.
3. Start Redis with `docker compose up -d redis`.
4. Run the migrator: `dotnet run --project .\src\TemplateApp.DbMigrator\TemplateApp.DbMigrator.csproj`.
5. Start the API: `dotnet run --project .\src\TemplateApp.HttpApi.Host\TemplateApp.HttpApi.Host.csproj`.
6. Start the frontend from `angular/` with `npm install` and `npm start`.

The development seed account is `admin@template-app.local`. If no password is set in Development, the existing starter password is `ChangeMe123!`; replace it before sharing or deploying the app. Production requires `TEMPLATE_ADMIN_PASSWORD` when the first administrator is created.

## Current limitations

- Automated test projects are not yet populated. Current verification is by compiling the .NET solution and building the Angular frontend.
- Some legacy employee, leave, and report API/domain code remains in the source during the transition. It is not part of the generic sidebar or generic role-permission catalog.
- The 30-minute lock is enforced by the Angular client UI. It prompts for the password again through the login API; it does not currently add server-side per-user idle-expiration state.
- Redis and PostgreSQL services must be provided by Docker or an external server. The repository only includes a Redis Compose service.

## Documentation maintenance

When adding a feature, update this file with its purpose, architecture, persistence, and operational requirements. Update `docs/USER_MANUAL.md` with the user steps for that feature.

# Parc Auto — Project Description

## Purpose

Parc Auto is a fleet and car-rental management application built from the existing Template App codebase. It manages vehicles, clients, rental contracts, fleet operations, and due-date alerts, with role-based access, private file archiving, user messaging, and live updates. The existing light appearance, configurable primary and secondary colors, toolbar, and sidebar remain the app's design system.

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

- **Fleet dashboard:** permission-scoped fleet utilization and availability, maintenance/inactive vehicle counts, contracts awaiting confirmation, returns due today or overdue, the amount paid on contracts that started this month, outstanding balances, upcoming returns, fleet alerts, and recent contracts. Availability is shown as a themed fleet-mix chart. The monthly paid figure is based on contract start date because the current model does not record individual payment dates.
- **Vehicles:** create, edit, filter, export, and retire fleet entries. Registration numbers are unique. Each record tracks category, fuel, transmission, seats, daily price, purchase price, current mileage, condition/status, and notes.
- **Clients:** maintain contact details, identity and driver-license data, and view the number of associated rental contracts. A client with rental history is retained rather than hard-deleted.
- **Demo seed data:** the migrator idempotently adds four Livan X3 Pro SUVs, four Volkswagen Tharu SUVs, one Fiat Doblo Vitré, and four sample clients when their registration/email keys are not already present. All seeded vehicles are available with zero mileage. The clients cover valid, expired, soon-to-expire, and long-valid licenses. It creates no rental contracts or fleet history and never clears user-entered rental data. Sample client email addresses use the reserved `.test` domain.
- **Rental contracts:** select an existing client and available vehicle, enter rental dates and departure mileage, price, deposit, charges, payment status, and payment method. Draft and active date ranges are checked for vehicle conflicts. The return workflow records return mileage and extra charges, marks the contract complete, updates vehicle mileage, and releases the vehicle.
- **Fleet operations:** record mileage, maintenance, consumables, insurance, and technical inspection entries with event date, next due date, amount, provider/reference, status, and notes. In-progress maintenance moves a vehicle into maintenance status. Mileage entries advance the vehicle's current odometer.
- **Maintenance and consumables:** separate workspaces show maintenance history and consumable replacement status. Per-vehicle service intervals can use mileage, elapsed months, or both; completed replacements determine the next due reading/date.
- **Insurance and inspections:** dedicated coverage workspace lists policy and technical-inspection records, references, providers, costs, and due dates.
- **Fuel tracking:** log fuel volume, cost, station, date, odometer, and full-tank status. The app calculates L/100 km between full tanks, keeps odometer readings synchronized, and exports fuel history.
- **Fleet alerts:** configurable license, insurance, inspection, maintenance, consumable, and inactivity thresholds feed the dashboard and a dedicated alert center. Alerts can be exported.
- **Cost and utilization reports:** vehicle-level total cost of ownership combines purchase price, maintenance, consumables, insurance, and fuel. Reports compare costs with recorded revenue and show rental utilization over the previous 365 days.
- **Audit history:** fleet-facing create, update, return, cancellation, and delete actions are recorded with actor, timestamp, and before/after values in a searchable action log.
- **Vehicle returns:** a dedicated returns workspace lists active rentals by due date, separates overdue, due-today, and upcoming counts, and opens one return form for odometer, additional charges, and payment received. Return processing remains protected by `contracts.return`.
- **Exports:** vehicle, client, contract, and alert lists can be exported as CSV.

JWTs are signed by the API using the configured `Jwt:SigningKey`, and validated for issuer, audience, signature, and expiration. The browser verifies the saved token before rendering authenticated content, stores the access token in per-tab `sessionStorage`, and attaches it as a bearer token to API requests. SignalR receives the same token through its access-token factory. A manual or idle lock clears the browser token; unlock authenticates the password and receives a new token. Configure a unique signing key through deployment secrets/environment configuration; do not use the development example key in a deployed environment. Signing out clears the browser token immediately. JWT logout is client-side because the current tokens are stateless and are not blacklisted server-side; a copied token remains usable until expiry.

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

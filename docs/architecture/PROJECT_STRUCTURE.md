# Project structure

This repository keeps the existing build and deployment paths while organizing the application by responsibility. The names differ from the proposed example because the backend already uses separate .NET projects and the frontend is an Angular workspace.

## Frontend

```text
angular/src/app/
├── core/
│   ├── services/              # API access
│   └── realtime.service.ts    # SignalR connection
├── shared/
│   ├── components/            # Reusable dialog host
│   ├── services/              # Dialog request API
│   └── utilities/             # HTML escaping and small shared helpers
├── layout/                    # App shell and toolbar
├── features/
│   ├── archive/               # Archive screen, archive data service
│   └── workspace/             # Authenticated workspace and feature navigation
├── app.config.ts
└── app.routes.ts
```

Angular screens use separate TypeScript, HTML, and SCSS files. The archive and dialog UI now use Angular templates and bindings. The existing workspace includes a compatibility renderer for its established pages; new feature pages should be added as standalone components under `features/` and wired through the shell/navigation.

## Backend

```text
src/
├── TemplateApp.Domain/               # Entities and repository contracts
├── TemplateApp.Application.Contracts/# DTOs and service contracts
├── TemplateApp.Application/          # Use cases and business rules
├── TemplateApp.EntityFrameworkCore/  # Persistence, provider setup, migrations
├── TemplateApp.HttpApi/              # Controllers and HTTP contracts
├── TemplateApp.HttpApi.Host/         # ASP.NET Core composition and startup
└── TemplateApp.DbMigrator/           # Database migration and seed entry point
```

The current structure follows the same domain, application, infrastructure, and API boundaries as the example. `TemplateApp.EntityFrameworkCore` is the infrastructure/persistence project, while API hosting and migration execution remain separate deployable projects.

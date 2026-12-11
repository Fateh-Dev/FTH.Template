# Changelog

All notable changes to this project are documented here.
The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added
- Central package management (`Directory.Build.props` + `Directory.Packages.props`)
- `global.json` pinning the .NET 10 SDK
- `.editorconfig` and `.gitattributes` for cross-platform consistency
- Strongly-typed options: `JwtOptions`, `CorsOptions`, `RedisOptions`
- `appsettings.Production.json` template (env-var references only)
- Docker dev stack: `docker/Dockerfile.api`, `Dockerfile.web`, `nginx.conf`
- Expanded `compose.yaml` (postgres + redis + api + web)
- `tests/` solution folder with 4 test project skeletons
- Angular `core/` structure: `api/api-client.ts`, `auth/` (service, interceptors, guard), `errors/`
- Angular `environments/` folder (contract + dev + prod + provider)
- Angular `shared/directives/escape-html.directive.ts` (typed port)
- Angular `shared/components/confirm-dialog/confirm-dialog.component.ts` (typed port)
- Real `app.routes.ts` with lazy feature routes guarded by `authGuard`
- `docs/architecture.md` with Mermaid layer diagram
- `docs/getting-started.md`
- `ROADMAP.md` (replaces `TODO.md`)
- `CHANGELOG.md`
- `.github/workflows/backend.yml` and `frontend.yml`
- `.github/pull_request_template.md`

### Changed
- `HttpApi.Host.csproj` slimmed: dropped duplicate `Sqlite` reference
  (owned by `EntityFrameworkCore`)
- `Program.cs` rewritten to bind typed options and read CORS origins from config
- `app.config.ts` now provides `HttpClient`, `AnimationsAsync`, token + unauth
  interceptors, and `GlobalErrorHandler`
- `README.md` restructured around the new project layout

### Removed
- 0-byte `docker` and `npm` files at repo root
- `angular/src/app/core/api-client.js` (replaced by typed `api-client.ts`)
- `angular/src/app/shared/dialogs.js` (replaced by `ConfirmDialogComponent`)
- `angular/src/app/shared/escape-html.js` (replaced by `EscapeHtmlDirective`)
- `TODO.md` (replaced by `ROADMAP.md`)
- Dev JWT signing key moved out of `appsettings.json` into
  `appsettings.Development.json`

## [0.1.0] - 2026-12-05

### Added
- Initial commit: layered .NET 10 backend + Angular 21 frontend
- SQLite + PostgreSQL support via EF Core
- JWT auth, SignalR + Redis backplane
- FR + ar-DZ localization with RTL

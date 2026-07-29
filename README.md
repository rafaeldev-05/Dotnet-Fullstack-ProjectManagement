# ActionFlow

ActionFlow is a multi-organization platform for managing projects, tasks, Kanban boards, and 5W2H action plans.

The current implementation is an initial vertical slice rather than a production-ready release. It includes JWT authentication with refresh tokens, organization-level data isolation, projects, work items, a dashboard, notifications, comments, Hangfire and SignalR configuration, PostgreSQL persistence, and a responsive web interface.

## Technology stack

### Backend

- .NET 10 and ASP.NET Core
- Entity Framework Core 10 with Npgsql and PostgreSQL 16
- ASP.NET Core Identity
- JWT authentication and refresh-token rotation
- FluentValidation
- Hangfire
- SignalR
- Serilog
- Swagger/OpenAPI
- xUnit and FluentAssertions

### Frontend

- TypeScript
- Vite
- CSS

The frontend is currently a lightweight TypeScript implementation. Migrating it to React and adding React Router, TanStack Query, React Hook Form, Zod, Axios, SignalR Client, drag-and-drop components, and charts are part of the roadmap.

## Architecture

The backend follows Clean Architecture principles:

- `ActionFlow.Domain` contains entities, enums, and business invariants.
- `ActionFlow.Application` contains contracts, DTOs, and validation rules.
- `ActionFlow.Infrastructure` provides Entity Framework Core, Identity, PostgreSQL persistence, migrations, and seed data.
- `ActionFlow.Api` exposes the REST API, Swagger, SignalR hub, health endpoint, and Hangfire dashboard.
- `ActionFlow.Worker` is reserved for background processing.

Organization isolation is implemented through the `org` JWT claim and Entity Framework query filters. Refresh tokens are stored as SHA-256 hashes and are rotated or revoked by the authentication endpoints.

Every authenticated request revalidates that the user and organization are
active and that the user still has an active membership. Changing organizations
uses `POST /api/v1/auth/switch-organization`; a client-provided identifier alone
never grants access. Permission policies cover the organization roles
Administrator, PMO, User, and Auditor.

PostgreSQL tables use explicit plural snake_case names. Optimistic concurrency
uses the PostgreSQL `xmin` system column through the API/domain `Version` value.

## Project structure

```text
actionflow/
|-- backend/
|   |-- src/
|   |   |-- ActionFlow.Api/
|   |   |-- ActionFlow.Application/
|   |   |-- ActionFlow.Domain/
|   |   |-- ActionFlow.Infrastructure/
|   |   `-- ActionFlow.Worker/
|   |-- tests/
|   |   |-- ActionFlow.ArchitectureTests/
|   |   |-- ActionFlow.IntegrationTests/
|   |   `-- ActionFlow.UnitTests/
|   `-- ActionFlow.slnx
|-- deploy/
|   `-- docker-compose.yml
|-- docs/
|-- frontend/
|   `-- actionflow-web/
|-- .env.example
`-- README.md
```

## Requirements

- .NET SDK 10
- Node.js and npm
- Docker Desktop with Docker Compose
- Enough free disk space for NuGet packages, npm dependencies, builds, and container images

## Running with Docker

Create a local environment file from the example:

```powershell
Copy-Item .env.example .env
```

Replace all example secrets in `.env`, start Docker Desktop, and run:

```powershell
docker compose --env-file .env -f deploy/docker-compose.yml up --build
```

The `.env` file is ignored by Git and must never be committed.

### Local URLs

- Web application: `http://localhost:5173`
- Swagger UI: `http://localhost:8080/swagger`
- Health endpoint: `http://localhost:8080/health`
- Hangfire dashboard: `http://localhost:8080/hangfire`

The Hangfire dashboard is restricted to local connections.

## Running the frontend separately

```powershell
cd frontend/actionflow-web
npm ci
npm run dev
```

The frontend is available at `http://localhost:5173`. Authentication and application data require the API and PostgreSQL to be running.

To create a production build:

```powershell
npm run build
```

## Building and testing the backend

The repository uses the XML-based `.slnx` solution format:

```powershell
dotnet restore backend/ActionFlow.slnx
dotnet build backend/ActionFlow.slnx
dotnet test backend/ActionFlow.slnx
```

## Database and seed data

At startup, the application initializes the database and creates development seed data when no organization exists.

The development administrator account is:

- Email: `admin@actionflow.local`
- Password: the value assigned to `ADMIN_PASSWORD` in the local `.env` file

Never use the example passwords or JWT keys in production.

The initial PostgreSQL migration is stored in `ActionFlow.Infrastructure/Migrations`.
Set `ACTIONFLOW_CONNECTION_STRING` before running `dotnet tool run dotnet-ef database update`.

## Current status

Implemented or partially implemented:

- JWT login, refresh-token rotation, and logout
- Organization-aware data access
- Active membership validation and secure organization switching
- Permission definitions and organization-role policy evaluation
- Project listing, creation, details, and status transitions
- Work-item listing, creation, and Kanban movement
- Dashboard indicators
- Comments and notifications
- Initial 5W2H action-plan queries
- SignalR and Hangfire infrastructure
- PostgreSQL 16 and Docker Compose configuration
- Unit tests for core domain rules

Still planned or incomplete:

- React-based frontend and complete application navigation
- Full administrative CRUD operations
- Granular organization and project permissions
- Teams, milestones, checklists, dependencies, and time tracking
- Complete Kanban workflow and WIP-limit enforcement
- Complete 5W2H approval workflow
- Authorized attachment upload and download
- PDF and Excel reports
- Automated audit logging
- Real background jobs and asynchronous reports
- Comprehensive HTTP integration coverage
- Validated Entity Framework migrations
- End-to-end container and workflow validation

See [docs/auditoria-implementacao.md](docs/auditoria-implementacao.md) for the detailed implementation audit.

## Security

- Do not commit `.env`, real credentials, tokens, uploaded files, or logs.
- Replace all example secrets before running a shared environment.
- Use a strong, randomly generated JWT key.
- Use HTTPS and a managed secret store in production.
- Review authentication, authorization, tenant isolation, file handling, and database migrations before production deployment.

## Documentation

- [Architecture](docs/arquitetura.md)
- [Implementation audit](docs/auditoria-implementacao.md)
- [Data model](docs/modelo-de-dados.md)
- [Business rules](docs/regras-de-negocio.md)
- [API endpoints](docs/endpoints.md)
- [Local execution](docs/execucao-local.md)

Some documents are still written in Portuguese and will be translated separately.

## Roadmap

The next milestones are:

1. Complete the foundation work and generate validated database migrations.
2. Migrate the frontend to React with the required application libraries.
3. Complete the remaining backend modules and authorization policies.
4. Add unit, integration, architecture, and end-to-end coverage.
5. Validate the complete environment with Docker, PostgreSQL, seed data, Hangfire, SignalR, reports, and file handling.

## License

No license has been added yet. Add a license before distributing or accepting external contributions.

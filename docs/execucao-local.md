# Local development

Create a local environment file and replace every example secret:

```powershell
Copy-Item .env.example .env
docker compose --env-file .env -f deploy/docker-compose.yml up -d postgres
```

PostgreSQL listens on `localhost:5436` by default and stores ActionFlow data in
the dedicated `actionflow_postgres_data` volume. It does not share the Livieira
database or volume.

Apply migrations with:

```powershell
$env:ACTIONFLOW_CONNECTION_STRING = "Host=localhost;Port=5436;Database=actionflow;Username=actionflow;Password=<local password>"
dotnet tool restore
dotnet tool run dotnet-ef database update --project backend/src/ActionFlow.Infrastructure/ActionFlow.Infrastructure.csproj --startup-project backend/src/ActionFlow.Infrastructure/ActionFlow.Infrastructure.csproj
```

To run the API outside Docker, also set `ConnectionStrings__Default`,
`Jwt__Key`, and `Seed__AdminPassword`, then run:

```powershell
dotnet run --project backend/src/ActionFlow.Api/ActionFlow.Api.csproj
```

The API applies pending migrations and executes the idempotent development seed.

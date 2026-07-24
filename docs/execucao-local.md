# Execução local

```powershell
Copy-Item .env.example .env
# Substitua todos os segredos.
docker compose --env-file .env -f deploy/docker-compose.yml up --build
```

A API espera o SQL Server ficar saudável, aplica migrations pendentes e executa o seed somente sem organizações.

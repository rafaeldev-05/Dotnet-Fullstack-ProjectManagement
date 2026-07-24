# Arquitetura

Domain concentra entidades e invariantes; Application publica DTOs, portas e validações; Infrastructure integra SQL Server e Identity; API expõe Controllers/hubs; Worker processa jobs.

Multi-tenancy é por linha: JWT contém `org`, `CurrentOrganization` lê a claim e filtros EF restringem `IOrganizationOwned`. Access tokens duram 15 minutos; refresh tokens aleatórios têm só o hash persistido e são invalidados ao rotacionar. Hangfire usa SQL Server e SignalR separa grupos de projeto.

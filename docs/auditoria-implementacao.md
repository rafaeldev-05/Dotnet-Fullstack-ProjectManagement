# Auditoria de implementação

Data da auditoria: 24/07/2026.

## Resumo executivo

A entrega encontrada é uma vertical inicial, não uma aplicação concluída. A API compila em validação anterior e quatro testes de domínio passavam, mas a solução não possui migrations, o frontend é TypeScript imperativo sem React e diversos módulos existem apenas como entidades. O disco C: iniciou esta etapa com somente 19 MB livres e interrompeu o restore/análise de vulnerabilidades.

## Fundação

| Item | Classificação | Evidência |
|---|---|---|
| Clean Architecture e referências | Implementada parcialmente | Dependências entre projetos estão corretas; casos de uso ainda não foram extraídos dos Controllers. |
| Entidades de domínio | Implementada parcialmente | As entidades mínimas existem, mas várias são modelos anêmicos sem regras completas. |
| DbContext | Implementada parcialmente | Apenas seis `DbSet` são explícitos; outros tipos são alcançados por navegações/`Set<T>`, sem configuração completa. |
| Migrations | Não implementada | Não existe diretório `Migrations`; o seed usa `EnsureCreated` como fallback. |
| Seed | Implementada parcialmente | Cria organização, admin, projeto, tarefas, quadro, plano e notificação; depende de banco criado com sucesso. |
| Docker Compose | Implementada parcialmente | Configuração é sintaticamente válida; containers ainda não foram executados em conjunto. |
| Observabilidade | Implementada parcialmente | Serilog de console, request logging e health endpoint existem; não há health check do banco nem auditoria automática. |

## Segurança e identidade

| Item | Classificação | Evidência |
|---|---|---|
| Login JWT | Implementada parcialmente | Gera JWT e lockout é preparado; faltam testes de integração e auditoria. |
| Refresh token | Implementada parcialmente | Hash SHA-256 e rotação existem; a cadeia `ReplacedById` não é preenchida. |
| Logout/revogação | Implementada parcialmente | Revoga tokens ativos do usuário. |
| Recuperação/confirmação de senha | Não implementada | Não existem endpoints. |
| Alternância de organização | Não implementada | Login aceita organização, mas não existe endpoint dedicado e não valida associação ao receber um ID. |
| Policies e permissões | Apenas estruturada | Entidades existem; não há permission handler/policies/seed. |
| Isolamento multi-organização | Implementada parcialmente | Há filtro por claim, porém `Guid.Empty` desativa o isolamento e filtros de soft delete/organização são configurados separadamente, com risco de sobrescrita. |

## Módulos

| Funcionalidade | Classificação |
|---|---|
| Projetos | Implementada parcialmente |
| Tarefas | Implementada parcialmente |
| Kanban | Implementada parcialmente |
| Equipes e integrantes | Apenas estruturada |
| Marcos | Apenas estruturada |
| Checklists | Apenas estruturada |
| Dependências/ciclos | Apenas estruturada |
| Apontamento de horas | Apenas estruturada |
| Planos 5W2H | Implementada parcialmente (somente leitura/seed) |
| Comentários | Implementada parcialmente |
| Menções e respostas | Apenas estruturada |
| Anexos | Apenas estruturada |
| Notificações | Implementada parcialmente (somente consulta/seed) |
| Jobs Hangfire | Apenas estruturada |
| SignalR | Apenas estruturada |
| Dashboard | Implementada parcialmente |
| Saúde do projeto | Não implementada |
| PDF/Excel | Não implementada |
| Auditoria | Apenas estruturada |
| Relatórios assíncronos | Apenas estruturada |

## Frontend

| Item | Classificação | Evidência |
|---|---|---|
| React e ecossistema obrigatório | Não implementada | `src/main.ts` manipula `innerHTML`; não há React Router, Query, Forms, Zod, Axios, SignalR, DnD ou gráficos. |
| Login | Implementada parcialmente | Chama a API e persiste tokens; não há refresh automático seguro. |
| Dashboard | Implementada parcialmente | Usa endpoints reais para projetos/tarefas. |
| Rotas e páginas | Não implementada | Os botões laterais não navegam. |
| Tema, notificações e organização | Apenas estruturada visualmente |
| Textos pt-BR | Implementada parcialmente | Há conteúdo com encoding corrompido. |

## Testes

| Suíte | Classificação |
|---|---|
| Unitários | Implementada parcialmente: quatro testes reais |
| Integração | Não implementada: arquivo padrão vazio |
| Arquitetura | Não implementada: arquivo padrão vazio |
| Testcontainers | Não implementada |

## Divergências de documentação

- O README afirma migrations aplicadas, mas não existem migrations.
- O README lista Hangfire/SignalR como funcionalidades, embora estejam apenas configurados.
- A documentação de endpoints cobre somente a pequena vertical disponível.
- O arquivo de solução existente é `ActionFlow.slnx`, enquanto os comandos solicitados usam `ActionFlow.sln`.

## Resultados iniciais

- `dotnet --info`: SDK 10.0.203 e runtime ASP.NET Core 10.0.7 disponíveis.
- `dotnet restore`: interrompido por falta de espaço em disco.
- `dotnet build`: API havia compilado anteriormente; nova execução completa pendente após correções.
- `dotnet test`: quatro testes unitários haviam passado; demais suítes não possuem testes reais.
- `npm ci` e `npm run build`: pendentes; a instalação anterior falhou por `ENOSPC`.
- `docker compose config`: validado sintaticamente.
- Containers e fluxos reais: não executados.

Este documento será atualizado ao final com os resultados pós-correção.

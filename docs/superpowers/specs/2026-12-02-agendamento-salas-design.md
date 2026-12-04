# SmartRoom IFRS — Agendamento de Salas (Back end)

Data: 2026-12-02 · Entrega (presença): **sábado 05/12/2026**

## Intenção

Trabalho da disciplina de Sistemas Web: sistema para organizar a reserva das salas do IFRS Farroupilha.
O autor usa C# no trabalho, mas com infraestrutura interna (DatabaseFactory etc.); aqui quer aprender a montar
as peças "na mão" e desenvolver junto, não receber pronto. Back end primeiro, front (React/Vite em `BackEnd/web`) depois.

### Requisitos da atividade e como são atendidos

| # | Requisito | Atendimento |
|---|---|---|
| 1 | Banco + CRUD com feedback | PostgreSQL. CRUD de blocos, salas, usuários e reservas. Toda resposta tem mensagem (sucesso ou erro) |
| 2 | Validação antes de salvar | Validator por Command (formato) + regra no Handler (existência, permissão, conflito) + constraints no banco |
| 3/4 | CSS e responsividade | Front, fora deste documento |
| 5 | Organização | Vertical slices: Controller → Validator → Command → Handler → Repository |
| 6 | Login/logout + rota protegida | JWT; perfis Admin e Professor; rotas de escrita protegidas |

## Objetivos / Não-objetivos / Anti-objetivos

- **Objetivos:** cumprir os 6 requisitos até 05/12; código que o autor entenda e consiga explicar.
- **Não-objetivos (depois da entrega, se quiser):** aulas recorrentes semanais, aprovação de reservas,
  perfil Aluno com login, recuperação de senha, refresh token, notificações.
- **Anti-objetivos:** biblioteca "mágica" que esconda o fluxo (MediatR, EF Core, AutoMapper);
  duas reservas sobrepostas da mesma sala em qualquer cenário.

## Domínio

- 3 blocos, ~17 salas cada = 51 salas: 6 Lab. Informática e 4 Lab. Química (Bloco C), 1 Auditório (Bloco A),
  40 Salas de aula.
- **Admin:** cadastra/edita/exclui blocos, salas e usuários (professores); pode editar/cancelar qualquer reserva.
- **Professor:** reserva sala livre; edita/cancela só as próprias reservas.
- **Aluno / público:** só consulta ocupação, **sem login**.
- Reserva é avulsa (início e fim com data/hora), sem aprovação: livre = confirmada.
- Cancelar = excluir a reserva (DELETE físico).

## Abordagens consideradas

1. **Controllers + Validator + Command + Handler + Repository, sem MediatR** — *escolhida pelo autor.*
   Estrutura familiar do trabalho; handlers são classes comuns injetadas no controller.
2. Minimal APIs + handler + Result próprio — mais enxuta e mais "VSA pura"; o autor não gostou.
3. Controllers + MediatR + FluentResults — MediatR passou a ter licença paga (2025) e esconde o fluxo.

Descartado: EF Core no lugar de Dapper (o projeto já referencia Dapper; SQL explícito mostra o que a
DatabaseFactory do trabalho abstrai).

## Stack (já no `Api.csproj`)

.NET 11 (`net11.0`, SDK 11.0.100) · Dapper · Npgsql · JwtBearer · BCrypt.Net-Next · PostgreSQL 18 local.
**Chamada minha:** adicionar `FluentValidation` (validadores por Command) — é o "Validations" pedido; trocar por
validação manual é simples se o autor preferir.

## Banco de dados

Arquivos: `BackEnd/db/schema.sql` (tabelas) e `BackEnd/db/seed.sql` (blocos + 51 salas).
Para o drawDB: *Import from source → PostgreSQL*, colar `schema.sql` até a linha `FIM DRAWDB`.

```
usuarios (id PK, nome, email UNIQUE, senha_hash, perfil ['Admin'|'Professor'], ativo, criado_em)
blocos   (id PK, nome UNIQUE)
salas    (id PK, bloco_id FK→blocos, nome, tipo ['SalaAula'|'LabInformatica'|'LabQuimica'|'Auditorio'],
          capacidade>0, ativa, UNIQUE(bloco_id, nome))
reservas (id PK, sala_id FK→salas, usuario_id FK→usuarios, inicio, fim, finalidade, criado_em, CHECK fim>inicio)
         + EXCLUDE gist (sala_id =, tstzrange(inicio,fim,'[)') &&)   -- sem sobreposição
```

Decisões (chamadas minhas):
- IDs `INTEGER IDENTITY` (simples com Dapper e na URL).
- Tipos/perfis como `VARCHAR + CHECK`, mapeados para `enum` C# como string (drawDB entende, sem tipo custom).
- `TIMESTAMPTZ`; API recebe/devolve ISO 8601 com offset; front exibe em America/Sao_Paulo.
- FKs `RESTRICT`: excluir sala/bloco/usuário com reservas → 409 com mensagem. Para "tirar de uso" existe `ativa`/`ativo`.
- Conflito garantido **no banco** (exclusion constraint). O Handler também checa antes, para mensagem amigável;
  se duas requisições passarem juntas, o Repository captura `PostgresException` SqlState `23P01` e devolve o mesmo erro.
- Distribuição (informada pelo autor): A = auditório + 16 aulas; B = 17 aulas; C = 6 labs info + 4 labs química + 7 aulas.
  Nomes A01..C17 e capacidades (auditório 150, labs 25, aulas 40) são suposição.
- Primeiro Admin criado na inicialização a partir de `Admin:Email`/`Admin:Senha` (user-secrets / appsettings.Development)
  se não houver nenhum Admin — evita hash de senha commitado.
- Schema aplicado manualmente (psql / pgAdmin). Sem ferramenta de migration.

## Arquitetura (Api)

```
Api/
  Program.cs                      registra DataSource, JWT, CORS, handlers, validators, repositories
  Common/
    Result.cs                     Result / Result<T> + Error(Code, Message) — tipos: Validation, NotFound, Conflict, Forbidden, Unauthorized
    ResultExtensions.cs           Result → IActionResult (200/201/204 + { message } | ProblemDetails 400/401/403/404/409)
    CurrentUser.cs                lê Id e Perfil das claims
  Infrastructure/
    JwtTokenService.cs
    AdminSeeder.cs
  Features/
    Auth/        AuthController   Login/ (LoginCommand, LoginValidator, LoginHandler)
    Usuarios/    UsuariosController, UsuarioRepository   Criar/ Atualizar/ Excluir/ Listar/
    Blocos/      BlocosController,   BlocoRepository     Criar/ Atualizar/ Excluir/ Listar/
    Salas/       SalasController,    SalaRepository      Criar/ Atualizar/ Excluir/ Listar/ ObterPorId/
    Reservas/    ReservasController, ReservaRepository   Criar/ Atualizar/ Cancelar/ Listar/ Minhas/
```

Fluxo de um caso de uso:
`Controller` recebe o request → monta o `Command` (record) → `Validator` (FluentValidation; falha → 400 com erros por campo)
→ `Handler.Handle(command, ct)` aplica regras usando o `Repository` → devolve `Result`/`Result<T>` → `Controller` converte com `ResultExtensions`.

- Sem MediatR: cada Handler é `Scoped` e injetado com `[FromServices]` na action.
- Repository usa `NpgsqlDataSource` (registrado via `builder.Services.AddNpgsqlDataSource` — pacote `Npgsql.DependencyInjection`,
  ou `NpgsqlDataSource.Create` como singleton se preferir não adicionar pacote). Abre conexão por método com `await using`.
  É o substituto do DatabaseFactory: fábrica de conexões com pool.
- Mapeamento snake_case → PascalCase: `Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true`.
- Exceções inesperadas → middleware padrão `UseExceptionHandler` + ProblemDetails 500.

## Endpoints

| Método | Rota | Acesso |
|---|---|---|
| POST | /api/auth/login | público → `{ token, nome, perfil, expiraEm }` |
| GET | /api/blocos | público |
| POST/PUT/DELETE | /api/blocos[/{id}] | Admin |
| GET | /api/salas?blocoId=&tipo= · /api/salas/{id} | público |
| POST/PUT/DELETE | /api/salas[/{id}] | Admin |
| GET | /api/reservas?salaId=&de=&ate= | público (ocupação; mostra nome do professor e finalidade) |
| GET | /api/reservas/minhas | autenticado |
| POST | /api/reservas | Professor ou Admin |
| PUT/DELETE | /api/reservas/{id} | dono ou Admin (senão 403) |
| GET/POST/PUT/DELETE | /api/usuarios[/{id}] | Admin |

Logout: JWT é stateless; logout = front descarta o token. Token expira em 8h. (Blacklist de token fica fora.)

## Validações (exemplos)

- Reserva: `salaId > 0`, `finalidade` 3–200, `inicio < fim`, `inicio` no futuro, duração ≤ 12h, mesmo dia;
  Handler: sala existe e ativa; sem conflito; em edição, só dono/Admin.
- Sala: nome 1–50, tipo válido, capacidade 1–500, bloco existe; nome único no bloco (409).
- Usuário: email válido e único (409), senha ≥ 8 na criação, perfil válido; não excluir a si mesmo.
- Login: credencial inválida ou usuário inativo → 401 com mensagem genérica.
- Proteção contra input malicioso: SQL sempre parametrizado (Dapper), tamanhos máximos no validator e no banco.

## Testes

- Projeto `Api.Tests` (xUnit).
- Unitários: validators e `Result`/`ResultExtensions`.
- Integração: `WebApplicationFactory` contra banco `smartroom_test` no Postgres local (schema recriado no início),
  cobrindo login, 401/403, CRUD de sala e conflito de reserva (incluindo duas reservas simultâneas).

## Decisões após revisão (chamadas minhas)

- **Escopo x prazo:** back e front entregam juntos em 05/12. O plano ordena por prioridade; se apertar, cortam-se
  nesta ordem: testes de integração de concorrência → `ObterPorId` → `Minhas` → CRUD de usuários pela API (fica só o Admin semeado + um professor no seed).
- **Fuso:** toda regra de data ("futuro", "mesmo dia") é avaliada em `America/Sao_Paulo`. Banco guarda UTC.
  Em C# os modelos usam `DateTime` UTC (o que o Npgsql devolve de `timestamptz`); DTOs de resposta expõem `DateTimeOffset` convertido.
- **Email:** normalizado para minúsculas no Handler antes de salvar/buscar; índice `UNIQUE (lower(email))` no lugar do UNIQUE simples.
- **Usuário desativado/rebaixado:** o login recusa inativos; tokens já emitidos valem até expirar (8h).
  shortcut: sem checagem de `ativo` por requisição; adicionar se virar problema.
- **Último Admin:** não pode ser rebaixado, desativado nem excluído (409).
- **Sala desativada:** reservas futuras permanecem; novas reservas são recusadas.
- **Reserva iniciada ou passada:** não pode ser editada nem cancelada por ninguém (400). Edição permite trocar sala,
  horário e finalidade; nunca o dono.
- **GET /api/reservas público:** `de`/`ate` opcionais com padrão hoje → hoje+7 dias; intervalo máximo 31 dias.
- **Projeto hoje:** `Program.cs` é o template — falta `UseAuthentication`, CORS (origem do Vite), JWT, DataSource; os
  arquivos WeatherForecast saem. Pacotes a adicionar: `FluentValidation.DependencyInjectionExtensions`,
  `Npgsql.DependencyInjection`. Projeto `Api.Tests` a criar.
- **Connection string e segredo JWT:** em `dotnet user-secrets` (ConnectionStrings:SmartRoom, Jwt:Key, Admin:Email, Admin:Senha),
  com banco `smartroom` no Postgres 18 local; valores preenchidos pelo autor.

## Forma de trabalho (decidida pelo autor)

Antes de cada etapa, Claude mostra como vai implementar (estrutura, assinaturas, trechos-chave). O autor analisa e
aperfeiçoa; só depois Claude/agentes escrevem o código. Nenhuma etapa é escrita sem o "ok" do autor sobre a proposta dela.

## Deixado para o construtor

Nomes exatos de DTOs de resposta, paginação (não necessária com 51 salas), formato do appsettings,
ordem de implementação.

## Refatoração 2026-12-03 (decidida pelo autor)

- **MediatR** para escrita: `XCommand : IRequest<Result<T, Error>>` (ou `IRequest<UnitResult<Error>>`) + `XHandler : IRequestHandler<...>`,
  registrados pelo `AddMediatR` (sem `AddScoped` por handler). Exclusões ganham Command (`ExcluirBlocoCommand(int Id)`).
- **Queries** para leitura: `IXxxQueries` + `XxxQueries` (Dapper) em `Features/<Feature>/Queries`, injetadas direto no controller.
- **Controllers** em `Controllers/`, herdam `ApiControllerBase : ControllerBase`, que expõe `Problem(Error)`.
- **Erros:** `Result<T, Error>` mantido; `Problem(error)` devolve `ProblemDetails` com status por tipo (400/401/403/404/409) e `errors` por campo.
- **Sucesso:** objeto puro, sem envelope `{ message, data }`: GET → `200` com o objeto/lista; POST → `201 Created` com `{ "id": n }`;
  PUT/DELETE → `204 No Content`; login → `200` com `LoginResponse`. Mensagens de sucesso passam a ser do front.
- Repositories (`Infrastructure/Repositories`, interfaces em `Features/Abstractions`) só com o que os handlers usam; toda conexão com `await using`.

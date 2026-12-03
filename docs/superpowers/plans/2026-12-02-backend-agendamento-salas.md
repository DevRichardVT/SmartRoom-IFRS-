# SmartRoom Back end — Plano de Implementação

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** API REST de agendamento de salas do IFRS (blocos, salas, usuários, reservas) com login JWT, pronta para o front até 05/12/2026.

**Architecture:** ASP.NET Core Controllers organizados por feature (vertical slices). Cada caso de uso: Command (record) + Validator (FluentValidation) + Handler (classe scoped, valida na primeira linha e aplica regra, retorna `Result<T, Error>` / `UnitResult<Error>` do CSharpFunctionalExtensions) + Repository por feature (Dapper sobre `NpgsqlDataSource`). Conflito de horário garantido por exclusion constraint no Postgres.

**Tech Stack:** .NET 11 (`net11.0`), ASP.NET Core Controllers, Dapper, Npgsql, FluentValidation, JwtBearer, BCrypt.Net-Next, PostgreSQL 18, xUnit + `Microsoft.AspNetCore.Mvc.Testing`.

**Spec:** `docs/superpowers/specs/2026-12-02-agendamento-salas-design.md`

## Global Constraints

- **Forma de trabalho:** antes de cada Task, mostrar ao autor a proposta (arquivos, assinaturas, trechos-chave) e esperar o "ok" dele. Ajustes do autor substituem o que está aqui.
- Raiz do código: `BackEnd/` (solution `BackEnd/SmartRooms.slnx`, projeto `BackEnd/Api`). Testes em `BackEnd/Api.Tests`.
- Sem MediatR, EF Core, AutoMapper. SQL sempre parametrizado.
- Namespaces = pastas (`Api.Features.Salas.Criar`, `Api.Common`...). Nomes de domínio em português.
- Rotas com prefixo `/api`. JSON camelCase, enums como string (`JsonStringEnumConverter`).
- Respostas de sucesso sempre com mensagem: `{ "message": "...", "data": ... }`. Erros em ProblemDetails com `title` = mensagem em português; validação com `errors: { campo: [msgs] }`.
- Datas: banco `timestamptz` (UTC). Entrada `DateTimeOffset` → gravar `.UtcDateTime`. Saída `DateTimeOffset` no fuso `America/Sao_Paulo`. Regras "futuro"/"mesmo dia" avaliadas em `America/Sao_Paulo`.
- Email sempre `Trim().ToLowerInvariant()` antes de salvar/buscar.
- Segredos só em `dotnet user-secrets` (`ConnectionStrings:SmartRoom`, `Jwt:Key` ≥ 32 chars, `Admin:Email`, `Admin:Senha`). Nada de senha em `appsettings*.json` commitado.
- Token JWT expira em 8h; claims: `sub` (id), `name`, `email`, `role` (`Admin`|`Professor`).
- Commits em branch `feat/backend` (nunca em `main`), um por Task, só depois do ok do autor.
- Testes de integração usam o banco do env var `SMARTROOM_TEST_DB` (padrão `Host=localhost;Port=5432;Database=smartroom_test;Username=postgres;Password=postgres`). O banco `smartroom_test` precisa existir.

## Review Focus

1. Reserva das 19:00 às 23:00 em Brasília (cruza meia-noite UTC) → aceita como "mesmo dia". Teste na Task 6.
2. Duas reservas da mesma sala enviadas ao mesmo tempo → exatamente uma 201, a outra 409 (constraint `23P01` capturada). Teste na Task 7.
3. Reservas encostadas (19:00–20:00 e 20:00–21:00) → ambas aceitas. Teste na Task 6.
4. `A@X.com` cadastrado quando `a@x.com` existe → 409; login com email em maiúsculas funciona. Testes nas Tasks 3 e 8.
5. Excluir sala/bloco que tem reservas → 409 com mensagem, nunca 500. Testes nas Tasks 5 e 7.

---

### Task 0: Banco de dados (autor executa)

**Files:** `BackEnd/db/schema.sql`, `BackEnd/db/seed.sql` (já existem)

- [ ] **Step 1:** criar bancos `smartroom` e `smartroom_test` no Postgres 18 local (pgAdmin ou `"C:\Program Files\PostgreSQL\18\bin\psql.exe" -U postgres -c "CREATE DATABASE smartroom"`, idem `smartroom_test`).
- [ ] **Step 2:** aplicar no `smartroom`: `psql -U postgres -d smartroom -f db/schema.sql` e `-f db/seed.sql`.
- [ ] **Step 3:** verificar: `SELECT b.nome, s.tipo, count(*) FROM salas s JOIN blocos b ON b.id=s.bloco_id GROUP BY 1,2 ORDER BY 1,2;`
  Esperado: Bloco A → Auditorio 1, SalaAula 16; Bloco B → SalaAula 17; Bloco C → LabInformatica 6, LabQuimica 4, SalaAula 7.
- [ ] **Step 4:** verificar a constraint: inserir duas reservas sobrepostas da mesma sala (com um usuário qualquer) → a segunda falha com `conflicting key value violates exclusion constraint "reservas_sem_conflito"`. Apagar os registros de teste.
- [ ] **Step 5:** `dotnet user-secrets init --project Api` e `set` das 5 chaves (connection string do `smartroom`, `Jwt:Key`, `Jwt:Issuer`=`SmartRoom`, `Admin:Email`, `Admin:Senha`).

---

### Task 1: Result, Error e conversão para HTTP — **Sonnet, esforço médio**

**Files:**
- Delete: `Api/WeatherForecast.cs`, `Api/Controllers/WeatherForecastController.cs`
- Create: `Api/Common/Error.cs`, `Api/Common/ApiResponse.cs`, `Api/Common/ResultExtensions.cs`, `Api/Common/ValidationExtensions.cs`
- Modify: `Api/Api.csproj` (+ `FluentValidation.DependencyInjectionExtensions`, + `CSharpFunctionalExtensions`)
- Create: `Api.Tests/Api.Tests.csproj` (xUnit, refs `Api`, `Microsoft.AspNetCore.Mvc.Testing`), adicionar ao `SmartRooms.slnx`
- Test: `Api.Tests/Common/ResultExtensionsTests.cs`

**Interfaces — Produces:**
```csharp
public enum ErrorType { Validation, NotFound, Conflict, Forbidden, Unauthorized }
public sealed record Error(ErrorType Type, string Message, IReadOnlyDictionary<string, string[]>? Fields = null)
{   // fábricas
    public static Error NotFound(string msg); Conflict(string msg); Forbidden(string msg);
    public static Error Unauthorized(string msg); Validation(string msg, IReadOnlyDictionary<string,string[]>? fields = null);
}
// Result vem do CSharpFunctionalExtensions (decisão do autor): handlers retornam
//   Result<T, Error>  (com valor)   e   UnitResult<Error>  (sem valor). Conversões implícitas de T e de Error.
public sealed record ApiResponse(string Message);
public sealed record ApiResponse<T>(string Message, T Data);
// ResultExtensions (retornam IActionResult)
IActionResult ToActionResult(this UnitResult<Error> r, string successMessage);                        // 200 { message }
IActionResult ToActionResult<T>(this Result<T, Error> r, string successMessage);                      // 200 { message, data }
IActionResult ToCreatedResult<T>(this Result<T, Error> r, Func<T, string> location, string msg);      // 201 { message, data } + Location
// ValidationExtensions
Error ToError(this FluentValidation.Results.ValidationResult v);  // Validation, "Dados inválidos.", Fields agrupados por PropertyName camelCase
```
Mapeamento de status: Validation 400, Unauthorized 401, Forbidden 403, NotFound 404, Conflict 409. Corpo de erro: `ProblemDetails { Status, Title = Message }` + extensão `errors` quando `Fields != null`.

- [ ] **Step 1: testes que falham** em `ResultExtensionsTests`:
  - `Ok_com_valor_retorna_200_com_message_e_data` → `ObjectResult.StatusCode == 200`, valor serializado tem `message == "Sala criada."` e `data == 5`.
  - `Erro_conflict_retorna_409_problemdetails` → status 409, `ProblemDetails.Title == "Sala já reservada nesse horário."`.
  - `Erro_validation_inclui_errors` → status 400, `Extensions["errors"]` contém chave `nome`.
  - `Created_retorna_201_com_location`.
- [ ] **Step 2:** `dotnet test --filter ResultExtensionsTests` → FAIL (tipos não existem).
- [ ] **Step 3:** implementar os 4 arquivos de `Common`.
- [ ] **Step 4:** `dotnet test --filter ResultExtensionsTests` → PASS.
- [ ] **Step 5: commit** `feat: Result e mapeamento para HTTP`.

---

### Task 2: Program.cs, conexão e fixture de integração — **Opus, esforço médio**

**Files:**
- Modify: `Api/Program.cs`, `Api/Api.csproj` (+ `Npgsql.DependencyInjection`), `Api/appsettings.json` (só `Jwt:Issuer`, `Jwt:Audience`, `Cors:Origin` = `http://localhost:5173`)
- Create: `Api/Common/Horario.cs`
- Create: `Api.Tests/Infra/ApiFactory.cs`, `Api.Tests/Infra/ApiCollection.cs`
- Test: `Api.Tests/Infra/BancoTests.cs`

**Interfaces — Produces:**
```csharp
// Program.cs: AddControllers + JsonStringEnumConverter; AddNpgsqlDataSource(conn string "SmartRoom");
// Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true; AddValidatorsFromAssemblyContaining<Program>();
// AddProblemDetails(); UseExceptionHandler(); CORS policy "front"; AddAuthentication(JwtBearer) com Jwt:Key/Issuer/Audience;
// AddAuthorization(); UseAuthentication(); UseAuthorization(); MapControllers(); public partial class Program;
// Handlers e repositories registrados como Scoped por cada Task (uma linha por classe em Program.cs).
public static class Horario
{
    public static readonly TimeZoneInfo Brasil;                        // "America/Sao_Paulo"
    public static DateTimeOffset ParaBrasil(DateTime utc);             // utc Kind=Utc → offset -03:00
    public static DateOnly DataBrasil(DateTimeOffset instante);
}
// Testes
public sealed class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{   // InitializeAsync: DROP SCHEMA public CASCADE; CREATE SCHEMA public; executa db/schema.sql e db/seed.sql
    // config: ConnectionStrings:SmartRoom = env SMARTROOM_TEST_DB, Jwt:Key = 32+ chars fixo, Admin:Email=admin@teste.com, Admin:Senha=Admin@12345
    public string ConnectionString { get; }
    public Task<NpgsqlConnection> AbrirConexaoAsync();
}
[CollectionDefinition("api")] public class ApiCollection : ICollectionFixture<ApiFactory>;  // todas as classes de integração usam [Collection("api")]
```

- [ ] **Step 1: testes que falham** em `BancoTests`:
  - `Seed_tem_51_salas` → `SELECT count(*) FROM salas` == 51.
  - `Bloco_C_tem_6_labs_informatica_e_4_quimica`.
  - `Rota_inexistente_retorna_404` → `GET /api/nada` == 404 (prova que o host sobe).
- [ ] **Step 2:** rodar → FAIL.
- [ ] **Step 3:** implementar Program.cs, `Horario`, `ApiFactory`, `ApiCollection`. Caminho de `db/*.sql` resolvido subindo a partir de `AppContext.BaseDirectory` até achar a pasta `db`.
- [ ] **Step 4:** rodar → PASS. Também `dotnet run --project Api` sobe sem erro com os user-secrets da Task 0.
- [ ] **Step 5: commit** `feat: configuração da API e fixture de testes`.

---

### Task 3: Autenticação (login, JWT, Admin inicial, usuário atual) — **Sonnet, esforço médio**

**Files:**
- Create: `Api/Infrastructure/JwtTokenService.cs`, `Api/Infrastructure/AdminSeeder.cs`, `Api/Common/CurrentUser.cs`
- Create: `Api/Features/Usuarios/Usuario.cs`, `Api/Features/Usuarios/Perfil.cs`, `Api/Features/Usuarios/UsuarioRepository.cs`
- Create: `Api/Features/Auth/AuthController.cs`, `Api/Features/Auth/Login/{LoginCommand,LoginValidator,LoginHandler,LoginResponse}.cs`
- Test: `Api.Tests/Features/AuthTests.cs`, `Api.Tests/Infra/TestHelpers.cs`

**Interfaces — Produces:**
```csharp
public enum Perfil { Admin, Professor }
public sealed class Usuario { int Id; string Nome; string Email; string SenhaHash; Perfil Perfil; bool Ativo; DateTime CriadoEm; }
public sealed class UsuarioRepository(NpgsqlDataSource db)
{
    Task<Usuario?> ObterPorEmailAsync(string email, CancellationToken ct);
    Task<Usuario?> ObterPorIdAsync(int id, CancellationToken ct);
    Task<bool> ExisteAdminAsync(CancellationToken ct);
    Task<int> InserirAsync(Usuario u, CancellationToken ct);       // perfil gravado com .ToString()
    // Task 8 adiciona: ListarAsync, AtualizarAsync, ExcluirAsync, ContarAdminsAtivosAsync
}
public sealed class JwtTokenService(IConfiguration cfg) { (string Token, DateTimeOffset ExpiraEm) Gerar(Usuario u); }
public interface ICurrentUser { int Id { get; } Perfil Perfil { get; } bool IsAdmin { get; } }  // CurrentUser lê claims "sub" e role
public sealed record LoginCommand(string Email, string Senha);
public sealed record LoginResponse(string Token, string Nome, Perfil Perfil, DateTimeOffset ExpiraEm);
public sealed class LoginHandler { Task<Result<LoginResponse>> Handle(LoginCommand cmd, CancellationToken ct); }
// AdminSeeder: IHostedService; no StartAsync, se !ExisteAdmin → insere Admin "Administrador" com Admin:Email/Admin:Senha (BCrypt).
// AuthController: [Route("api/auth")] POST login → ToActionResult("Login realizado.")
// TestHelpers: Task<HttpClient> LoginComoAdminAsync(this ApiFactory f); Task<HttpClient> CriarProfessorELogarAsync(this ApiFactory f, string email)
//              (insere professor via SQL com BCrypt, senha "Prof@12345", retorna client com Bearer)
```
Regras: validator exige email válido e senha não vazia. Email inexistente, senha errada ou `Ativo=false` → `Error.Unauthorized("Email ou senha inválidos.")`.

- [ ] **Step 1: testes que falham** em `AuthTests`:
  - `Login_admin_semeado_retorna_token` → 200, `data.token` não vazio, `data.perfil == "Admin"`.
  - `Login_email_em_maiusculas_funciona` → `ADMIN@TESTE.COM` → 200.
  - `Senha_errada_retorna_401_com_mensagem` → title `"Email ou senha inválidos."`.
  - `Usuario_inativo_retorna_401`.
  - `Email_invalido_retorna_400_com_errors_email`.
- [ ] **Step 2:** rodar → FAIL.
- [ ] **Step 3:** implementar.
- [ ] **Step 4:** rodar → PASS.
- [ ] **Step 5: commit** `feat: login com JWT e admin inicial`.

---

### Task 4: CRUD de Blocos — **Sonnet, esforço baixo**

**Files:**
- Create: `Api/Features/Blocos/{Bloco,BlocoRepository,BlocosController}.cs`
- Create: `Api/Features/Blocos/Criar/{CriarBlocoCommand,CriarBlocoValidator,CriarBlocoHandler}.cs`, idem `Atualizar/`, `Excluir/` (`ExcluirBlocoCommand(int Id)`, sem validator), `Listar/` (`ListarBlocosHandler` sem command)
- Test: `Api.Tests/Features/BlocosTests.cs`

**Interfaces — Produces:** `record BlocoResponse(int Id, string Nome, int QuantidadeSalas)`; `BlocoRepository`: `ListarAsync`, `ObterPorIdAsync`, `ExisteAsync(int id)`, `InserirAsync(string nome)`, `AtualizarAsync(int id, string nome)`, `ExcluirAsync(int id)`.
Rotas: `GET /api/blocos` público; `POST`, `PUT /{id}`, `DELETE /{id}` com `[Authorize(Roles = "Admin")]`.
Regras: nome 1–50; nome duplicado (`23505`) → 409 `"Já existe um bloco com esse nome."`; excluir com salas (`23503`) → 409 `"Bloco possui salas e não pode ser excluído."`; id inexistente → 404 `"Bloco não encontrado."`. Mensagens de sucesso: `"Bloco criado."`, `"Bloco atualizado."`, `"Bloco excluído."`.

- [ ] **Step 1: testes que falham:** `Listar_e_publico_e_retorna_3_blocos_com_17_salas`; `Criar_sem_token_401`; `Criar_como_professor_403`; `Criar_como_admin_201`; `Criar_nome_duplicado_409`; `Excluir_bloco_com_salas_409`; `Atualizar_inexistente_404`.
- [ ] **Step 2:** rodar → FAIL. **Step 3:** implementar. **Step 4:** rodar → PASS.
- [ ] **Step 5: commit** `feat: CRUD de blocos`.

---

### Task 5: CRUD de Salas — **Sonnet, esforço médio**

**Files:** `Api/Features/Salas/{Sala,TipoSala,SalaRepository,SalasController}.cs` + `Criar/`, `Atualizar/`, `Excluir/`, `Listar/`, `ObterPorId/` no mesmo padrão da Task 4. Test: `Api.Tests/Features/SalasTests.cs`.

**Interfaces — Produces:**
```csharp
public enum TipoSala { SalaAula, LabInformatica, LabQuimica, Auditorio }
public sealed record SalaResponse(int Id, int BlocoId, string Bloco, string Nome, TipoSala Tipo, int Capacidade, bool Ativa);
SalaRepository: ListarAsync(int? blocoId, TipoSala? tipo, ct); ObterPorIdAsync(int id, ct) → SalaResponse?;
                InserirAsync(...); AtualizarAsync(...); ExcluirAsync(int id, ct)   // tipo gravado com .ToString()
public sealed record CriarSalaCommand(int BlocoId, string Nome, TipoSala Tipo, int Capacidade);
public sealed record AtualizarSalaCommand(int Id, int BlocoId, string Nome, TipoSala Tipo, int Capacidade, bool Ativa);
```
Rotas: `GET /api/salas?blocoId=&tipo=` e `GET /api/salas/{id}` públicos; escrita só Admin.
Regras: nome 1–50; capacidade 1–500; tipo válido (enum definido); bloco inexistente → 404 `"Bloco não encontrado."`; nome repetido no bloco → 409 `"Já existe uma sala com esse nome neste bloco."`; excluir com reservas → 409 `"Sala possui reservas. Desative-a em vez de excluir."`; sala inexistente → 404 `"Sala não encontrada."`.

- [ ] **Step 1: testes que falham:** `Listar_tipo_LabQuimica_retorna_4`; `Listar_blocoC_retorna_17`; `Obter_inexistente_404`; `Criar_capacidade_zero_400_errors_capacidade`; `Criar_nome_repetido_no_bloco_409`; `Criar_como_admin_201_e_aparece_na_lista`; `Desativar_sala_200`.
  (O teste "excluir sala com reservas → 409" fica na Task 7, que já tem reservas.)
- [ ] **Step 2–4:** FAIL → implementar → PASS.
- [ ] **Step 5: commit** `feat: CRUD de salas`.

---

### Task 6: Reservas — criar, consultar ocupação, minhas — **Opus, esforço alto**

**Files:** `Api/Features/Reservas/{Reserva,ReservaRepository,ReservasController,ReservaResponse,ReservaRegras}.cs` + `Criar/`, `Listar/`, `Minhas/`. Test: `Api.Tests/Features/ReservasCriarTests.cs`.

**Interfaces — Produces:**
```csharp
public sealed record ReservaResponse(int Id, int SalaId, string Sala, string Bloco, int UsuarioId, string Professor,
                                     DateTimeOffset Inicio, DateTimeOffset Fim, string Finalidade);  // Inicio/Fim em -03:00
public sealed class ReservaRepository(NpgsqlDataSource db)
{
    Task<IReadOnlyList<ReservaResponse>> ListarAsync(int? salaId, DateTime deUtc, DateTime ateUtc, CancellationToken ct);
    Task<IReadOnlyList<ReservaResponse>> ListarPorUsuarioAsync(int usuarioId, CancellationToken ct);   // só futuras, ordenadas por início
    Task<Reserva?> ObterPorIdAsync(int id, CancellationToken ct);
    Task<bool> ExisteConflitoAsync(int salaId, DateTime inicioUtc, DateTime fimUtc, int? ignorarId, CancellationToken ct);
    Task<int> InserirAsync(Reserva r, CancellationToken ct);
    // Task 7: AtualizarAsync, ExcluirAsync
}
public sealed record CriarReservaCommand(int SalaId, DateTimeOffset Inicio, DateTimeOffset Fim, string Finalidade);
// ReservaRegras: regras de horário compartilhadas pelos validators de Criar e Atualizar (Task 7)
public static class ReservaRegras { static void AplicarHorario<T>(AbstractValidator<T> v, Func<T,DateTimeOffset> inicio, Func<T,DateTimeOffset> fim); }
```
Conflito: `ExisteConflitoAsync` usa `tstzrange(inicio, fim, '[)') && tstzrange(@inicio, @fim, '[)')`. Handler checa antes de inserir e também captura `PostgresException` com `SqlState == PostgresErrorCodes.ExclusionViolation` → mesmo erro.
Rotas: `GET /api/reservas?salaId=&de=&ate=` público (padrão hoje 00:00 Brasília → +7 dias; `ate - de > 31 dias` → 400 `"Período máximo de consulta é 31 dias."`); `GET /api/reservas/minhas` `[Authorize]`; `POST /api/reservas` `[Authorize(Roles = "Admin,Professor")]`, dono = `ICurrentUser.Id`.
Regras (validator, em Brasília): finalidade 3–200; `fim > inicio` (`"O fim deve ser depois do início."`); `inicio > agora` (`"A reserva deve começar no futuro."`); duração ≤ 12h; `DataBrasil(inicio) == DataBrasil(fim)` (`"A reserva deve começar e terminar no mesmo dia."`). Handler: sala inexistente → 404; `Ativa == false` → 400 `"Sala desativada não aceita reservas."`; conflito → 409 `"Sala já reservada nesse horário."`. Sucesso: 201 `"Reserva criada."`.

- [ ] **Step 1: testes que falham** (datas sempre no futuro, ex. `HojeBrasil().AddDays(30)`):
  - `Criar_como_professor_201` e o item aparece em `GET /api/reservas?salaId=` sem token, com `professor` preenchido e `inicio` com offset `-03:00`.
  - `Criar_sem_token_401`.
  - `Sobreposta_409` (19:00–20:00 existente, nova 19:30–20:30).
  - `Encostadas_ambas_201` (19:00–20:00 e 20:00–21:00).
  - `Noturna_19h_23h_aceita` (Review Focus 1).
  - `Passado_400`, `Fim_antes_do_inicio_400`, `Dias_diferentes_400`, `Mais_de_12h_400`.
  - `Sala_desativada_400`, `Sala_inexistente_404`.
  - `Consulta_periodo_maior_31_dias_400`.
  - `Minhas_retorna_so_as_do_usuario`.
- [ ] **Step 2–4:** FAIL → implementar → PASS.
- [ ] **Step 5: commit** `feat: criação e consulta de reservas`.

---

### Task 7: Reservas — editar, cancelar, permissões, concorrência — **Opus, esforço médio**

**Files:** `Api/Features/Reservas/Atualizar/`, `Api/Features/Reservas/Cancelar/`, modify `ReservaRepository`, `ReservasController`. Test: `Api.Tests/Features/ReservasAlterarTests.cs`.

**Interfaces — Consumes:** Task 6 inteira, `ICurrentUser`. **Produces:**
`record AtualizarReservaCommand(int Id, int SalaId, DateTimeOffset Inicio, DateTimeOffset Fim, string Finalidade)`; `record CancelarReservaCommand(int Id)`; `ReservaRepository.AtualizarAsync(Reserva r, ct)`, `ExcluirAsync(int id, ct)`.
Rotas: `PUT /api/reservas/{id}`, `DELETE /api/reservas/{id}`, `[Authorize]`.
Regras: inexistente → 404 `"Reserva não encontrada."`; nem dono nem Admin → 403 `"Você só pode alterar suas próprias reservas."`; já iniciada (`inicio <= agora`) → 400 `"Reserva já iniciada ou encerrada não pode ser alterada."`; dono nunca muda; mesmas regras de horário (`ReservaRegras`) e conflito ignorando a própria reserva. Sucesso: `"Reserva atualizada."` / `"Reserva cancelada."` (200).

- [ ] **Step 1: testes que falham:**
  - `Dono_atualiza_200`; `Outro_professor_atualiza_403`; `Admin_atualiza_de_outro_200`.
  - `Atualizar_mantendo_mesmo_horario_nao_conflita_consigo`.
  - `Atualizar_para_horario_ocupado_409`.
  - `Dono_cancela_200_e_some_da_lista`; `Outro_professor_cancela_403`.
  - `Reserva_iniciada_nao_altera_400` (inserir via SQL com início no passado).
  - `Duas_reservas_simultaneas_uma_409` → `Task.WhenAll` de 2 POSTs iguais; status ordenados == [201, 409] (Review Focus 2).
  - `Excluir_sala_com_reservas_409` (Review Focus 5, endpoint da Task 5).
- [ ] **Step 2–4:** FAIL → implementar → PASS.
- [ ] **Step 5: commit** `feat: edição e cancelamento de reservas`.

---

### Task 8: CRUD de Usuários (Admin) — **Sonnet, esforço médio**

**Files:** `Api/Features/Usuarios/UsuariosController.cs` + `Criar/`, `Atualizar/`, `Excluir/`, `Listar/`; modify `UsuarioRepository`. Test: `Api.Tests/Features/UsuariosTests.cs`.

**Interfaces — Produces:**
`record UsuarioResponse(int Id, string Nome, string Email, Perfil Perfil, bool Ativo)` (nunca expõe hash);
`record CriarUsuarioCommand(string Nome, string Email, string Senha, Perfil Perfil)`;
`record AtualizarUsuarioCommand(int Id, string Nome, string Email, Perfil Perfil, bool Ativo, string? NovaSenha)`;
`UsuarioRepository`: `ListarAsync`, `AtualizarAsync(Usuario u, ct)`, `ExcluirAsync(int id, ct)`, `ContarAdminsAtivosAsync(ct)`.
Rotas: `/api/usuarios` GET/POST/PUT/DELETE, todas `[Authorize(Roles = "Admin")]`.
Regras: nome 3–120; email válido ≤160; senha ≥ 8 (criação; `NovaSenha` opcional com a mesma regra); email duplicado → 409 `"Email já cadastrado."`; excluir a si mesmo → 400 `"Você não pode excluir o próprio usuário."`; rebaixar/desativar/excluir o último Admin ativo → 409 `"Não é possível remover o último administrador."`; excluir com reservas → 409 `"Usuário possui reservas. Desative-o em vez de excluir."`.

- [ ] **Step 1: testes que falham:** `Listar_como_professor_403`; `Criar_professor_201_e_ele_consegue_logar`; `Email_duplicado_com_maiusculas_409` (Review Focus 4); `Senha_curta_400`; `Resposta_nao_contem_senhaHash`; `Rebaixar_ultimo_admin_409`; `Excluir_a_si_mesmo_400`; `Desativar_professor_impede_login`.
- [ ] **Step 2–4:** FAIL → implementar → PASS.
- [ ] **Step 5: commit** `feat: CRUD de usuários`.

---

### Task 9: Verificação final — **swarm Haiku, esforço baixo**

- [ ] **Step 1:** `dotnet build SmartRooms.slnx` sem warnings novos; `dotnet test SmartRooms.slnx` → todos PASS.
- [ ] **Step 2:** atualizar `Api/Api.http` com uma requisição de exemplo por endpoint (login guarda token em variável).
- [ ] **Step 3:** cada agente Haiku roda um bloco do `Api.http` contra `dotnet run` com o banco `smartroom` e reporta divergências de status/mensagem em relação a este plano (blocos/salas, reservas, usuários/auth).
- [ ] **Step 4: commit** `chore: requisições de exemplo`.

using Api.Common;
using Api.Core.Config;
using Api.Features.Abstractions;
using Api.Features.Blocos.Atualizar;
using Api.Features.Blocos.Auth.Login;
using Api.Features.Blocos.Criar;
using Api.Features.Blocos.Excluir;
using Api.Features.Blocos.Listar;
using Api.Features.Reservas.Atualizar;
using Api.Features.Reservas.Cancelar;
using Api.Features.Reservas.Criar;
using Api.Features.Reservas.Listar;
using Api.Features.Reservas.Minhas;
using Api.Features.Salas.Atualizar;
using Api.Features.Salas.Criar;
using Api.Features.Salas.Excluir;
using Api.Features.Salas.Listar;
using Api.Features.Salas.ObterPorId;
using Api.Features.Usuarios.Atualizar;
using Api.Features.Usuarios.Criar;
using Api.Features.Usuarios.Excluir;
using Api.Features.Usuarios.Listar;
using Api.Infrastructure.Repositories;
using Dapper;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Npgsql;
using System.Text;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
var cfg = builder.Configuration;
builder.Services.AddControllers(o => o.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true)
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi(o => o.AddDocumentTransformer((doc, _, _) =>
{
    doc.Components ??= new OpenApiComponents();
    doc.Components.SecuritySchemes = new Dictionary<string, IOpenApiSecurityScheme>
    {
        ["Bearer"] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT"
        }
    };
    foreach (var op in doc.Paths.Values.SelectMany(p => p.Operations!.Values))
    {
        op.Security ??= [];
        op.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", doc)] = []
        });
    }
    return Task.CompletedTask;
}));

var connectionString = cfg.GetConnectionString("Default")
    ?? throw new InvalidOperationException("ConnectionStrings:SmartRoom não configurada.");
builder.Services.AddSingleton(_ => NpgsqlDataSource.Create(connectionString));
DefaultTypeMap.MatchNamesWithUnderscores = true;
builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.MapInboundClaims = false;
        o.TokenValidationParameters = new()
        {
            ValidIssuer = cfg["Jwt:Issuer"],
            ValidAudience = cfg["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
                cfg["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key não configurada."))),
            NameClaimType = "name",
            RoleClaimType = "role"
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddCors(o => o.AddPolicy("front", p => p.WithOrigins(cfg["Cors:Origin"]!).AllowAnyHeader().AllowAnyMethod()));
// Handlers e repositories: uma linha AddScoped por classe, adicionadas a cada etapa.
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, CurrentUser>();
builder.Services.AddSingleton<ITokenService, JwtTokenService>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<LoginHandler>();
builder.Services.AddScoped<ListarUsuariosHandler>();
builder.Services.AddScoped<CriarUsuarioHandler>();
builder.Services.AddScoped<AtualizarUsuarioHandler>();
builder.Services.AddScoped<ExcluirUsuarioHandler>();
builder.Services.AddScoped<IBlocoRepository, BlocoRepository>();
builder.Services.AddScoped<ListarBlocosHandler>();
builder.Services.AddScoped<CriarBlocoHandler>();
builder.Services.AddScoped<AtualizarBlocoHandler>();
builder.Services.AddScoped<ExcluirBlocoHandler>();
builder.Services.AddScoped<ISalaRepository, SalaRepository>();
builder.Services.AddScoped<ListarSalasHandler>();
builder.Services.AddScoped<ObterSalaHandler>();
builder.Services.AddScoped<CriarSalaHandler>();
builder.Services.AddScoped<AtualizarSalaHandler>();
builder.Services.AddScoped<ExcluirSalaHandler>();
builder.Services.AddScoped<IReservaRepository, ReservaRepository>();
builder.Services.AddScoped<ListarReservasHandler>();
builder.Services.AddScoped<MinhasReservasHandler>();
builder.Services.AddScoped<CriarReservaHandler>();
builder.Services.AddScoped<AtualizarReservaHandler>();
builder.Services.AddScoped<CancelarReservaHandler>();
builder.Services.AddHostedService<AdminSeeder>();
var app = builder.Build();
app.UseExceptionHandler();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapGet("/swagger", () => Results.Content("""
        <!doctype html>
        <html>
        <head>
          <title>SmartRoom API</title>
          <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/swagger-ui-dist@5/swagger-ui.css" />
        </head>
        <body>
          <div id="swagger-ui"></div>
          <script src="https://cdn.jsdelivr.net/npm/swagger-ui-dist@5/swagger-ui-bundle.js"></script>
          <script>SwaggerUIBundle({ url: "/openapi/v1.json", dom_id: "#swagger-ui" });</script>
        </body>
        </html>
        """, "text/html")).ExcludeFromDescription();
}
app.UseCors("front");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();

public partial class Program;

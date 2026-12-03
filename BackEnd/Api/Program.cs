using System.Text;
using System.Text.Json.Serialization;
using Api.Common;
using Api.Features.Auth.Login;
using Api.Features.Blocos;
using Api.Features.Blocos.Atualizar;
using Api.Features.Blocos.Criar;
using Api.Features.Blocos.Excluir;
using Api.Features.Blocos.Listar;
using Api.Features.Reservas;
using Api.Features.Reservas.Atualizar;
using Api.Features.Reservas.Cancelar;
using Api.Features.Reservas.Criar;
using Api.Features.Reservas.Listar;
using Api.Features.Reservas.Minhas;
using Api.Features.Salas;
using Api.Features.Salas.Atualizar;
using Api.Features.Salas.Criar;
using Api.Features.Salas.Excluir;
using Api.Features.Salas.Listar;
using Api.Features.Salas.ObterPorId;
using Api.Features.Usuarios;
using Api.Features.Usuarios.Atualizar;
using Api.Features.Usuarios.Criar;
using Api.Features.Usuarios.Excluir;
using Api.Features.Usuarios.Listar;
using Api.Infrastructure;
using Dapper;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);
var cfg = builder.Configuration;
builder.Services.AddControllers(o => o.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true)
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
// Substitui o DatabaseFactory: fábrica de conexões com pool, singleton (descartada pelo container).
// Npgsql.DependencyInjection não tem versão 11.x; registro direto evita misturar versões do Npgsql.
var connectionString = cfg.GetConnectionString("SmartRoom")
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
            ValidIssuer = cfg["Jwt:Issuer"], ValidAudience = cfg["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
                cfg["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key não configurada."))),
            NameClaimType = "name", RoleClaimType = "role"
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
if (app.Environment.IsDevelopment()) app.MapOpenApi();
app.UseCors("front");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();

public partial class Program;

using EcoEnergia.Api.Data;              // Acesso ao AppDbContext
using EcoEnergia.Api.Handlers;          // Tratamento global de erros
using EcoEnergia.Api.Options;           // JwtOptions
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;    // Acesso ao UseOracle
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Registra o AppDbContext usando o Oracle, com a connection string dos User Secrets
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseOracle(builder.Configuration.GetConnectionString("OracleFIAP")));

// Registra o service de Unidades pra ser injetado no controller
builder.Services.AddScoped<EcoEnergia.Api.Services.IUnidadeService, EcoEnergia.Api.Services.UnidadeService>();

builder.Services.AddScoped<EcoEnergia.Api.Services.IDispositivoService, EcoEnergia.Api.Services.DispositivoService>();
builder.Services.AddScoped<EcoEnergia.Api.Services.IConsumoService, EcoEnergia.Api.Services.ConsumoService>();
builder.Services.AddScoped<EcoEnergia.Api.Services.IMetaService, EcoEnergia.Api.Services.MetaService>();
builder.Services.AddScoped<EcoEnergia.Api.Services.IIndicadorService, EcoEnergia.Api.Services.IndicadorService>();
builder.Services.AddScoped<EcoEnergia.Api.Services.IAlertaService, EcoEnergia.Api.Services.AlertaService>();
builder.Services.AddScoped<EcoEnergia.Api.Services.IAuthService, EcoEnergia.Api.Services.AuthService>();

// ---------- JWT ----------
// Lê a seção "Jwt" (Key, Issuer, Audience) dos User Secrets e valida ao subir a API:
// se faltar ou a Key tiver menos de 32 caracteres, a API nem inicia e diz o motivo.
builder.Services.AddOptions<JwtOptions>()
    .Bind(builder.Configuration.GetSection(JwtOptions.Secao))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer();

// Configura o JwtBearer com os valores de Jwt:Key / Jwt:Issuer / Jwt:Audience
builder.Services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
    .Configure<IOptions<JwtOptions>>((bearer, jwtOptions) =>
    {
        var jwt = jwtOptions.Value;

        bearer.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
            ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 },
            NameClaimType = "name",
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });

builder.Services.AddAuthorization();

// ---------- Tratamento global de erros ----------
// Formato único (ProblemDetails) para 400, 401, 403, 404 e 500
builder.Services.AddProblemDetails(options =>
    options.CustomizeProblemDetails = ProblemDetailsCustomizer.Customizar);
// Qualquer exceção não tratada cai aqui e vira um 500 sem stack trace
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

// Tem que ser o PRIMEIRO da fila, pra pegar exceção de qualquer coisa que venha depois
app.UseExceptionHandler();
// Respostas vazias (401, 403, 404 de rota inexistente) também saem em ProblemDetails
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// primeiro descobre QUEM é (token), depois decide o que PODE fazer
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

// Necessário pro projeto de testes (WebApplicationFactory) enxergar o Program
public partial class Program { }

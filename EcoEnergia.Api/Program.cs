using EcoEnergia.Api.Data;              // Acesso ao AppDbContext
using Microsoft.EntityFrameworkCore;    // Acesso ao UseOracle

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
builder.Services.AddScoped<EcoEnergia.Api.Services.IAlertaService, EcoEnergia.Api.Services.AlertaService>(); builder.Services.AddControllers(); builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

// Necessário pro projeto de testes (WebApplicationFactory) enxergar o Program
public partial class Program { }

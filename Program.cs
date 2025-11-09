
using System;
using System.IO;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Serilog;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using OpenTelemetry.Metrics;
using Evertec.Calculadora.Api.Services;
using Evertec.Calculadora.Api.Data;

var builder = WebApplication.CreateBuilder(args);

// OpenTelemetry (traces + metrics)
builder.Services.AddOpenTelemetry()
    .ConfigureResource(r => r.AddService(serviceName: "Evertec.Calculadora.Api"))
    .WithTracing(t => t
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddConsoleExporter())
    .WithMetrics(m => m
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddRuntimeInstrumentation()
        .AddConsoleExporter());

// Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Calculadora EVTC", Version = "v1" })
);

// Diretório de dados (usado no fallback SQLite)
var dataDir = Path.Combine(AppContext.BaseDirectory, "data");
Directory.CreateDirectory(dataDir);
var dbPath = Path.Combine(dataDir, "cotacoes.db");

// Provider de banco por configuração
var provider = builder.Configuration["Database:Provider"] ?? "SqlServer";
if (provider.Equals("SqlServer", StringComparison.OrdinalIgnoreCase))
{
    var cs = builder.Configuration.GetConnectionString("SqlServer")
        ?? "Server=(localdb)\\MSSQLLocalDB;Database=EvertecDb;Trusted_Connection=True;TrustServerCertificate=True";

    builder.Services.AddDbContext<EvertecDbContext>(o => o.UseSqlServer(cs));
    builder.Services.AddScoped<ICotacaoRepository, EfCotacaoRepository>();
    builder.Services.AddHostedService<SqlServerStartupTask>();
}
else
{
    var sqliteCs = $"Data Source={dbPath}";
    builder.Services.AddDbContext<EvertecDbContext>(o => o.UseSqlite(sqliteCs));
    builder.Services.AddScoped<ICotacaoRepository, EfCotacaoRepository>();
}

// DI: CalculadoraService deve ser Scoped
builder.Services.AddScoped<CalculadoraService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/", () => Results.Redirect("/swagger"));
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

// Endpoint de cálculo
app.MapPost("/api/calculos", async (CalculadoraService svc, CalculoRequest req, ILoggerFactory lf) =>
{
    var logger = lf.CreateLogger("Calculos");
    try
    {
        var detalhado = req.Detalhado ?? false;
        var inclusive = req.FinalInclusivo ?? true;
        var resultado = await svc.CalcularAsync(
            req.ValorAplicado, req.DataAplicacao.Date, req.DataFinal.Date,
            req.Indexador ?? "SQI", inclusive, detalhado);
        return Results.Ok(resultado);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Erro ao calcular");
        return Results.Problem(title: "Erro no cálculo", detail: ex.Message);
    }
})
.WithName("Calcular");


app.Run();

// DTO
public record CalculoRequest
{
    public decimal ValorAplicado { get; init; }
    public DateTime DataAplicacao { get; init; }
    public DateTime DataFinal { get; init; }
    public string? Indexador { get; init; }
    public bool? FinalInclusivo { get; init; }
    public bool? Detalhado { get; init; }
}

public partial class Program { }

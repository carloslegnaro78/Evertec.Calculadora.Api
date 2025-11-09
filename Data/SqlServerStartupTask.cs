
using Evertec.Calculadora.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Evertec.Calculadora.Api.Data;

public class SqlServerStartupTask : IHostedService
{
    private readonly IServiceProvider _sp;
    private readonly ILogger<SqlServerStartupTask> _logger;

    public SqlServerStartupTask(IServiceProvider sp, ILogger<SqlServerStartupTask> logger)
    {
        _sp = sp; _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = _sp.CreateScope();
        var ctx = scope.ServiceProvider.GetRequiredService<EvertecDbContext>();
        _logger.LogInformation("Inicializando SQL Server (EnsureCreated + Seed)...");
        await ctx.Database.EnsureCreatedAsync(cancellationToken);
        if (!await ctx.Cotacoes.AnyAsync(cancellationToken))
        {
            _logger.LogInformation("Inserindo seed inicial de Cotacao...");
            ctx.Cotacoes.AddRange(new List<Cotacao>
            {
                new() { Id=1, Data=new DateTime(2025,1,1), Indexador="SQI", Valor=10.50m },
                new() { Id=2, Data=new DateTime(2025,1,2), Indexador="SQI", Valor=10.50m }
            });
            await ctx.SaveChangesAsync(cancellationToken);
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}

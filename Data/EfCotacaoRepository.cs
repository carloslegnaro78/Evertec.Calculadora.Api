
using Microsoft.EntityFrameworkCore;
using Evertec.Calculadora.Api.Models;

namespace Evertec.Calculadora.Api.Data;

public class EfCotacaoRepository : ICotacaoRepository
{
    private readonly EvertecDbContext _ctx;
    private readonly ILogger<EfCotacaoRepository> _logger;

    public EfCotacaoRepository(EvertecDbContext ctx, ILogger<EfCotacaoRepository> logger)
    {
        _ctx = ctx;
        _logger = logger;
    }

    public async Task<decimal?> ObterTaxaAnualDoDiaAsync(DateTime data, string indexador)
    {
        var d = data.Date;
        var c = await _ctx.Cotacoes.AsNoTracking().FirstOrDefaultAsync(x => x.Data == d && x.Indexador == indexador);
        return c?.Valor;
    }

    public async Task<decimal?> ObterTaxaAnualDoDiaUtilAnteriorAsync(DateTime data, string indexador)
    {
        var d = data.Date;
        var c = await _ctx.Cotacoes.AsNoTracking()
            .Where(x => x.Indexador == indexador && x.Data <= d)
            .OrderByDescending(x => x.Data)
            .FirstOrDefaultAsync();
        return c?.Valor;
    }
}

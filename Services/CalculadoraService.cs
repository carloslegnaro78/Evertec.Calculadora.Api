
using Evertec.Calculadora.Api.Data;
using Evertec.Calculadora.Api.Utils;

namespace Evertec.Calculadora.Api.Services;

public class CalculadoraService
{
    private readonly ICotacaoRepository _repo;
    private readonly ILogger<CalculadoraService> _logger;

    public CalculadoraService(ICotacaoRepository repo, ILogger<CalculadoraService> logger)
    {
        _repo = repo; _logger = logger;
    }

    public async Task<CalculoResponse> CalcularAsync(
        decimal valorAplicado,
        DateTime dataAplicacao,
        DateTime dataFinal,
        string indexador,
        bool finalInclusivo,
        bool detalhado)
    {
        if (dataFinal < dataAplicacao)
            throw new ArgumentException("Data final não pode ser anterior à data de aplicação");

        var detalhes = detalhado ? new List<DetalheDiaDto>() : null;

        var dataCorrente = dataAplicacao.AddDays(1); // primeiro dia útil após aplicação
        decimal fatorAcumulado = 1m;
        var limite = finalInclusivo ? dataFinal : dataFinal.AddDays(-1);

        while (dataCorrente <= limite)
        {
            if (!DateUtils.EhDiaUtil(dataCorrente))
            { dataCorrente = dataCorrente.AddDays(1); continue; }

            var diaAnteriorUtil = DateUtils.DiaUtilAnterior(dataCorrente);
            var taxaAnual = await _repo.ObterTaxaAnualDoDiaUtilAnteriorAsync(diaAnteriorUtil, indexador) ?? 0m;

            var fatorDiario = MathUtils.Arredondar((decimal)Math.Pow(1.0 + (double)(taxaAnual/100m), 1.0/252.0), 8);
            fatorAcumulado *= fatorDiario;
            var fatorTrunc16 = MathUtils.Truncar(fatorAcumulado, 16);

            if (detalhado)
            {
                var valorAtualizadoDia = MathUtils.Truncar(valorAplicado * fatorTrunc16, 8);
                detalhes!.Add(new DetalheDiaDto(dataCorrente, taxaAnual, fatorDiario, fatorTrunc16, valorAtualizadoDia));
            }

            dataCorrente = dataCorrente.AddDays(1);
        }

        var fatorFinal = MathUtils.Truncar(fatorAcumulado, 16);
        var valorAtualizado = MathUtils.Truncar(valorAplicado * fatorFinal, 8);
        var qtdDias = detalhes?.Count ?? 0;

        return new CalculoResponse(fatorFinal, valorAtualizado, qtdDias, detalhes);
    }
}

public record DetalheDiaDto(DateTime Data, decimal TaxaAnual, decimal FatorDiario, decimal FatorAcumulado, decimal ValorAtualizado);

public record CalculoResponse(
    decimal FatorAcumulado,
    decimal ValorAtualizado,
    int QuantidadeDias,
    List<DetalheDiaDto>? Detalhes
);

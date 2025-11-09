
namespace Evertec.Calculadora.Api.Data;

public interface ICotacaoRepository
{
    Task<decimal?> ObterTaxaAnualDoDiaAsync(DateTime data, string indexador);
    Task<decimal?> ObterTaxaAnualDoDiaUtilAnteriorAsync(DateTime data, string indexador);
}

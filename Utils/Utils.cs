
namespace Evertec.Calculadora.Api.Utils;

public static class DateUtils
{
    public static bool EhDiaUtil(DateTime d) => d.DayOfWeek != DayOfWeek.Saturday && d.DayOfWeek != DayOfWeek.Sunday;
    public static DateTime DiaUtilAnterior(DateTime d)
    {
        var dd = d.AddDays(-1);
        while (!EhDiaUtil(dd)) dd = dd.AddDays(-1);
        return dd;
    }
}

public static class MathUtils
{
    public static decimal Truncar(decimal valor, int casas)
    {
        decimal fator = (decimal)Math.Pow(10, casas);
        return Math.Truncate(valor * fator) / fator;
    }

    public static decimal Arredondar(decimal valor, int casas)
    {
        return Math.Round(valor, casas, MidpointRounding.AwayFromZero);
    }
}

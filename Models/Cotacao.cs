
namespace Evertec.Calculadora.Api.Models;

public class Cotacao
{
    public int Id { get; set; }
    public DateTime Data { get; set; }
    public string Indexador { get; set; } = "SQI";
    public decimal Valor { get; set; }
}

# 🧮 Calculadora EVTC — API C# (ASP.NET Core 8)

API REST que calcula o **fator acumulado** e o **valor atualizado** de um investimento **pós-fixado**, com base em taxas **anuais diárias**, seguindo a convenção de **252 dias úteis** e as regras do teste técnico.

Inclui **logs configurados (Serilog)**, **banco SQL Server local**, e **testes de unidade** cobrindo todos os cenários do enunciado.

---

## ⚙️ Regras de Cálculo

> Fórmulas conforme o enunciado:

- **Fator diário** = `(1 + taxaAnual/100)^(1/252)` → **arredondado em 8 casas**  
- **Fator acumulado** = produtório dos fatores diários → **truncado em 16 casas**  
- **Valor atualizado** = `truncar(valorAplicado * fatorAcumulado, 8)`  
- O **primeiro dia não rende**  
- A **taxa usada** em cada dia é a do **dia útil anterior**

---

## 🚀 Como executar

### Pré-requisitos
- **.NET SDK 8.0+**  
- **SQL Server local** (ex.: *LocalDB* ou *SQL Server Express*)

### Passos

```bash
# Clonar o repositório
git clone <url-do-repositorio>
cd src/Evertec.Calculadora.Api

# Restaurar dependências
dotnet restore

# Executar a aplicação
dotnet run

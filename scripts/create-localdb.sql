
-- Cria o banco EvertecDb, a tabela dbo.Cotacao e aplica seed idempotente
IF DB_ID('EvertecDb') IS NULL
BEGIN
    PRINT 'Criando banco EvertecDb...';
    CREATE DATABASE [EvertecDb];
END
GO
USE [EvertecDb];
GO
IF OBJECT_ID('dbo.Cotacao', 'U') IS NULL
BEGIN
    PRINT 'Criando tabela dbo.Cotacao...';
    CREATE TABLE dbo.Cotacao (
        Id INT NOT NULL PRIMARY KEY,
        Data DATE NOT NULL,
        Indexador VARCHAR(30) NOT NULL,
        Valor DECIMAL(10,2) NOT NULL
    );
END
GO
;WITH Seed AS (
    SELECT 1 AS Id, CONVERT(date,'2025-01-01') AS Data, 'SQI' AS Indexador, CONVERT(decimal(10,2),10.50) AS Valor UNION ALL
    SELECT 2, '2025-01-02', 'SQI', 10.50 UNION ALL
    SELECT 3, '2025-01-03', 'SQI', 10.50 UNION ALL
    SELECT 6, '2025-01-06', 'SQI', 12.25 UNION ALL
    SELECT 7, '2025-01-07', 'SQI', 12.25 UNION ALL
    SELECT 8, '2025-01-08', 'SQI', 12.25 UNION ALL
    SELECT 9, '2025-01-09', 'SQI', 12.25 UNION ALL
    SELECT 10, '2025-01-10', 'SQI', 12.25 UNION ALL
    SELECT 13, '2025-01-13', 'SQI', 12.25 UNION ALL
    SELECT 14, '2025-01-14', 'SQI', 12.25 UNION ALL
    SELECT 15, '2025-01-15', 'SQI', 12.25 UNION ALL
    SELECT 16, '2025-01-16', 'SQI', 9.00 UNION ALL
    SELECT 17, '2025-01-17', 'SQI', 9.00 UNION ALL
    SELECT 20, '2025-01-20', 'SQI', 9.00 UNION ALL
    SELECT 21, '2025-01-21', 'SQI', 7.75 UNION ALL
    SELECT 22, '2025-01-22', 'SQI', 7.75 UNION ALL
    SELECT 23, '2025-01-23', 'SQI', 7.75 UNION ALL
    SELECT 24, '2025-01-24', 'SQI', 7.75 UNION ALL
    SELECT 27, '2025-01-27', 'SQI', 8.25 UNION ALL
    SELECT 28, '2025-01-28', 'SQI', 8.25 UNION ALL
    SELECT 29, '2025-01-29', 'SQI', 8.25 UNION ALL
    SELECT 30, '2025-01-30', 'SQI', 8.25 UNION ALL
    SELECT 31, '2025-01-31', 'SQI', 8.25
)
INSERT INTO dbo.Cotacao (Id, Data, Indexador, Valor)
SELECT s.Id, s.Data, s.Indexador, s.Valor
FROM Seed s
LEFT JOIN dbo.Cotacao t ON t.Id = s.Id
WHERE t.Id IS NULL;
GO

/* =============================================================================
   Generador: ARS.Intermediarios (base 20,000 x escala)
   - Requiere: 03_Contactos.sql
   - Script para SQL Server 2022, ejecutable por ADO.NET (sin GO).
   - Desde contactos cualesquiera, sin reutilizar: mitad empresas y mitad personas adultas,
     tomados despues de los tramos de contratantes y prestadores (ver 06_Contratantes.sql).
   - NumeroIntermediario = INT- + 8 digitos.
   - Idempotente: no hace nada si la tabla ya tiene registros.
   ============================================================================= */

SET NOCOUNT ON;

DECLARE @Escala DECIMAL(18, 6) = @@ESCALA@@;
DECLARE @Total INT = CAST(ROUND(20000 * @Escala, 0) AS INT);
IF @Total < 1 SET @Total = 1;
DECLARE @DesdeEmpresas INT = CAST(ROUND(@Total * 0.5, 0) AS INT);
DECLARE @DesdePersonas INT = @Total - @DesdeEmpresas;

DECLARE @Contratantes INT = CAST(ROUND(14000 * @Escala, 0) AS INT);
IF @Contratantes < 1 SET @Contratantes = 1;
DECLARE @ContratantesEmpresa INT = CAST(ROUND(@Contratantes * 0.8, 0) AS INT);
DECLARE @ContratantesPersona INT = @Contratantes - @ContratantesEmpresa;

DECLARE @Prestadores INT = CAST(ROUND(10000 * @Escala, 0) AS INT);
IF @Prestadores < 1 SET @Prestadores = 1;
DECLARE @Medicos INT = CAST(ROUND(@Prestadores * 0.4, 0) AS INT);
DECLARE @PrestadoresEmpresa INT = @Prestadores - @Medicos;

DECLARE @OffsetEmpresas INT = @ContratantesEmpresa + @PrestadoresEmpresa;
DECLARE @OffsetPersonas INT = @ContratantesPersona + @Medicos;

IF NOT EXISTS (SELECT 1 FROM [ARS].[Intermediarios])
BEGIN
    INSERT INTO [ARS].[Intermediarios] (IdContacto, NumeroIntermediario, CreadoPor, FechaCreacion, Activo)
    SELECT x.IdContacto, N'INT-' + RIGHT('00000000' + CAST(x.Orden AS VARCHAR(8)), 8), N'Sistema', SYSUTCDATETIME(), 1
    FROM (
        SELECT c.Id AS IdContacto, m.Numero - @OffsetEmpresas AS Orden
        FROM [Relaciones].[Contactos] AS c
        INNER JOIN [Relaciones].[Empresas] AS e ON e.Id = c.IdEmpresa
        CROSS APPLY (SELECT Numero = CAST(SUBSTRING(e.RNC, 2, 7) AS INT)) AS m
        WHERE m.Numero BETWEEN @OffsetEmpresas + 1 AND @OffsetEmpresas + @DesdeEmpresas
        UNION ALL
        SELECT c.Id, @DesdeEmpresas + (n.Numero + 1) / 2 - @OffsetPersonas
        FROM [Relaciones].[Contactos] AS c
        INNER JOIN [Relaciones].[Personas] AS p ON p.Id = c.IdPersona
        CROSS APPLY (SELECT Numero = CAST(SUBSTRING(p.NumeroDocumento, 4, 7) AS INT)) AS n
        WHERE n.Numero % 2 = 1 AND (n.Numero + 1) / 2 BETWEEN @OffsetPersonas + 1 AND @OffsetPersonas + @DesdePersonas
    ) AS x
    ORDER BY x.Orden;
END;

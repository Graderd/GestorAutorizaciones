/* =============================================================================
   Generador: ARS.Contratantes (base 14,000 x escala)
   - Requiere: 03_Contactos.sql
   - Script para SQL Server 2022, ejecutable por ADO.NET (sin GO).
   - 80 % desde contactos empresa y 20 % desde contactos persona adultos.
   - Reparto de contactos sin reutilizar entre roles (06, 07 y 08 usan los mismos tramos):
       empresas m:        [1, Ce] contratantes | (Ce, Ce+Pe] prestadores | (Ce+Pe, Ce+Pe+Ie] intermediarios
       adultos t=(n+1)/2: [1, Cp] contratantes | (Cp, Cp+Pm] medicos     | (Cp+Pm, Cp+Pm+Ip] intermediarios
   - NumeroContratante = CON- + 8 digitos.
   - Idempotente: no hace nada si la tabla ya tiene registros.
   ============================================================================= */

SET NOCOUNT ON;

DECLARE @Escala DECIMAL(18, 6) = @@ESCALA@@;
DECLARE @Total INT = CAST(ROUND(14000 * @Escala, 0) AS INT);
IF @Total < 1 SET @Total = 1;
DECLARE @DesdeEmpresas INT = CAST(ROUND(@Total * 0.8, 0) AS INT);
DECLARE @DesdePersonas INT = @Total - @DesdeEmpresas;

IF NOT EXISTS (SELECT 1 FROM [ARS].[Contratantes])
BEGIN
    INSERT INTO [ARS].[Contratantes] (IdContacto, NumeroContratante, CreadoPor, FechaCreacion, Activo)
    SELECT x.IdContacto, N'CON-' + RIGHT('00000000' + CAST(x.Orden AS VARCHAR(8)), 8), N'Sistema', SYSUTCDATETIME(), 1
    FROM (
        SELECT c.Id AS IdContacto, m.Numero AS Orden
        FROM [Relaciones].[Contactos] AS c
        INNER JOIN [Relaciones].[Empresas] AS e ON e.Id = c.IdEmpresa
        CROSS APPLY (SELECT Numero = CAST(SUBSTRING(e.RNC, 2, 7) AS INT)) AS m
        WHERE m.Numero BETWEEN 1 AND @DesdeEmpresas
        UNION ALL
        SELECT c.Id, @DesdeEmpresas + (n.Numero + 1) / 2
        FROM [Relaciones].[Contactos] AS c
        INNER JOIN [Relaciones].[Personas] AS p ON p.Id = c.IdPersona
        CROSS APPLY (SELECT Numero = CAST(SUBSTRING(p.NumeroDocumento, 4, 7) AS INT)) AS n
        WHERE n.Numero % 2 = 1 AND (n.Numero + 1) / 2 BETWEEN 1 AND @DesdePersonas
    ) AS x
    ORDER BY x.Orden;
END;

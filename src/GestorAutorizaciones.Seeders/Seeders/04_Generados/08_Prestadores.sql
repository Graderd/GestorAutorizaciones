/* =============================================================================
   Generador: ARS.Prestadores (base 10,000 x escala)
   - Requiere: 03_Contactos.sql y ARS.TiposPrestadores
   - Script para SQL Server 2022, ejecutable por ADO.NET (sin GO).
   - 40 % MEDICO (contactos persona adultos); 25 % FARMACIA, 20 % CLINICA y 15 % LABORATORIO
     (contactos empresa), tomados de los tramos descritos en 06_Contratantes.sql.
   - NumeroPrestador = PRE- + 8 digitos.
   - Idempotente: no hace nada si la tabla ya tiene registros.
   ============================================================================= */

SET NOCOUNT ON;

DECLARE @Escala DECIMAL(18, 6) = @@ESCALA@@;
DECLARE @Total INT = CAST(ROUND(10000 * @Escala, 0) AS INT);
IF @Total < 1 SET @Total = 1;
DECLARE @Medicos INT = CAST(ROUND(@Total * 0.40, 0) AS INT);
DECLARE @Farmacias INT = CAST(ROUND(@Total * 0.25, 0) AS INT);
DECLARE @Clinicas INT = CAST(ROUND(@Total * 0.20, 0) AS INT);
DECLARE @Laboratorios INT = @Total - @Medicos - @Farmacias - @Clinicas;
IF @Laboratorios < 0 SET @Laboratorios = 0;

DECLARE @Contratantes INT = CAST(ROUND(14000 * @Escala, 0) AS INT);
IF @Contratantes < 1 SET @Contratantes = 1;
DECLARE @ContratantesEmpresa INT = CAST(ROUND(@Contratantes * 0.8, 0) AS INT);
DECLARE @ContratantesPersona INT = @Contratantes - @ContratantesEmpresa;

DECLARE @IdMedico UNIQUEIDENTIFIER = (SELECT Id FROM [ARS].[TiposPrestadores] WHERE Codigo = N'MEDICO');
DECLARE @IdFarmacia UNIQUEIDENTIFIER = (SELECT Id FROM [ARS].[TiposPrestadores] WHERE Codigo = N'FARMACIA');
DECLARE @IdClinica UNIQUEIDENTIFIER = (SELECT Id FROM [ARS].[TiposPrestadores] WHERE Codigo = N'CLINICA');
DECLARE @IdLaboratorio UNIQUEIDENTIFIER = (SELECT Id FROM [ARS].[TiposPrestadores] WHERE Codigo = N'LABORATORIO');

IF NOT EXISTS (SELECT 1 FROM [ARS].[Prestadores])
BEGIN
    INSERT INTO [ARS].[Prestadores] (IdContacto, NumeroPrestador, IdTipoPrestador, CreadoPor, FechaCreacion, Activo)
    SELECT x.IdContacto, N'PRE-' + RIGHT('00000000' + CAST(x.Orden AS VARCHAR(8)), 8), x.IdTipoPrestador, N'Sistema', SYSUTCDATETIME(), 1
    FROM (
        SELECT c.Id AS IdContacto, t.Posicion AS Orden, @IdMedico AS IdTipoPrestador
        FROM [Relaciones].[Contactos] AS c
        INNER JOIN [Relaciones].[Personas] AS p ON p.Id = c.IdPersona
        CROSS APPLY (SELECT Numero = CAST(SUBSTRING(p.NumeroDocumento, 4, 7) AS INT)) AS n
        CROSS APPLY (SELECT Posicion = (n.Numero + 1) / 2 - @ContratantesPersona) AS t
        WHERE n.Numero % 2 = 1 AND t.Posicion BETWEEN 1 AND @Medicos
        UNION ALL
        SELECT c.Id, @Medicos + j.Posicion,
               CASE
                   WHEN j.Posicion <= @Farmacias THEN @IdFarmacia
                   WHEN j.Posicion <= @Farmacias + @Clinicas THEN @IdClinica
                   ELSE @IdLaboratorio
               END
        FROM [Relaciones].[Contactos] AS c
        INNER JOIN [Relaciones].[Empresas] AS e ON e.Id = c.IdEmpresa
        CROSS APPLY (SELECT Posicion = CAST(SUBSTRING(e.RNC, 2, 7) AS INT) - @ContratantesEmpresa) AS j
        WHERE j.Posicion BETWEEN 1 AND @Farmacias + @Clinicas + @Laboratorios
    ) AS x
    ORDER BY x.Orden;
END;

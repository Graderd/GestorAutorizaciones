/* =============================================================================
   Generador: Relaciones.Contactos (uno por persona y uno por empresa)
   - Requiere: 01_Personas.sql y 02_Empresas.sql
   - Script para SQL Server 2022, ejecutable por ADO.NET (sin GO).
   - El orden de insercion sigue el secuencial de la cedula (n) y del RNC (m).
   - Idempotente: no hace nada si la tabla ya tiene registros.
   ============================================================================= */

SET NOCOUNT ON;

DECLARE @TamanioLote INT = 100000;

IF NOT EXISTS (SELECT 1 FROM [Relaciones].[Contactos])
BEGIN
    DROP TABLE IF EXISTS #Personas;
    DROP TABLE IF EXISTS #Empresas;

    CREATE TABLE #Personas (Numero INT PRIMARY KEY, IdPersona UNIQUEIDENTIFIER NOT NULL);
    CREATE TABLE #Empresas (Numero INT PRIMARY KEY, IdEmpresa UNIQUEIDENTIFIER NOT NULL);

    INSERT INTO #Personas (Numero, IdPersona)
    SELECT CAST(SUBSTRING(p.NumeroDocumento, 4, 7) AS INT), p.Id
    FROM [Relaciones].[Personas] AS p;

    INSERT INTO #Empresas (Numero, IdEmpresa)
    SELECT CAST(SUBSTRING(e.RNC, 2, 7) AS INT), e.Id
    FROM [Relaciones].[Empresas] AS e;

    DECLARE @Inicio INT;
    DECLARE @Maximo INT;

    SELECT @Inicio = MIN(Numero), @Maximo = MAX(Numero) FROM #Personas;
    WHILE @Inicio <= @Maximo
    BEGIN
        INSERT INTO [Relaciones].[Contactos] (IdPersona, IdEmpresa, EsPersona, CreadoPor, FechaCreacion, Activo)
        SELECT p.IdPersona, NULL, 1, N'Sistema', SYSUTCDATETIME(), 1
        FROM #Personas AS p
        WHERE p.Numero BETWEEN @Inicio AND @Inicio + @TamanioLote - 1
        ORDER BY p.Numero;

        SET @Inicio = @Inicio + @TamanioLote;
    END;

    SELECT @Inicio = MIN(Numero), @Maximo = MAX(Numero) FROM #Empresas;
    WHILE @Inicio <= @Maximo
    BEGIN
        INSERT INTO [Relaciones].[Contactos] (IdPersona, IdEmpresa, EsPersona, CreadoPor, FechaCreacion, Activo)
        SELECT NULL, e.IdEmpresa, 0, N'Sistema', SYSUTCDATETIME(), 1
        FROM #Empresas AS e
        WHERE e.Numero BETWEEN @Inicio AND @Inicio + @TamanioLote - 1
        ORDER BY e.Numero;

        SET @Inicio = @Inicio + @TamanioLote;
    END;

    DROP TABLE IF EXISTS #Personas;
    DROP TABLE IF EXISTS #Empresas;
END;

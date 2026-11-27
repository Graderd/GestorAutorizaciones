/* =============================================================================
   Generador: ARS.Afiliados (base 500,000 x escala)
   - Requiere: 01_Personas.sql, 06_Contratantes.sql y ARS.TipoAfiliados
   - Script para SQL Server 2022, ejecutable por ADO.NET (sin GO).
   - 60 % titulares: personas adultas (n impar) en orden, con contratante asignado por modulo.
   - 40 % dependientes: primero personas menores (n par) y, si no alcanzan, adultos no titulares;
     cada uno apunta a un titular (por modulo) y copia su IdContratante.
   - NumeroAfiliado = AF + 9 digitos (titulares 1..T, dependientes T+1..A).
   - Idempotente: no hace nada si la tabla ya tiene registros.
   ============================================================================= */

SET NOCOUNT ON;

DECLARE @Escala DECIMAL(18, 6) = @@ESCALA@@;
DECLARE @Total INT = CAST(ROUND(500000 * @Escala, 0) AS INT);
IF @Total < 1 SET @Total = 1;
DECLARE @Titulares INT = CAST(ROUND(@Total * 0.6, 0) AS INT);
IF @Titulares < 1 SET @Titulares = 1;
DECLARE @Dependientes INT = @Total - @Titulares;
DECLARE @TamanioLote INT = 100000;

IF NOT EXISTS (SELECT 1 FROM [ARS].[Afiliados])
BEGIN
    DROP TABLE IF EXISTS #Adultos;
    DROP TABLE IF EXISTS #CandidatosDependientes;
    DROP TABLE IF EXISTS #Contratantes;
    DROP TABLE IF EXISTS #Titulares;

    CREATE TABLE #Adultos (Indice INT PRIMARY KEY, IdPersona UNIQUEIDENTIFIER NOT NULL);
    CREATE TABLE #CandidatosDependientes (Indice INT PRIMARY KEY, IdPersona UNIQUEIDENTIFIER NOT NULL);
    CREATE TABLE #Contratantes (Indice INT PRIMARY KEY, IdContratante UNIQUEIDENTIFIER NOT NULL);
    CREATE TABLE #Titulares (Indice INT PRIMARY KEY, IdAfiliado UNIQUEIDENTIFIER NOT NULL, IdContratante UNIQUEIDENTIFIER NOT NULL);

    DECLARE @IdTitular UNIQUEIDENTIFIER = (SELECT Id FROM [ARS].[TipoAfiliados] WHERE Codigo = N'TITULAR');
    DECLARE @IdDependiente UNIQUEIDENTIFIER = (SELECT Id FROM [ARS].[TipoAfiliados] WHERE Codigo = N'DEPENDIENTE');

    INSERT INTO #Adultos (Indice, IdPersona)
    SELECT (n.Numero + 1) / 2, p.Id
    FROM [Relaciones].[Personas] AS p
    CROSS APPLY (SELECT Numero = CAST(SUBSTRING(p.NumeroDocumento, 4, 7) AS INT)) AS n
    WHERE n.Numero % 2 = 1;

    INSERT INTO #CandidatosDependientes (Indice, IdPersona)
    SELECT TOP (@Dependientes) ROW_NUMBER() OVER (ORDER BY x.Grupo, x.Numero), x.IdPersona
    FROM (
        SELECT 0 AS Grupo, n.Numero, p.Id AS IdPersona
        FROM [Relaciones].[Personas] AS p
        CROSS APPLY (SELECT Numero = CAST(SUBSTRING(p.NumeroDocumento, 4, 7) AS INT)) AS n
        WHERE n.Numero % 2 = 0
        UNION ALL
        SELECT 1, a.Indice, a.IdPersona
        FROM #Adultos AS a
        WHERE a.Indice > @Titulares
    ) AS x
    ORDER BY x.Grupo, x.Numero;

    INSERT INTO #Contratantes (Indice, IdContratante)
    SELECT ROW_NUMBER() OVER (ORDER BY c.NumeroContratante), c.Id
    FROM [ARS].[Contratantes] AS c
    WHERE c.Activo = 1;

    DECLARE @CantidadContratantes INT = (SELECT COUNT(*) FROM #Contratantes);
    DECLARE @Inicio INT = 1;
    DECLARE @Fin INT;

    WHILE @Inicio <= @Titulares
    BEGIN
        SET @Fin = IIF(@Inicio + @TamanioLote - 1 > @Titulares, @Titulares, @Inicio + @TamanioLote - 1);

        INSERT INTO [ARS].[Afiliados] (IdTipoAfiliado, IdPersona, IdTitular, IdContratante, NumeroAfiliado, CreadoPor, FechaCreacion, Activo)
        SELECT @IdTitular, a.IdPersona, NULL, c.IdContratante,
               N'AF' + RIGHT('000000000' + CAST(a.Indice AS VARCHAR(9)), 9),
               N'Sistema', SYSUTCDATETIME(), 1
        FROM #Adultos AS a
        CROSS APPLY (SELECT HashContratante = ABS(CAST(CHECKSUM(HASHBYTES('MD5', CONCAT(a.Indice, 'contratante'))) AS BIGINT))) AS h
        INNER JOIN #Contratantes AS c ON c.Indice = h.HashContratante % @CantidadContratantes + 1
        WHERE a.Indice BETWEEN @Inicio AND @Fin
        ORDER BY a.Indice;

        SET @Inicio = @Fin + 1;
    END;

    INSERT INTO #Titulares (Indice, IdAfiliado, IdContratante)
    SELECT CAST(SUBSTRING(af.NumeroAfiliado, 3, 9) AS INT), af.Id, af.IdContratante
    FROM [ARS].[Afiliados] AS af
    WHERE af.IdTipoAfiliado = @IdTitular;

    DECLARE @CantidadTitulares INT = (SELECT COUNT(*) FROM #Titulares);
    SET @Inicio = 1;

    WHILE @Inicio <= @Dependientes
    BEGIN
        SET @Fin = IIF(@Inicio + @TamanioLote - 1 > @Dependientes, @Dependientes, @Inicio + @TamanioLote - 1);

        INSERT INTO [ARS].[Afiliados] (IdTipoAfiliado, IdPersona, IdTitular, IdContratante, NumeroAfiliado, CreadoPor, FechaCreacion, Activo)
        SELECT @IdDependiente, d.IdPersona, t.IdAfiliado, t.IdContratante,
               N'AF' + RIGHT('000000000' + CAST(@Titulares + d.Indice AS VARCHAR(9)), 9),
               N'Sistema', SYSUTCDATETIME(), 1
        FROM #CandidatosDependientes AS d
        CROSS APPLY (SELECT HashTitular = ABS(CAST(CHECKSUM(HASHBYTES('MD5', CONCAT(d.Indice, 'titular'))) AS BIGINT))) AS h
        INNER JOIN #Titulares AS t ON t.Indice = h.HashTitular % @CantidadTitulares + 1
        WHERE d.Indice BETWEEN @Inicio AND @Fin
        ORDER BY d.Indice;

        SET @Inicio = @Fin + 1;
    END;

    DROP TABLE IF EXISTS #Adultos;
    DROP TABLE IF EXISTS #CandidatosDependientes;
    DROP TABLE IF EXISTS #Contratantes;
    DROP TABLE IF EXISTS #Titulares;
END;

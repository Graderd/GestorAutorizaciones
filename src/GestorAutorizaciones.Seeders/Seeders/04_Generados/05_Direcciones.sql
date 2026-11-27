/* =============================================================================
   Generador: Relaciones.Direcciones de contactos (una por contacto)
   - Requiere: 03_Contactos.sql y el catalogo de barrios y sub barrios.
   - Script para SQL Server 2022, ejecutable por ADO.NET (sin GO).
   - Barrio por modulo sobre la lista de barrios; sub barrio del barrio cuando exista.
   - Tipo: CASA para personas; TRABAJO / OTRO alternados para empresas.
   - Idempotente: no hace nada si ya hay direcciones de contactos.
   ============================================================================= */

SET NOCOUNT ON;

DECLARE @TamanioLote INT = 100000;

IF NOT EXISTS (SELECT 1 FROM [Relaciones].[Direcciones] WHERE IdContacto IS NOT NULL)
BEGIN
    DROP TABLE IF EXISTS #Propietarios;
    DROP TABLE IF EXISTS #Barrios;
    DROP TABLE IF EXISTS #SubBarrios;
    DROP TABLE IF EXISTS #Calles;

    CREATE TABLE #Propietarios (Numero INT PRIMARY KEY, IdContacto UNIQUEIDENTIFIER NOT NULL, IdTipoDireccion UNIQUEIDENTIFIER NOT NULL, EsPersona BIT NOT NULL);
    CREATE TABLE #Barrios (Indice INT PRIMARY KEY, IdBarrio UNIQUEIDENTIFIER NOT NULL, CantidadSubBarrios INT NOT NULL);
    CREATE TABLE #SubBarrios (IdBarrio UNIQUEIDENTIFIER NOT NULL, Orden INT NOT NULL, IdSubBarrio UNIQUEIDENTIFIER NOT NULL, PRIMARY KEY (IdBarrio, Orden));
    CREATE TABLE #Calles (Indice INT PRIMARY KEY, Calle NVARCHAR(100) NOT NULL);

    INSERT INTO #Calles (Indice, Calle)
    SELECT ROW_NUMBER() OVER (ORDER BY v.Calle), v.Calle
    FROM (VALUES
        (N'Calle Duarte'), (N'Avenida 27 de Febrero'), (N'Avenida Winston Churchill'), (N'Avenida Abraham Lincoln'),
        (N'Calle El Conde'), (N'Avenida John F. Kennedy'), (N'Avenida Máximo Gómez'), (N'Avenida San Martín'),
        (N'Avenida Independencia'), (N'Avenida George Washington'), (N'Calle Las Damas'), (N'Calle Padre Billini'),
        (N'Avenida Tiradentes'), (N'Avenida Núñez de Cáceres'), (N'Avenida Sarasota'), (N'Calle Arzobispo Meriño'),
        (N'Avenida Bolívar'), (N'Calle Mercedes'), (N'Calle Restauración'), (N'Avenida Estrella Sadhalá'),
        (N'Calle del Sol'), (N'Avenida Juan Pablo Duarte'), (N'Calle Sánchez'), (N'Calle Mella'),
        (N'Calle Principal'), (N'Calle Primera'), (N'Calle Segunda'), (N'Calle Tercera'),
        (N'Avenida Las Américas'), (N'Avenida Charles de Gaulle')
    ) AS v (Calle);

    INSERT INTO #Barrios (Indice, IdBarrio, CantidadSubBarrios)
    SELECT ROW_NUMBER() OVER (ORDER BY b.Codigo), b.Id,
           (SELECT COUNT(*) FROM [Localidades].[SubBarrios] AS sb WHERE sb.IdBarrio = b.Id AND sb.Activo = 1)
    FROM [Localidades].[Barrios] AS b
    WHERE b.Activo = 1;

    INSERT INTO #SubBarrios (IdBarrio, Orden, IdSubBarrio)
    SELECT sb.IdBarrio, ROW_NUMBER() OVER (PARTITION BY sb.IdBarrio ORDER BY sb.Codigo), sb.Id
    FROM [Localidades].[SubBarrios] AS sb
    WHERE sb.Activo = 1;

    DECLARE @IdCasa UNIQUEIDENTIFIER = (SELECT Id FROM [Relaciones].[TipoDirecciones] WHERE Codigo = N'CASA');
    DECLARE @IdTrabajo UNIQUEIDENTIFIER = (SELECT Id FROM [Relaciones].[TipoDirecciones] WHERE Codigo = N'TRABAJO');
    DECLARE @IdOtro UNIQUEIDENTIFIER = (SELECT Id FROM [Relaciones].[TipoDirecciones] WHERE Codigo = N'OTRO');
    DECLARE @MaximoPersona INT = (SELECT ISNULL(MAX(CAST(SUBSTRING(NumeroDocumento, 4, 7) AS INT)), 0) FROM [Relaciones].[Personas]);
    DECLARE @CantidadBarrios INT = (SELECT COUNT(*) FROM #Barrios);
    DECLARE @CantidadCalles INT = (SELECT COUNT(*) FROM #Calles);

    INSERT INTO #Propietarios (Numero, IdContacto, IdTipoDireccion, EsPersona)
    SELECT CAST(SUBSTRING(p.NumeroDocumento, 4, 7) AS INT), c.Id, @IdCasa, 1
    FROM [Relaciones].[Contactos] AS c
    INNER JOIN [Relaciones].[Personas] AS p ON p.Id = c.IdPersona;

    INSERT INTO #Propietarios (Numero, IdContacto, IdTipoDireccion, EsPersona)
    SELECT @MaximoPersona + m.Numero, c.Id, IIF(m.Numero % 2 = 0, @IdTrabajo, @IdOtro), 0
    FROM [Relaciones].[Contactos] AS c
    INNER JOIN [Relaciones].[Empresas] AS e ON e.Id = c.IdEmpresa
    CROSS APPLY (SELECT Numero = CAST(SUBSTRING(e.RNC, 2, 7) AS INT)) AS m;

    DECLARE @Inicio INT;
    DECLARE @Maximo INT;
    SELECT @Inicio = MIN(Numero), @Maximo = MAX(Numero) FROM #Propietarios;

    WHILE @Inicio <= @Maximo
    BEGIN
        INSERT INTO [Relaciones].[Direcciones] (IdTipoDireccion, IdContacto, IdAfiliado, Calle, NumeroCalle, NumeroCasaApartamento, Referencia, IdSubBarrio, IdBarrio, Predeterminada, CreadoPor, FechaCreacion, Activo)
        SELECT p.IdTipoDireccion, p.IdContacto, NULL, ca.Calle,
               CAST(h.HashNumero % 250 + 1 AS NVARCHAR(20)),
               CASE
                   WHEN p.EsPersona = 0 THEN N'Local ' + CAST(h.HashNumero % 40 + 1 AS NVARCHAR(10))
                   WHEN h.HashNumero % 3 = 0 THEN N'Apto. ' + CAST(h.HashNumero % 12 + 1 AS NVARCHAR(10)) + CHOOSE(h.HashNumero % 4 + 1, N'A', N'B', N'C', N'D')
               END,
               NULL, sb.IdSubBarrio, b.IdBarrio, 1, N'Sistema', SYSUTCDATETIME(), 1
        FROM #Propietarios AS p
        CROSS APPLY (SELECT
            HashBarrio = ABS(CAST(CHECKSUM(HASHBYTES('MD5', CONCAT(p.Numero, 'barrio'))) AS BIGINT)),
            HashCalle = ABS(CAST(CHECKSUM(HASHBYTES('MD5', CONCAT(p.Numero, 'calle'))) AS BIGINT)),
            HashNumero = ABS(CAST(CHECKSUM(HASHBYTES('MD5', CONCAT(p.Numero, 'numero'))) AS BIGINT))) AS h
        INNER JOIN #Barrios AS b ON b.Indice = h.HashBarrio % @CantidadBarrios + 1
        INNER JOIN #Calles AS ca ON ca.Indice = h.HashCalle % @CantidadCalles + 1
        LEFT JOIN #SubBarrios AS sb ON sb.IdBarrio = b.IdBarrio AND sb.Orden = h.HashBarrio % NULLIF(b.CantidadSubBarrios, 0) + 1
        WHERE p.Numero BETWEEN @Inicio AND @Inicio + @TamanioLote - 1
        ORDER BY p.Numero;

        SET @Inicio = @Inicio + @TamanioLote;
    END;

    DROP TABLE IF EXISTS #Propietarios;
    DROP TABLE IF EXISTS #Barrios;
    DROP TABLE IF EXISTS #SubBarrios;
    DROP TABLE IF EXISTS #Calles;
END;

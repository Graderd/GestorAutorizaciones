/* =============================================================================
   Generador: ARS.Autorizaciones y ARS.AutorizacionesDetalle (base 2,000,000 x escala)
   - Requiere: 07_Intermediarios.sql, 08_Prestadores.sql, 09_Afiliados.sql, servicios,
     compatibilidad prestador-servicio y la regla general de ARS.ReglasDistribucion.
   - Script para SQL Server 2022, ejecutable por ADO.NET (sin GO).
   - Afiliado, prestador e intermediario por modulo; IdContratante del afiliado.
   - FechaAutorizacion en los ultimos 3 anios; 5 % inactivas con motivo 'Generado para pruebas'.
   - 1 a 4 detalles con servicios distintos y compatibles con el tipo de prestador;
     montos entre 500.00 y 150,000.00; MontoArs = ROUND(MontoReclamado * PorcentajeArs / 100, 2)
     (mismo redondeo que ReglaDistribucion.Calcular); MontoAfiliado = MontoReclamado - MontoArs.
   - NumeroAutorizacion desde ARS.SecuenciaAutorizaciones (sp_sequence_get_range por lote).
   - Idempotente: no hace nada si la tabla ya tiene registros.
   ============================================================================= */

SET NOCOUNT ON;

DECLARE @Escala DECIMAL(18, 6) = @@ESCALA@@;
DECLARE @Total INT = CAST(ROUND(2000000 * @Escala, 0) AS INT);
IF @Total < 1 SET @Total = 1;
DECLARE @TamanioLote INT = 100000;
DECLARE @SegundosTresAnios INT = 3 * 365 * 86400;
DECLARE @Ahora DATETIME2 = SYSUTCDATETIME();

IF NOT EXISTS (SELECT 1 FROM [ARS].[Autorizaciones])
BEGIN
    DECLARE @PorcentajeArs DECIMAL(5, 2) = (
        SELECT TOP (1) r.PorcentajeArs
        FROM [ARS].[ReglasDistribucion] AS r
        WHERE r.IdTipoServicio IS NULL AND r.Activo = 1
          AND r.VigenteDesde <= @Ahora AND (r.VigenteHasta IS NULL OR r.VigenteHasta > @Ahora)
        ORDER BY r.VigenteDesde DESC);

    IF @PorcentajeArs IS NULL
        THROW 50001, N'No existe una regla general de distribucion vigente.', 1;

    DROP TABLE IF EXISTS #Afiliados;
    DROP TABLE IF EXISTS #Prestadores;
    DROP TABLE IF EXISTS #Intermediarios;
    DROP TABLE IF EXISTS #Servicios;
    DROP TABLE IF EXISTS #CantidadServicios;
    DROP TABLE IF EXISTS #Lote;
    DROP TABLE IF EXISTS #LoteDetalle;

    CREATE TABLE #Afiliados (Indice INT PRIMARY KEY, IdAfiliado UNIQUEIDENTIFIER NOT NULL, IdContratante UNIQUEIDENTIFIER NOT NULL);
    CREATE TABLE #Prestadores (Indice INT PRIMARY KEY, IdPrestador UNIQUEIDENTIFIER NOT NULL, IdTipoPrestador UNIQUEIDENTIFIER NOT NULL);
    CREATE TABLE #Intermediarios (Indice INT PRIMARY KEY, IdIntermediario UNIQUEIDENTIFIER NOT NULL);
    CREATE TABLE #Servicios (IdTipoPrestador UNIQUEIDENTIFIER NOT NULL, Indice INT NOT NULL, IdServicio UNIQUEIDENTIFIER NOT NULL, PRIMARY KEY (IdTipoPrestador, Indice));
    CREATE TABLE #CantidadServicios (IdTipoPrestador UNIQUEIDENTIFIER PRIMARY KEY, Cantidad INT NOT NULL);
    CREATE TABLE #Lote (
        Numero INT PRIMARY KEY,
        NumeroAutorizacion NVARCHAR(20) NOT NULL,
        IdAfiliado UNIQUEIDENTIFIER NOT NULL,
        IdContratante UNIQUEIDENTIFIER NOT NULL,
        IdPrestador UNIQUEIDENTIFIER NOT NULL,
        IdTipoPrestador UNIQUEIDENTIFIER NOT NULL,
        IdIntermediario UNIQUEIDENTIFIER NOT NULL,
        FechaAutorizacion DATETIME2 NOT NULL,
        Inactiva BIT NOT NULL,
        CantidadDetalles INT NOT NULL,
        BaseServicio BIGINT NOT NULL,
        CantidadServicios INT NOT NULL);
    CREATE TABLE #LoteDetalle (
        Numero INT NOT NULL,
        Linea INT NOT NULL,
        IdServicio UNIQUEIDENTIFIER NOT NULL,
        MontoReclamado DECIMAL(18, 2) NOT NULL,
        MontoArs DECIMAL(18, 2) NOT NULL,
        PRIMARY KEY (Numero, Linea));

    INSERT INTO #Afiliados (Indice, IdAfiliado, IdContratante)
    SELECT ROW_NUMBER() OVER (ORDER BY a.NumeroAfiliado), a.Id, a.IdContratante
    FROM [ARS].[Afiliados] AS a
    WHERE a.Activo = 1;

    INSERT INTO #Prestadores (Indice, IdPrestador, IdTipoPrestador)
    SELECT ROW_NUMBER() OVER (ORDER BY p.NumeroPrestador), p.Id, p.IdTipoPrestador
    FROM [ARS].[Prestadores] AS p
    WHERE p.Activo = 1
      AND EXISTS (
          SELECT 1 FROM [ARS].[TiposPrestadoresTiposServicios] AS c
          INNER JOIN [ARS].[Servicios] AS s ON s.IdTipoServicio = c.IdTipoServicio AND s.Activo = 1
          WHERE c.IdTipoPrestador = p.IdTipoPrestador AND c.Activo = 1);

    INSERT INTO #Intermediarios (Indice, IdIntermediario)
    SELECT ROW_NUMBER() OVER (ORDER BY i.NumeroIntermediario), i.Id
    FROM [ARS].[Intermediarios] AS i
    WHERE i.Activo = 1;

    INSERT INTO #Servicios (IdTipoPrestador, Indice, IdServicio)
    SELECT c.IdTipoPrestador, ROW_NUMBER() OVER (PARTITION BY c.IdTipoPrestador ORDER BY s.Codigo), s.Id
    FROM [ARS].[TiposPrestadoresTiposServicios] AS c
    INNER JOIN [ARS].[Servicios] AS s ON s.IdTipoServicio = c.IdTipoServicio
    WHERE c.Activo = 1 AND s.Activo = 1;

    INSERT INTO #CantidadServicios (IdTipoPrestador, Cantidad)
    SELECT IdTipoPrestador, COUNT(*) FROM #Servicios GROUP BY IdTipoPrestador;

    DECLARE @CantidadAfiliados INT = (SELECT COUNT(*) FROM #Afiliados);
    DECLARE @CantidadPrestadores INT = (SELECT COUNT(*) FROM #Prestadores);
    DECLARE @CantidadIntermediarios INT = (SELECT COUNT(*) FROM #Intermediarios);

    IF @CantidadAfiliados = 0 OR @CantidadPrestadores = 0 OR @CantidadIntermediarios = 0
        THROW 50002, N'Faltan afiliados, prestadores o intermediarios para generar autorizaciones.', 1;

    DECLARE @Inicio INT = 1;
    DECLARE @Fin INT;
    DECLARE @Cantidad INT;
    DECLARE @PrimerValor SQL_VARIANT;
    DECLARE @PrimerNumero BIGINT;

    WHILE @Inicio <= @Total
    BEGIN
        SET @Fin = IIF(@Inicio + @TamanioLote - 1 > @Total, @Total, @Inicio + @TamanioLote - 1);
        SET @Cantidad = @Fin - @Inicio + 1;

        EXEC sys.sp_sequence_get_range
            @sequence_name = N'ARS.SecuenciaAutorizaciones',
            @range_size = @Cantidad,
            @range_first_value = @PrimerValor OUTPUT;
        SET @PrimerNumero = CAST(@PrimerValor AS BIGINT);

        TRUNCATE TABLE #Lote;
        TRUNCATE TABLE #LoteDetalle;

        INSERT INTO #Lote (Numero, NumeroAutorizacion, IdAfiliado, IdContratante, IdPrestador, IdTipoPrestador, IdIntermediario, FechaAutorizacion, Inactiva, CantidadDetalles, BaseServicio, CantidadServicios)
        SELECT g.value,
               N'AUT-' + RIGHT('0000000000' + CAST(@PrimerNumero + g.value - @Inicio AS VARCHAR(10)), 10),
               af.IdAfiliado, af.IdContratante, pr.IdPrestador, pr.IdTipoPrestador, it.IdIntermediario,
               DATEADD(SECOND, -CAST(h.HashFecha % @SegundosTresAnios AS INT), @Ahora),
               IIF(h.HashEstado % 100 < 5, 1, 0),
               CAST(h.HashDetalles % 4 + 1 AS INT),
               h.HashServicio,
               cs.Cantidad
        FROM GENERATE_SERIES(@Inicio, @Fin) AS g
        CROSS APPLY (SELECT
            HashAfiliado = ABS(CAST(CHECKSUM(HASHBYTES('MD5', CONCAT(g.value, 'afiliado'))) AS BIGINT)),
            HashPrestador = ABS(CAST(CHECKSUM(HASHBYTES('MD5', CONCAT(g.value, 'prestador'))) AS BIGINT)),
            HashIntermediario = ABS(CAST(CHECKSUM(HASHBYTES('MD5', CONCAT(g.value, 'intermediario'))) AS BIGINT)),
            HashFecha = ABS(CAST(CHECKSUM(HASHBYTES('MD5', CONCAT(g.value, 'fecha'))) AS BIGINT)),
            HashEstado = ABS(CAST(CHECKSUM(HASHBYTES('MD5', CONCAT(g.value, 'estado'))) AS BIGINT)),
            HashDetalles = ABS(CAST(CHECKSUM(HASHBYTES('MD5', CONCAT(g.value, 'detalles'))) AS BIGINT)),
            HashServicio = ABS(CAST(CHECKSUM(HASHBYTES('MD5', CONCAT(g.value, 'servicio'))) AS BIGINT))) AS h
        INNER JOIN #Afiliados AS af ON af.Indice = h.HashAfiliado % @CantidadAfiliados + 1
        INNER JOIN #Prestadores AS pr ON pr.Indice = h.HashPrestador % @CantidadPrestadores + 1
        INNER JOIN #Intermediarios AS it ON it.Indice = h.HashIntermediario % @CantidadIntermediarios + 1
        INNER JOIN #CantidadServicios AS cs ON cs.IdTipoPrestador = pr.IdTipoPrestador;

        INSERT INTO #LoteDetalle (Numero, Linea, IdServicio, MontoReclamado, MontoArs)
        SELECT l.Numero, d.value, s.IdServicio, m.MontoReclamado,
               CAST(ROUND(m.MontoReclamado * @PorcentajeArs / 100, 2) AS DECIMAL(18, 2))
        FROM #Lote AS l
        CROSS JOIN GENERATE_SERIES(0, 3) AS d
        CROSS APPLY (SELECT MontoReclamado = CAST(500 + ABS(CAST(CHECKSUM(HASHBYTES('MD5', CONCAT(l.Numero, '-', d.value, 'monto'))) AS BIGINT)) % 14950001 / 100.0 AS DECIMAL(18, 2))) AS m
        INNER JOIN #Servicios AS s ON s.IdTipoPrestador = l.IdTipoPrestador AND s.Indice = (l.BaseServicio + d.value) % l.CantidadServicios + 1
        WHERE d.value < l.CantidadDetalles AND d.value < l.CantidadServicios;

        INSERT INTO [ARS].[Autorizaciones] (
            NumeroAutorizacion, IdAfiliado, IdPrestador, IdIntermediario, IdContratante, FechaAutorizacion,
            MontoReclamadoTotal, MontoArsTotal, MontoAfiliadoTotal, ClaveIdempotencia, HashSolicitud,
            MotivoInactivacion, FechaInactivacion, CreadoPor, FechaCreacion, UltimaActualizacionPor, UltimaFechaActualizacion, Activo)
        SELECT l.NumeroAutorizacion, l.IdAfiliado, l.IdPrestador, l.IdIntermediario, l.IdContratante, l.FechaAutorizacion,
               t.Reclamado, t.Ars, t.Reclamado - t.Ars, NEWID(), REPLICATE('0', 64),
               IIF(l.Inactiva = 1, N'Generado para pruebas', NULL),
               IIF(l.Inactiva = 1, @Ahora, NULL),
               N'Sistema', SYSUTCDATETIME(),
               IIF(l.Inactiva = 1, N'Sistema', NULL),
               IIF(l.Inactiva = 1, @Ahora, NULL),
               IIF(l.Inactiva = 1, 0, 1)
        FROM #Lote AS l
        INNER JOIN (
            SELECT Numero, SUM(MontoReclamado) AS Reclamado, SUM(MontoArs) AS Ars
            FROM #LoteDetalle
            GROUP BY Numero
        ) AS t ON t.Numero = l.Numero
        ORDER BY l.Numero;

        INSERT INTO [ARS].[AutorizacionesDetalle] (IdAutorizacion, IdServicio, MontoReclamado, PorcentajeCobertura, MontoArs, MontoAfiliado, CreadoPor, FechaCreacion, Activo)
        SELECT a.Id, d.IdServicio, d.MontoReclamado, @PorcentajeArs, d.MontoArs, d.MontoReclamado - d.MontoArs, N'Sistema', SYSUTCDATETIME(), 1
        FROM #LoteDetalle AS d
        INNER JOIN #Lote AS l ON l.Numero = d.Numero
        INNER JOIN [ARS].[Autorizaciones] AS a ON a.NumeroAutorizacion = l.NumeroAutorizacion
        ORDER BY d.Numero, d.Linea;

        SET @Inicio = @Fin + 1;
    END;

    DROP TABLE IF EXISTS #Afiliados;
    DROP TABLE IF EXISTS #Prestadores;
    DROP TABLE IF EXISTS #Intermediarios;
    DROP TABLE IF EXISTS #Servicios;
    DROP TABLE IF EXISTS #CantidadServicios;
    DROP TABLE IF EXISTS #Lote;
    DROP TABLE IF EXISTS #LoteDetalle;
END;

/* =============================================================================
   Generador: Relaciones.Telefonos y Relaciones.Direcciones de afiliados (uno de cada por afiliado)
   - Requiere: 04_Telefonos.sql, 05_Direcciones.sql y 09_Afiliados.sql
   - Script para SQL Server 2022, ejecutable por ADO.NET (sin GO).
   - Telefono: k = max(n personas) + max(m empresas) + a (a = secuencial del NumeroAfiliado),
     misma formula que 04_Telefonos.sql, por lo que no choca con los telefonos de contactos.
   - Tipo CASA para telefono y direccion; barrio por modulo y sub barrio cuando exista.
   - Idempotente: cada parte solo se ejecuta si aun no hay registros de afiliados.
   ============================================================================= */

SET NOCOUNT ON;

DECLARE @TamanioLote INT = 100000;
DECLARE @Inicio INT;
DECLARE @Maximo INT;

DROP TABLE IF EXISTS #Afiliados;
CREATE TABLE #Afiliados (Numero INT PRIMARY KEY, IdAfiliado UNIQUEIDENTIFIER NOT NULL);

INSERT INTO #Afiliados (Numero, IdAfiliado)
SELECT CAST(SUBSTRING(a.NumeroAfiliado, 3, 9) AS INT), a.Id
FROM [ARS].[Afiliados] AS a
WHERE a.NumeroAfiliado LIKE N'AF[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]';

IF NOT EXISTS (SELECT 1 FROM [Relaciones].[Telefonos] WHERE IdAfiliado IS NOT NULL)
BEGIN
    DECLARE @IdTelefonoCasa UNIQUEIDENTIFIER = (SELECT Id FROM [Relaciones].[TipoTelefonos] WHERE Codigo = N'CASA');
    DECLARE @Desplazamiento INT =
        (SELECT ISNULL(MAX(CAST(SUBSTRING(NumeroDocumento, 4, 7) AS INT)), 0) FROM [Relaciones].[Personas])
      + (SELECT ISNULL(MAX(CAST(SUBSTRING(RNC, 2, 7) AS INT)), 0) FROM [Relaciones].[Empresas]);

    SELECT @Inicio = MIN(Numero), @Maximo = MAX(Numero) FROM #Afiliados;
    WHILE @Inicio <= @Maximo
    BEGIN
        INSERT INTO [Relaciones].[Telefonos] (IdTipoTelefono, IdContacto, IdAfiliado, NumeroTelefono, Predeterminado, CreadoPor, FechaCreacion, Activo)
        SELECT @IdTelefonoCasa, NULL, a.IdAfiliado,
               CHOOSE(k.Valor % 3 + 1, '809', '829', '849')
                 + RIGHT('0000000' + CAST(k.Valor * 4567891 % 10000000 AS VARCHAR(7)), 7),
               1, N'Sistema', SYSUTCDATETIME(), 1
        FROM #Afiliados AS a
        CROSS APPLY (SELECT Valor = CAST(@Desplazamiento AS BIGINT) + a.Numero) AS k
        WHERE a.Numero BETWEEN @Inicio AND @Inicio + @TamanioLote - 1
        ORDER BY a.Numero;

        SET @Inicio = @Inicio + @TamanioLote;
    END;
END;

IF NOT EXISTS (SELECT 1 FROM [Relaciones].[Direcciones] WHERE IdAfiliado IS NOT NULL)
BEGIN
    DROP TABLE IF EXISTS #Barrios;
    DROP TABLE IF EXISTS #SubBarrios;
    DROP TABLE IF EXISTS #Calles;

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

    DECLARE @IdDireccionCasa UNIQUEIDENTIFIER = (SELECT Id FROM [Relaciones].[TipoDirecciones] WHERE Codigo = N'CASA');
    DECLARE @CantidadBarrios INT = (SELECT COUNT(*) FROM #Barrios);
    DECLARE @CantidadCalles INT = (SELECT COUNT(*) FROM #Calles);

    SELECT @Inicio = MIN(Numero), @Maximo = MAX(Numero) FROM #Afiliados;
    WHILE @Inicio <= @Maximo
    BEGIN
        INSERT INTO [Relaciones].[Direcciones] (IdTipoDireccion, IdContacto, IdAfiliado, Calle, NumeroCalle, NumeroCasaApartamento, Referencia, IdSubBarrio, IdBarrio, Predeterminada, CreadoPor, FechaCreacion, Activo)
        SELECT @IdDireccionCasa, NULL, a.IdAfiliado, ca.Calle,
               CAST(h.HashNumero % 250 + 1 AS NVARCHAR(20)),
               CASE WHEN h.HashNumero % 3 = 0 THEN N'Apto. ' + CAST(h.HashNumero % 12 + 1 AS NVARCHAR(10)) + CHOOSE(h.HashNumero % 4 + 1, N'A', N'B', N'C', N'D') END,
               NULL, sb.IdSubBarrio, b.IdBarrio, 1, N'Sistema', SYSUTCDATETIME(), 1
        FROM #Afiliados AS a
        CROSS APPLY (SELECT
            HashBarrio = ABS(CAST(CHECKSUM(HASHBYTES('MD5', CONCAT(a.Numero, 'barrio-afiliado'))) AS BIGINT)),
            HashCalle = ABS(CAST(CHECKSUM(HASHBYTES('MD5', CONCAT(a.Numero, 'calle-afiliado'))) AS BIGINT)),
            HashNumero = ABS(CAST(CHECKSUM(HASHBYTES('MD5', CONCAT(a.Numero, 'numero-afiliado'))) AS BIGINT))) AS h
        INNER JOIN #Barrios AS b ON b.Indice = h.HashBarrio % @CantidadBarrios + 1
        INNER JOIN #Calles AS ca ON ca.Indice = h.HashCalle % @CantidadCalles + 1
        LEFT JOIN #SubBarrios AS sb ON sb.IdBarrio = b.IdBarrio AND sb.Orden = h.HashBarrio % NULLIF(b.CantidadSubBarrios, 0) + 1
        WHERE a.Numero BETWEEN @Inicio AND @Inicio + @TamanioLote - 1
        ORDER BY a.Numero;

        SET @Inicio = @Inicio + @TamanioLote;
    END;

    DROP TABLE IF EXISTS #Barrios;
    DROP TABLE IF EXISTS #SubBarrios;
    DROP TABLE IF EXISTS #Calles;
END;

DROP TABLE IF EXISTS #Afiliados;

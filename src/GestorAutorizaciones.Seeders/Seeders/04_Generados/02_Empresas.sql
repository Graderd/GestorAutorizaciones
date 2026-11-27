/* =============================================================================
   Generador: Relaciones.Empresas (base 500,000 x escala)
   - Script para SQL Server 2022, ejecutable por ADO.NET (sin GO).
   - Datos deterministas: cada atributo sale de HASHBYTES('MD5') sobre el numero de fila m.
   - Nombre: prefijo inventado + giro + sufijo rotativo SRL / SA / CXP.
   - RNC: 1 + secuencial m (7 digitos) + digito de modulo 11 (DGII, pesos 7-9-8-6-5-4-3-2).
   - Fecha de constitucion entre 1950-01-01 y hace 30 dias.
   - Idempotente: no hace nada si la tabla ya tiene registros.
   ============================================================================= */

SET NOCOUNT ON;

DECLARE @Escala DECIMAL(18, 6) = @@ESCALA@@;
DECLARE @Total INT = CAST(ROUND(500000 * @Escala, 0) AS INT);
IF @Total < 1 SET @Total = 1;
DECLARE @TamanioLote INT = 100000;
DECLARE @FechaMinima DATE = '1950-01-01';
DECLARE @FechaMaxima DATE = DATEADD(DAY, -30, CAST(SYSUTCDATETIME() AS DATE));
DECLARE @RangoDias INT = DATEDIFF(DAY, @FechaMinima, @FechaMaxima) + 1;

IF NOT EXISTS (SELECT 1 FROM [Relaciones].[Empresas])
BEGIN
    DROP TABLE IF EXISTS #Prefijos;
    DROP TABLE IF EXISTS #Giros;

    CREATE TABLE #Prefijos (Indice INT PRIMARY KEY, Prefijo NVARCHAR(50) NOT NULL);
    CREATE TABLE #Giros (Indice INT PRIMARY KEY, Giro NVARCHAR(50) NOT NULL);

    INSERT INTO #Prefijos (Indice, Prefijo)
    SELECT ROW_NUMBER() OVER (ORDER BY v.Prefijo), v.Prefijo
    FROM (VALUES
        (N'Altamar'), (N'Quisqueya'), (N'Cibao'), (N'Ozama'), (N'Caribe'), (N'Yaque'), (N'Bávaro'), (N'Caonabo'),
        (N'Anacaona'), (N'Enriquillo'), (N'Taíno'), (N'Samaná'), (N'Jaragua'), (N'Guarocuya'), (N'Macorís'), (N'Nizao'),
        (N'Haina'), (N'Bonao'), (N'Constanza'), (N'Jarabacoa'), (N'Barahona'), (N'Azua'), (N'Dajabón'), (N'Moca'),
        (N'Higüey'), (N'Bayahíbe'), (N'Cabarete'), (N'Sosúa'), (N'Luperón'), (N'Isabela'), (N'Valverde'), (N'Pedernales'),
        (N'Novatek'), (N'Multicentro'), (N'Inverdom'), (N'Agrocaribe'), (N'Tecnimed'), (N'Dominicorp'), (N'Prosalud'), (N'Medilab'),
        (N'Farmavida'), (N'Solutec'), (N'Antillana'), (N'Hispaniola'), (N'Duarteña'), (N'Montecristi'), (N'Bahoruco'), (N'Cotuí')
    ) AS v (Prefijo);

    INSERT INTO #Giros (Indice, Giro)
    SELECT ROW_NUMBER() OVER (ORDER BY v.Giro), v.Giro
    FROM (VALUES
        (N'Comercial'), (N'Distribuidora'), (N'Inversiones'), (N'Constructora'), (N'Farmacéutica'), (N'Logística'),
        (N'Importadora'), (N'Exportadora'), (N'Servicios Médicos'), (N'Laboratorios'), (N'Tecnología'), (N'Consultores'),
        (N'Agroindustrial'), (N'Alimentos'), (N'Textiles'), (N'Ferretería'), (N'Seguros'), (N'Transporte'),
        (N'Turismo'), (N'Energía'), (N'Inmobiliaria'), (N'Publicidad'), (N'Telecomunicaciones'), (N'Manufacturas'),
        (N'Plásticos'), (N'Muebles'), (N'Editora'), (N'Representaciones'), (N'Suministros'), (N'Hospitalaria')
    ) AS v (Giro);

    DECLARE @CantidadPrefijos INT = (SELECT COUNT(*) FROM #Prefijos);
    DECLARE @CantidadGiros INT = (SELECT COUNT(*) FROM #Giros);
    DECLARE @Inicio INT = 1;
    DECLARE @Fin INT;

    WHILE @Inicio <= @Total
    BEGIN
        SET @Fin = IIF(@Inicio + @TamanioLote - 1 > @Total, @Total, @Inicio + @TamanioLote - 1);

        INSERT INTO [Relaciones].[Empresas] (Nombre, RNC, FechaConstitucion, CreadoPor, FechaCreacion, Activo)
        SELECT pre.Prefijo + N' ' + gir.Giro + N' ' + CHOOSE(g.value % 3 + 1, N'SRL', N'SA', N'CXP'),
               rnc.Rnc,
               DATEADD(DAY, CAST(h.HashFecha % @RangoDias AS INT), @FechaMinima),
               N'Sistema', SYSUTCDATETIME(), 1
        FROM GENERATE_SERIES(@Inicio, @Fin) AS g
        CROSS APPLY (SELECT
            HashPrefijo = ABS(CAST(CHECKSUM(HASHBYTES('MD5', CONCAT(g.value, 'prefijo'))) AS BIGINT)),
            HashGiro = ABS(CAST(CHECKSUM(HASHBYTES('MD5', CONCAT(g.value, 'giro'))) AS BIGINT)),
            HashFecha = ABS(CAST(CHECKSUM(HASHBYTES('MD5', CONCAT(g.value, 'constitucion'))) AS BIGINT))) AS h
        CROSS APPLY (SELECT Base = '1' + RIGHT('0000000' + CAST(g.value AS VARCHAR(7)), 7)) AS b
        CROSS APPLY (SELECT Residuo = (
              7 * CAST(SUBSTRING(b.Base, 1, 1) AS INT)
            + 9 * CAST(SUBSTRING(b.Base, 2, 1) AS INT)
            + 8 * CAST(SUBSTRING(b.Base, 3, 1) AS INT)
            + 6 * CAST(SUBSTRING(b.Base, 4, 1) AS INT)
            + 5 * CAST(SUBSTRING(b.Base, 5, 1) AS INT)
            + 4 * CAST(SUBSTRING(b.Base, 6, 1) AS INT)
            + 3 * CAST(SUBSTRING(b.Base, 7, 1) AS INT)
            + 2 * CAST(SUBSTRING(b.Base, 8, 1) AS INT)) % 11) AS s
        CROSS APPLY (SELECT Rnc = b.Base + CAST(CASE s.Residuo WHEN 0 THEN 2 WHEN 1 THEN 1 ELSE 11 - s.Residuo END AS CHAR(1))) AS rnc
        INNER JOIN #Prefijos AS pre ON pre.Indice = h.HashPrefijo % @CantidadPrefijos + 1
        INNER JOIN #Giros AS gir ON gir.Indice = h.HashGiro % @CantidadGiros + 1
        ORDER BY g.value;

        SET @Inicio = @Fin + 1;
    END;

    DROP TABLE IF EXISTS #Prefijos;
    DROP TABLE IF EXISTS #Giros;
END;

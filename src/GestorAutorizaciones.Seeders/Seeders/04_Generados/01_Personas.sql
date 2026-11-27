/* =============================================================================
   Generador: Relaciones.Personas (base 1,000,000 x escala)
   - Script para SQL Server 2022, ejecutable por ADO.NET (sin GO).
   - Datos deterministas: cada atributo sale de HASHBYTES('MD5') sobre el numero de fila n.
   - Cedula: municipio (001-120) + secuencial n (7 digitos) + digito Luhn (JCE).
   - n par: menor de edad (0-17 anios); n impar: mayor de edad (18-90 anios).
   - Idempotente: no hace nada si la tabla ya tiene registros.
   ============================================================================= */

SET NOCOUNT ON;

DECLARE @Escala DECIMAL(18, 6) = @@ESCALA@@;
DECLARE @Total INT = CAST(ROUND(1000000 * @Escala, 0) AS INT);
IF @Total < 1 SET @Total = 1;
DECLARE @TamanioLote INT = 100000;
DECLARE @Hoy DATE = CAST(SYSUTCDATETIME() AS DATE);

IF NOT EXISTS (SELECT 1 FROM [Relaciones].[Personas])
BEGIN
    DROP TABLE IF EXISTS #Nombres;
    DROP TABLE IF EXISTS #Apellidos;

    CREATE TABLE #Nombres (Indice INT PRIMARY KEY, Nombre NVARCHAR(50) NOT NULL);
    CREATE TABLE #Apellidos (Indice INT PRIMARY KEY, Apellido NVARCHAR(50) NOT NULL);

    INSERT INTO #Nombres (Indice, Nombre)
    SELECT ROW_NUMBER() OVER (ORDER BY v.Nombre), v.Nombre
    FROM (VALUES
        (N'José'), (N'Juan'), (N'Luis'), (N'Carlos'), (N'Miguel'), (N'Pedro'), (N'Manuel'), (N'Rafael'),
        (N'Francisco'), (N'Ramón'), (N'Jorge'), (N'Antonio'), (N'Héctor'), (N'Julio'), (N'Ángel'), (N'Víctor'),
        (N'Roberto'), (N'Fernando'), (N'Alberto'), (N'Eduardo'), (N'Ricardo'), (N'Andrés'), (N'Daniel'), (N'David'),
        (N'Félix'), (N'Freddy'), (N'Wilson'), (N'Juan Carlos'), (N'José Miguel'), (N'Luis Alberto'), (N'Pablo'), (N'Santiago'),
        (N'Enmanuel'), (N'Elvin'), (N'Yunior'), (N'Wander'), (N'Wellington'), (N'Franklin'), (N'Henry'), (N'Kelvin'),
        (N'Starlin'), (N'Robinson'), (N'Yeison'), (N'Anderson'), (N'Edwin'), (N'Rubén'), (N'Ramón Antonio'), (N'Domingo'),
        (N'Bienvenido'), (N'Radhamés'), (N'Leonel'), (N'Hipólito'), (N'Danilo'), (N'Teófilo'), (N'Arismendy'), (N'Nelson'),
        (N'Osvaldo'), (N'Gregorio'), (N'Darío'), (N'Joel'), (N'Ismael'), (N'Samuel'), (N'Gabriel'), (N'Alejandro'),
        (N'Diego'), (N'Mateo'), (N'Sebastián'), (N'Adrián'), (N'Emilio'), (N'Ernesto'),
        (N'María'), (N'Ana'), (N'Carmen'), (N'Rosa'), (N'Juana'), (N'Altagracia'), (N'Mercedes'), (N'Josefina'),
        (N'Francisca'), (N'Ramona'), (N'Margarita'), (N'Yolanda'), (N'Miguelina'), (N'Luz María'), (N'Rosa María'), (N'Ana Mercedes'),
        (N'Yokasta'), (N'Yudelka'), (N'Yesenia'), (N'Yanet'), (N'Wendy'), (N'Massiel'), (N'Yahaira'), (N'Arelis'),
        (N'Belkis'), (N'Dilenia'), (N'Elizabeth'), (N'Esperanza'), (N'Fior Daliza'), (N'Gisela'), (N'Ingrid'), (N'Isabel'),
        (N'Jacqueline'), (N'Karina'), (N'Laura'), (N'Leidy'), (N'Lourdes'), (N'Marisol'), (N'Milagros'), (N'Nathalie'),
        (N'Nelly'), (N'Patricia'), (N'Paola'), (N'Raquel'), (N'Sandra'), (N'Sonia'), (N'Teresa'), (N'Virginia'),
        (N'Xiomara'), (N'Zoila'), (N'Mariela'), (N'Daniela'), (N'Gabriela'), (N'Camila'), (N'Valentina'), (N'Sofía'),
        (N'Isabella'), (N'Nicole'), (N'Adriana'), (N'Andreína'), (N'Carolina'), (N'Cristina'), (N'Dayana'), (N'Estefany'),
        (N'Franchesca'), (N'Glenny'), (N'Keila'), (N'Lisbeth'), (N'Rosanna'), (N'Scarlet')
    ) AS v (Nombre);

    INSERT INTO #Apellidos (Indice, Apellido)
    SELECT ROW_NUMBER() OVER (ORDER BY v.Apellido), v.Apellido
    FROM (VALUES
        (N'Rodríguez'), (N'Pérez'), (N'Martínez'), (N'García'), (N'Sánchez'), (N'Gómez'), (N'Díaz'), (N'Hernández'),
        (N'Ramírez'), (N'Reyes'), (N'Jiménez'), (N'Rosario'), (N'Peña'), (N'Castillo'), (N'Santana'), (N'Mejía'),
        (N'Vásquez'), (N'Guzmán'), (N'Fernández'), (N'Batista'), (N'Núñez'), (N'Polanco'), (N'De la Cruz'), (N'Medina'),
        (N'Herrera'), (N'Encarnación'), (N'Ortiz'), (N'Morales'), (N'Cabrera'), (N'Félix'), (N'Matos'), (N'Tavárez'),
        (N'Ventura'), (N'Abreu'), (N'Almonte'), (N'Taveras'), (N'Cruz'), (N'Rivera'), (N'Marte'), (N'Mateo'),
        (N'Paulino'), (N'Feliz'), (N'Valdez'), (N'Suero'), (N'Lora'), (N'Báez'), (N'Brito'), (N'Acosta'),
        (N'Alcántara'), (N'Alvarado'), (N'Aquino'), (N'Arias'), (N'Beltré'), (N'Bautista'), (N'Belliard'), (N'Bonilla'),
        (N'Burgos'), (N'Calderón'), (N'Camacho'), (N'Carrasco'), (N'Cepeda'), (N'Cordero'), (N'Cuevas'), (N'Delgado'),
        (N'Durán'), (N'Espinal'), (N'Estévez'), (N'Familia'), (N'Fermín'), (N'Florentino'), (N'Frías'), (N'Fuentes'),
        (N'Galván'), (N'Genao'), (N'Germán'), (N'Gil'), (N'Grullón'), (N'Henríquez'), (N'Holguín'), (N'Infante'),
        (N'Jáquez'), (N'Lantigua'), (N'León'), (N'Lugo'), (N'Luna'), (N'Marmolejos'), (N'Méndez'), (N'Mercedes'),
        (N'Minaya'), (N'Montero'), (N'Moreno'), (N'Novas'), (N'Ogando'), (N'Olivo'), (N'Pichardo'), (N'Pimentel'),
        (N'Pujols'), (N'Quezada'), (N'Ramos'), (N'Rojas'), (N'Romero'), (N'Ruiz'), (N'Salcedo'), (N'Sosa'),
        (N'Soto'), (N'Suárez'), (N'Tejada'), (N'Tolentino'), (N'Toribio'), (N'Ureña'), (N'Vargas'), (N'Vicente'),
        (N'Vidal'), (N'Vizcaíno'), (N'Zapata'), (N'Then'), (N'Lebrón'), (N'Jorge'), (N'Rosa'), (N'Paredes'),
        (N'Ozuna'), (N'Pineda'), (N'Mota'), (N'Navarro'), (N'Montás'), (N'Hidalgo'), (N'Disla'), (N'Liriano')
    ) AS v (Apellido);

    DECLARE @CantidadNombres INT = (SELECT COUNT(*) FROM #Nombres);
    DECLARE @CantidadApellidos INT = (SELECT COUNT(*) FROM #Apellidos);
    DECLARE @Inicio INT = 1;
    DECLARE @Fin INT;

    WHILE @Inicio <= @Total
    BEGIN
        SET @Fin = IIF(@Inicio + @TamanioLote - 1 > @Total, @Total, @Inicio + @TamanioLote - 1);

        INSERT INTO [Relaciones].[Personas] (Nombre, Apellido, NumeroDocumento, FechaNacimiento, CreadoPor, FechaCreacion, Activo)
        SELECT nom.Nombre, ap1.Apellido + N' ' + ap2.Apellido, ced.Cedula, nac.Fecha, N'Sistema', SYSUTCDATETIME(), 1
        FROM GENERATE_SERIES(@Inicio, @Fin) AS g
        CROSS APPLY (SELECT
            HashNombre = ABS(CAST(CHECKSUM(HASHBYTES('MD5', CONCAT(g.value, 'nombre'))) AS BIGINT)),
            HashApellido1 = ABS(CAST(CHECKSUM(HASHBYTES('MD5', CONCAT(g.value, 'apellido1'))) AS BIGINT)),
            HashApellido2 = ABS(CAST(CHECKSUM(HASHBYTES('MD5', CONCAT(g.value, 'apellido2'))) AS BIGINT)),
            HashMunicipio = ABS(CAST(CHECKSUM(HASHBYTES('MD5', CONCAT(g.value, 'municipio'))) AS BIGINT)),
            HashFecha = ABS(CAST(CHECKSUM(HASHBYTES('MD5', CONCAT(g.value, 'nacimiento'))) AS BIGINT))) AS h
        CROSS APPLY (SELECT Base = RIGHT('000' + CAST(h.HashMunicipio % 120 + 1 AS VARCHAR(3)), 3)
                                 + RIGHT('0000000' + CAST(g.value AS VARCHAR(7)), 7)) AS b
        CROSS APPLY (SELECT Suma =
              CAST(SUBSTRING(b.Base, 1, 1) AS INT)
            + (2 * CAST(SUBSTRING(b.Base, 2, 1) AS INT)) / 10 + (2 * CAST(SUBSTRING(b.Base, 2, 1) AS INT)) % 10
            + CAST(SUBSTRING(b.Base, 3, 1) AS INT)
            + (2 * CAST(SUBSTRING(b.Base, 4, 1) AS INT)) / 10 + (2 * CAST(SUBSTRING(b.Base, 4, 1) AS INT)) % 10
            + CAST(SUBSTRING(b.Base, 5, 1) AS INT)
            + (2 * CAST(SUBSTRING(b.Base, 6, 1) AS INT)) / 10 + (2 * CAST(SUBSTRING(b.Base, 6, 1) AS INT)) % 10
            + CAST(SUBSTRING(b.Base, 7, 1) AS INT)
            + (2 * CAST(SUBSTRING(b.Base, 8, 1) AS INT)) / 10 + (2 * CAST(SUBSTRING(b.Base, 8, 1) AS INT)) % 10
            + CAST(SUBSTRING(b.Base, 9, 1) AS INT)
            + (2 * CAST(SUBSTRING(b.Base, 10, 1) AS INT)) / 10 + (2 * CAST(SUBSTRING(b.Base, 10, 1) AS INT)) % 10) AS s
        CROSS APPLY (SELECT Cedula = b.Base + CAST((10 - s.Suma % 10) % 10 AS CHAR(1))) AS ced
        CROSS APPLY (SELECT Fecha = CASE
            WHEN g.value % 2 = 0 THEN DATEADD(DAY, -CAST(h.HashFecha % 6570 AS INT), @Hoy)
            ELSE DATEADD(DAY, -CAST(6576 + h.HashFecha % 26280 AS INT), @Hoy)
        END) AS nac
        INNER JOIN #Nombres AS nom ON nom.Indice = h.HashNombre % @CantidadNombres + 1
        INNER JOIN #Apellidos AS ap1 ON ap1.Indice = h.HashApellido1 % @CantidadApellidos + 1
        INNER JOIN #Apellidos AS ap2 ON ap2.Indice = h.HashApellido2 % @CantidadApellidos + 1
        ORDER BY g.value;

        SET @Inicio = @Fin + 1;
    END;

    DROP TABLE IF EXISTS #Nombres;
    DROP TABLE IF EXISTS #Apellidos;
END;

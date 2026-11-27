/* =============================================================================
   Generador: Relaciones.Telefonos de contactos (uno por contacto)
   - Requiere: 03_Contactos.sql
   - Script para SQL Server 2022, ejecutable por ADO.NET (sin GO).
   - Numero = prefijo 809/829/849 rotativo + 7 digitos derivados de un numero global k:
       personas k = n; empresas k = max(n) + m; afiliados (script 10) k = max(n) + max(m) + a.
     Los 7 digitos son (k * 4567891) mod 10^7, una biyeccion para k < 10^7: no se repiten.
   - Tipo: CASA para personas; TRABAJO / OTRO alternados para empresas.
   - Idempotente: no hace nada si ya hay telefonos de contactos.
   ============================================================================= */

SET NOCOUNT ON;

DECLARE @TamanioLote INT = 100000;

IF NOT EXISTS (SELECT 1 FROM [Relaciones].[Telefonos] WHERE IdContacto IS NOT NULL)
BEGIN
    DROP TABLE IF EXISTS #Propietarios;

    CREATE TABLE #Propietarios (Numero INT PRIMARY KEY, IdContacto UNIQUEIDENTIFIER NOT NULL, IdTipoTelefono UNIQUEIDENTIFIER NOT NULL);

    DECLARE @IdCasa UNIQUEIDENTIFIER = (SELECT Id FROM [Relaciones].[TipoTelefonos] WHERE Codigo = N'CASA');
    DECLARE @IdTrabajo UNIQUEIDENTIFIER = (SELECT Id FROM [Relaciones].[TipoTelefonos] WHERE Codigo = N'TRABAJO');
    DECLARE @IdOtro UNIQUEIDENTIFIER = (SELECT Id FROM [Relaciones].[TipoTelefonos] WHERE Codigo = N'OTRO');
    DECLARE @MaximoPersona INT = (SELECT ISNULL(MAX(CAST(SUBSTRING(NumeroDocumento, 4, 7) AS INT)), 0) FROM [Relaciones].[Personas]);

    INSERT INTO #Propietarios (Numero, IdContacto, IdTipoTelefono)
    SELECT CAST(SUBSTRING(p.NumeroDocumento, 4, 7) AS INT), c.Id, @IdCasa
    FROM [Relaciones].[Contactos] AS c
    INNER JOIN [Relaciones].[Personas] AS p ON p.Id = c.IdPersona;

    INSERT INTO #Propietarios (Numero, IdContacto, IdTipoTelefono)
    SELECT @MaximoPersona + m.Numero, c.Id, IIF(m.Numero % 2 = 0, @IdTrabajo, @IdOtro)
    FROM [Relaciones].[Contactos] AS c
    INNER JOIN [Relaciones].[Empresas] AS e ON e.Id = c.IdEmpresa
    CROSS APPLY (SELECT Numero = CAST(SUBSTRING(e.RNC, 2, 7) AS INT)) AS m;

    DECLARE @Inicio INT;
    DECLARE @Maximo INT;
    SELECT @Inicio = MIN(Numero), @Maximo = MAX(Numero) FROM #Propietarios;

    WHILE @Inicio <= @Maximo
    BEGIN
        INSERT INTO [Relaciones].[Telefonos] (IdTipoTelefono, IdContacto, IdAfiliado, NumeroTelefono, Predeterminado, CreadoPor, FechaCreacion, Activo)
        SELECT p.IdTipoTelefono, p.IdContacto, NULL,
               CHOOSE(p.Numero % 3 + 1, '809', '829', '849')
                 + RIGHT('0000000' + CAST(CAST(p.Numero AS BIGINT) * 4567891 % 10000000 AS VARCHAR(7)), 7),
               1, N'Sistema', SYSUTCDATETIME(), 1
        FROM #Propietarios AS p
        WHERE p.Numero BETWEEN @Inicio AND @Inicio + @TamanioLote - 1
        ORDER BY p.Numero;

        SET @Inicio = @Inicio + @TamanioLote;
    END;

    DROP TABLE IF EXISTS #Propietarios;
END;

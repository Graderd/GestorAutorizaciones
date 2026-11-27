/* =============================================================================
   Seeder: Seguridad.Permisos
   - Script para SQL Server, ejecutable por ADO.NET (sin GO).
   - Idempotente: solo inserta los registros que aun no existan.
   - Requiere: 02_Funciones.sql
   - Descripcion = valor de la constante de permiso (claim Permiso).
   ============================================================================= */

INSERT INTO [Seguridad].[Permisos] (IdFuncion, Codigo, Descripcion, CreadoPor, FechaCreacion, Activo)
SELECT f.Id, v.Codigo, v.Descripcion, N'Sistema', SYSUTCDATETIME(), 1
FROM (VALUES
    (N'0101', N'010101', N'Autorizaciones.Ver'),
    (N'0101', N'010102', N'Autorizaciones.Crear'),
    (N'0101', N'010103', N'Autorizaciones.Editar'),
    (N'0101', N'010104', N'Autorizaciones.Inactivar'),
    (N'0102', N'010201', N'Afiliados.Ver'),
    (N'0103', N'010301', N'Prestadores.Ver'),
    (N'0104', N'010401', N'Intermediarios.Ver'),
    (N'0105', N'010501', N'Contratantes.Ver'),
    (N'0106', N'010601', N'Servicios.Ver'),
    (N'0201', N'020101', N'Maestro.Ver')
) AS v (CodigoFuncion, Codigo, Descripcion)
INNER JOIN [Seguridad].[Funciones] AS f ON f.Codigo = v.CodigoFuncion
WHERE NOT EXISTS (SELECT 1 FROM [Seguridad].[Permisos] AS p WHERE p.Codigo = v.Codigo);

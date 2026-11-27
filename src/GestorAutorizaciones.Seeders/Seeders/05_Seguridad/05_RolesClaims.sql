/* =============================================================================
   Seeder: Seguridad.RolesClaims
   - Script para SQL Server, ejecutable por ADO.NET (sin GO).
   - Idempotente: solo inserta los registros que aun no existan.
   - Requiere: 04_Roles.sql
   - Una fila por (rol, permiso) con TipoClaim Permiso.
   ============================================================================= */

INSERT INTO [Seguridad].[RolesClaims] (IdRol, TipoClaim, ValorClaim)
SELECT r.Id, N'Permiso', v.Permiso
FROM (VALUES
    (N'Administrador', N'Autorizaciones.Ver'),
    (N'Administrador', N'Autorizaciones.Crear'),
    (N'Administrador', N'Autorizaciones.Editar'),
    (N'Administrador', N'Autorizaciones.Inactivar'),
    (N'Administrador', N'Afiliados.Ver'),
    (N'Administrador', N'Prestadores.Ver'),
    (N'Administrador', N'Intermediarios.Ver'),
    (N'Administrador', N'Contratantes.Ver'),
    (N'Administrador', N'Servicios.Ver'),
    (N'Administrador', N'Maestro.Ver'),
    (N'SupervisorAutorizaciones', N'Autorizaciones.Ver'),
    (N'SupervisorAutorizaciones', N'Autorizaciones.Crear'),
    (N'SupervisorAutorizaciones', N'Autorizaciones.Editar'),
    (N'SupervisorAutorizaciones', N'Autorizaciones.Inactivar'),
    (N'SupervisorAutorizaciones', N'Afiliados.Ver'),
    (N'SupervisorAutorizaciones', N'Prestadores.Ver'),
    (N'SupervisorAutorizaciones', N'Intermediarios.Ver'),
    (N'SupervisorAutorizaciones', N'Contratantes.Ver'),
    (N'SupervisorAutorizaciones', N'Servicios.Ver'),
    (N'Autorizador', N'Autorizaciones.Ver'),
    (N'Autorizador', N'Autorizaciones.Crear'),
    (N'Autorizador', N'Autorizaciones.Editar'),
    (N'Autorizador', N'Afiliados.Ver'),
    (N'Autorizador', N'Prestadores.Ver'),
    (N'Autorizador', N'Intermediarios.Ver'),
    (N'Autorizador', N'Contratantes.Ver'),
    (N'Autorizador', N'Servicios.Ver'),
    (N'Digitador', N'Autorizaciones.Ver'),
    (N'Digitador', N'Autorizaciones.Crear'),
    (N'Digitador', N'Afiliados.Ver'),
    (N'Digitador', N'Prestadores.Ver'),
    (N'Digitador', N'Intermediarios.Ver'),
    (N'Digitador', N'Contratantes.Ver'),
    (N'Digitador', N'Servicios.Ver'),
    (N'Consultor', N'Autorizaciones.Ver'),
    (N'Auditor', N'Autorizaciones.Ver'),
    (N'Auditor', N'Afiliados.Ver'),
    (N'Auditor', N'Prestadores.Ver'),
    (N'Auditor', N'Intermediarios.Ver'),
    (N'Auditor', N'Contratantes.Ver'),
    (N'Auditor', N'Servicios.Ver'),
    (N'AnalistaCatalogos', N'Afiliados.Ver'),
    (N'AnalistaCatalogos', N'Prestadores.Ver'),
    (N'AnalistaCatalogos', N'Intermediarios.Ver'),
    (N'AnalistaCatalogos', N'Contratantes.Ver'),
    (N'AnalistaCatalogos', N'Servicios.Ver'),
    (N'Integrador', N'Autorizaciones.Ver'),
    (N'Integrador', N'Servicios.Ver')
) AS v (Rol, Permiso)
INNER JOIN [Seguridad].[Roles] AS r ON r.NombreNormalizado = UPPER(v.Rol)
WHERE NOT EXISTS (
    SELECT 1 FROM [Seguridad].[RolesClaims] AS c
    WHERE c.IdRol = r.Id AND c.TipoClaim = N'Permiso' AND c.ValorClaim = v.Permiso);

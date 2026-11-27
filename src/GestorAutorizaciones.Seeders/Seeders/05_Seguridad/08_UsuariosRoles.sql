/* =============================================================================
   Seeder: Seguridad.UsuariosRoles
   - Script para SQL Server, ejecutable por ADO.NET (sin GO).
   - Idempotente: solo inserta los registros que aun no existan.
   - Requiere: 04_Roles.sql y 07_Usuarios.sql
   ============================================================================= */

INSERT INTO [Seguridad].[UsuariosRoles] (IdUsuario, IdRol)
SELECT u.Id, r.Id
FROM (VALUES
    (N'admin', N'Administrador'),
    (N'supervisor1', N'SupervisorAutorizaciones'),
    (N'autorizador1', N'Autorizador'),
    (N'autorizador2', N'Autorizador'),
    (N'autorizador3', N'Autorizador'),
    (N'autorizador4', N'Autorizador'),
    (N'digitador1', N'Digitador'),
    (N'digitador2', N'Digitador'),
    (N'digitador3', N'Digitador'),
    (N'digitador4', N'Digitador'),
    (N'consultor1', N'Consultor'),
    (N'consultor2', N'Consultor'),
    (N'auditor1', N'Auditor'),
    (N'analista1', N'AnalistaCatalogos'),
    (N'integrador1', N'Integrador'),
    (N'soporte1', N'SoporteTecnico'),
    (N'sinpermisos1', N'SinPermisos'),
    (N'bloqueado1', N'Consultor'),
    (N'inactivo1', N'Digitador'),
    (N'supervisor2', N'SupervisorAutorizaciones')
) AS v (NombreUsuario, Rol)
INNER JOIN [Seguridad].[Usuarios] AS u ON u.NombreUsuarioNormalizado = UPPER(v.NombreUsuario)
INNER JOIN [Seguridad].[Roles] AS r ON r.NombreNormalizado = UPPER(v.Rol)
WHERE NOT EXISTS (SELECT 1 FROM [Seguridad].[UsuariosRoles] AS ur WHERE ur.IdUsuario = u.Id AND ur.IdRol = r.Id);

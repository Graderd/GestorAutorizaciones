/* =============================================================================
   Seeder: ARS.Servicios (consultas por especialidad)
   - Requiere haber ejecutado antes: 02_Tipos/05_TiposServicios.sql
   - Script para SQL Server, ejecutable por ADO.NET (sin GO).
   - Idempotente: solo inserta los registros cuyo Codigo aun no exista.
   ============================================================================= */

INSERT INTO [ARS].[Servicios] (Codigo, Descripcion, IdTipoServicio, CreadoPor, FechaCreacion, Activo)
SELECT v.Codigo, v.Descripcion, ts.Id, N'Sistema', SYSUTCDATETIME(), 1
FROM (VALUES
    (N'MEDICINA_GENERAL', N'Medicina general'),
    (N'MEDICINA_FAMILIAR', N'Medicina familiar'),
    (N'PEDIATRIA', N'Pediatría'),
    (N'GINECOLOGIA', N'Ginecología y obstetricia'),
    (N'CARDIOLOGIA', N'Cardiología'),
    (N'DERMATOLOGIA', N'Dermatología'),
    (N'TRAUMATOLOGIA', N'Traumatología y ortopedia'),
    (N'NEUROLOGIA', N'Neurología'),
    (N'OFTALMOLOGIA', N'Oftalmología'),
    (N'OTORRINOLARINGO', N'Otorrinolaringología'),
    (N'UROLOGIA', N'Urología'),
    (N'GASTROENTEROLOGIA', N'Gastroenterología'),
    (N'ENDOCRINOLOGIA', N'Endocrinología'),
    (N'NEUMOLOGIA', N'Neumología'),
    (N'NEFROLOGIA', N'Nefrología'),
    (N'REUMATOLOGIA', N'Reumatología'),
    (N'PSIQUIATRIA', N'Psiquiatría'),
    (N'PSICOLOGIA', N'Psicología clínica'),
    (N'ONCOLOGIA', N'Oncología'),
    (N'HEMATOLOGIA', N'Hematología'),
    (N'INFECTOLOGIA', N'Infectología'),
    (N'GERIATRIA', N'Geriatría'),
    (N'CIRUGIA_GENERAL', N'Cirugía general'),
    (N'CIRUGIA_PLASTICA', N'Cirugía plástica'),
    (N'CIRUGIA_VASCULAR', N'Cirugía vascular'),
    (N'NEUROCIRUGIA', N'Neurocirugía'),
    (N'ANESTESIOLOGIA', N'Anestesiología'),
    (N'MEDICINA_INTERNA', N'Medicina interna'),
    (N'ALERGOLOGIA', N'Alergología e inmunología'),
    (N'NUTRICION', N'Nutrición y dietética'),
    (N'ODONTOLOGIA', N'Odontología'),
    (N'FISIATRIA', N'Fisiatría y rehabilitación'),
    (N'NEONATOLOGIA', N'Neonatología'),
    (N'MEDICINA_DEPORTIVA', N'Medicina deportiva')
) AS v (Codigo, Descripcion)
INNER JOIN [ARS].[TiposServicios] AS ts ON ts.Codigo = N'CONSULTA'
WHERE NOT EXISTS (SELECT 1 FROM [ARS].[Servicios] AS s WHERE s.Codigo = v.Codigo);

/* =============================================================================
   Seeder: ARS.Servicios (analisis de laboratorio)
   - Requiere haber ejecutado antes: 02_Tipos/05_TiposServicios.sql
   - Script para SQL Server, ejecutable por ADO.NET (sin GO).
   - Idempotente: solo inserta los registros cuyo Codigo aun no exista.
   ============================================================================= */

INSERT INTO [ARS].[Servicios] (Codigo, Descripcion, IdTipoServicio, CreadoPor, FechaCreacion, Activo)
SELECT v.Codigo, v.Descripcion, ts.Id, N'Sistema', SYSUTCDATETIME(), 1
FROM (VALUES
    (N'COPROLOGICO', N'Coprológico'),
    (N'UROANALISIS', N'Uroanálisis'),
    (N'COVID_PCR', N'COVID-19 prueba PCR'),
    (N'COVID_ANTIGENO', N'COVID-19 prueba de antígeno'),
    (N'HEMOGRAMA', N'Hemograma completo'),
    (N'HEMOGLOBINA', N'Hemoglobina'),
    (N'HEMATOCRITO', N'Hematocrito'),
    (N'PROTEINAS_TOTALES', N'Proteínas totales'),
    (N'GLICEMIA', N'Glicemia en ayunas'),
    (N'HBA1C', N'Hemoglobina glicosilada'),
    (N'COLESTEROL_TOTAL', N'Colesterol total'),
    (N'COLESTEROL_HDL', N'Colesterol HDL'),
    (N'COLESTEROL_LDL', N'Colesterol LDL'),
    (N'TRIGLICERIDOS', N'Triglicéridos'),
    (N'CREATININA', N'Creatinina'),
    (N'UREA', N'Urea'),
    (N'ACIDO_URICO', N'Ácido úrico'),
    (N'TGO_AST', N'Transaminasa TGO (AST)'),
    (N'TGP_ALT', N'Transaminasa TGP (ALT)'),
    (N'BILIRRUBINA', N'Bilirrubina total y fraccionada'),
    (N'TSH', N'Hormona estimulante de la tiroides (TSH)'),
    (N'T4_LIBRE', N'Tiroxina libre (T4 libre)'),
    (N'PSA', N'Antígeno prostático específico (PSA)'),
    (N'VSG', N'Velocidad de sedimentación globular'),
    (N'PROTEINA_C_REACTIVA', N'Proteína C reactiva'),
    (N'TIPIFICACION_SANGRE', N'Tipificación sanguínea'),
    (N'UROCULTIVO', N'Urocultivo'),
    (N'HIV', N'Prueba de VIH'),
    (N'PRUEBA_EMBARAZO', N'Prueba de embarazo'),
    (N'ELECTROLITOS', N'Electrolitos séricos')
) AS v (Codigo, Descripcion)
INNER JOIN [ARS].[TiposServicios] AS ts ON ts.Codigo = N'ANALISIS'
WHERE NOT EXISTS (SELECT 1 FROM [ARS].[Servicios] AS s WHERE s.Codigo = v.Codigo);

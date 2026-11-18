## Why

El preview de copiar datos puede conservar el nombre correcto y adjuntar un ID de otro dominio. La proyección actual interpreta columnas históricas por su nombre aparente y sigue fijada a rad_gestion. La existencia del número como usuario activo no demuestra que sea el destinatario del documento.

## What Changes

- Resolver el documento origen en su tabla real y acreditar la procedencia semántica de sus referencias.
- Conservar claves lógicas públicas compatibles con React y evitar aplicar automáticamente texto sin referencia válida.
- Distinguir ausencia/inactividad de fallos técnicos, preservando causa y diagnóstico seguro de copiar-datos.
- Añadir pruebas controladas, HTTP Production y aceptación real sobre MySQL local, con oráculo independiente.
- Entregar documentación propia y prompt FE-04 separado; sin cambios de código React ni escrituras del preview.

## Capabilities

### New Capabilities
- jira-scrum-494: Identidades coherentes y diagnóstico compatible al preparar copia documental.

### Modified Capabilities
- jira-scrum-391: Acreditar procedencia de referencias y tratamiento seguro cuando no están disponibles, conservando los pares públicos existentes.

## Impact

Jira: https://contasoftcompany.atlassian.net/browse/SCRUM-494. API existente: POST /api/radicacion/consulta-previa/copiar-datos. Contexto: openspec/context/multi-repo-context.md y openspec/context/OPSXJ_BACKEND_RULES.md. Reutiliza SCRUM-491/492 y preserva las acciones SCRUM-493. Implementación prevista en Models, Repository, Services y API, con pruebas/docs en Core; DTOs sin cambio público. No alta, nuevos permisos, nuevos terceros, migración de datos, React o despliegue IIS.

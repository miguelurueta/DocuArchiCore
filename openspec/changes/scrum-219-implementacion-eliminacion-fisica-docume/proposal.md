## Why

La fase de eliminación en BD ya quedó resuelta en tickets previos, pero falta cerrar la fase física post-commit (DIG/XML/FXL) con controles de seguridad, compensación y auditoría.

## What Changes

- Implementar `PhysicalExecutor` para borrado físico post-commit usando `StorageDeleteMutationReport` como handoff.
- Aplicar validación estricta de rutas (root permitido, canonicalización, anti-traversal, whitelist de extensiones).
- Implementar auditoría técnica y compensación ante fallos parciales o totales en filesystem.
- Mantener separación de responsabilidades: sin reejecución de reglas funcionales ni mutaciones DB de negocio principal.
- Garantizar paridad funcional con `MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental` como operación espejo (alta vs delete físico).
- Actualizar pruebas y documentación técnica del flujo StorageEngine.

## Capabilities

### New Capabilities
- `jira-scrum-219`: Ejecución segura de fase física post-commit en eliminación documental.

### Modified Capabilities
- Integración del orquestador de eliminación para invocar fase física después del commit DB.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-219
- OpenSpec change path: openspec/changes/scrum-219-implementacion-eliminacion-fisica-docume/
- Backend rules reference: openspec/context/OPSXJ_BACKEND_RULES.md
- Repos esperados con implementación: `MiApp.Services`, `MiApp.Models` (y `MiApp.Repository` solo si se requiere persistencia de auditoría/compensación no reutilizable).

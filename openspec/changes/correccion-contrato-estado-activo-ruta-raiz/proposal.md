## Why

La respuesta de `GET /api/radicacion/pendientes/estado-activo` expone la ruta
Workflow efectiva dentro de `ContextoDocumental`, aunque representa el workflow
activo de la tarea y no un atributo documental. Esto dificulta a los
consumidores ubicarla junto a `IdTareaWorkflow` y mezcla dos responsabilidades
semánticas distintas.

La ruta efectiva debe quedar disponible al nivel raíz de `data`, manteniendo la
compatibilidad de los consumidores ya publicados mediante una transición
explícita y documentada.

## What Changes

- Agregar `data.IdRutaWorkflow` como ruta efectiva nullable asociada a la tarea
  Workflow activa y ubicarla junto a `IdTareaWorkflow`.
- Conservar durante esta entrega
  `data.ContextoDocumental.IdRutaWorkflow` como campo legado de compatibilidad,
  con la misma fuente y valor, marcado como deprecado; su retiro requiere una
  versión mayor o autorización explícita de breaking change.
- Mantener `ContextoDocumental` para gabinete, trámite y la configuración
  documental `IdRutaWorkflowConfigurada`; esta última no reemplaza ni hace
  fallback de la ruta efectiva.
- Actualizar contrato, pruebas unitarias, de serialización y E2E, Swagger
  derivado del DTO y la documentación técnica existente.

## Capabilities

### New Capabilities

- `estado-activo-ruta-workflow-raiz`: Exposición aditiva de la ruta Workflow
  efectiva de un estado activo en la raíz del contrato, con separación explícita
  de la ruta configurada documental.

### Modified Capabilities

- None.

## Impact

- API afectada: `GET /api/radicacion/pendientes/estado-activo`; no se agregan
  endpoints ni parámetros de entrada.
- Repositorios con cambio de implementación: `MiApp.DTOs` y `MiApp.Services`.
- `DocuArchi.Api` requiere validación de compilación/Swagger por sus referencias
  de proyecto, sin cambio de controller previsto.
- `DocuArchiCore` contiene OpenSpec, pruebas de contrato/E2E y documentación
  técnica existente.
- No cambian `MiApp.Models`, `MiApp.Repository`,
  `DocuArchiCore.Abstractions` ni `DocuArchiCore.Web`.
- Referencias obligatorias: `openspec/context/multi-repo-context.md` y
  `openspec/context/OPSXJ_BACKEND_RULES.md`.

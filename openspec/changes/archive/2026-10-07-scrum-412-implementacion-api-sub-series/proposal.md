## Why

El formulario de creación y edición de expedientes carga instrumentos y series, pero no existe el endpoint dependiente para subseries. Además, `edit-model` no devuelve siempre un `idResponsable` reutilizable y ciclos/retención no aplican uniformemente el alcance usado por series.

## What Changes

- Añadir `GET /api/instrumentos-archivisticos/{idInstrumento:int}/series/{idSerie:int}/subseries` con autenticación, relación y alcance.
- Añadir el DTO público y extender query/repository existentes sin arquitectura paralela.
- Resolver `expediente.idResponsable` únicamente por identificación activa y única dentro del tenant.
- Alinear ciclos y retención con la visibilidad usada por series; mantener responsables como búsqueda tenant-wide por demanda.
- Añadir pruebas, E2E real y documentación técnica/frontend.

## Capabilities

### New Capabilities
- `jira-scrum-412`: catálogo autorizado de subseries y cierre del contrato frontend de expedientes.

### Modified Capabilities
- `jira-scrum-397`: ciclos respetan visibilidad del instrumento.
- `jira-scrum-398`: retención respeta visibilidad del instrumento.
- `jira-scrum-402`: `edit-model` precarga responsable cuando se resuelve inequívocamente.

## Impact

- Implementación: `MiApp.DTOs`, `MiApp.Repository`, `MiApp.Services`, `DocuArchi.Api`; coordinación/documentación: `DocuArchiCore`.
- Sin cambios de esquema ni de `MiApp.Models`.
- Aplican `openspec/context/multi-repo-context.md`, `openspec/context/OPSXJ_BACKEND_RULES.md` y el estándar de revisión backend.
- `idSubSerie` continúa anulable y create/edit-model no precargan subseries masivamente.

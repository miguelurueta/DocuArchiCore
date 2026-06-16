## Why

SCRUM-280 implementa el `RadicacionCabinetIndexProvider`, pieza que faltaba despues de:

- SCRUM-278: contrato seed/TRD RADICACION.
- SCRUM-279: fuentes internas expediente/documento origen.

El provider debe construir una `StorageCabinetIndexResolution` antes de la transaccion de almacenamiento, aplicando prioridad TRD sin tocar controllers, endpoints, DTOs publicos, SQL ni persistencia.

## What Changes

- Crear `RadicacionCabinetIndexProvider` como implementacion de `IStorageCabinetIndexProvider`.
- Consumir `IRadicacionCabinetIndexSourceService` ya creado en SCRUM-279.
- Construir campos TRD provider-owned cuando exista fuente:
  - `ID_AREA`
  - `ID_SERIE`
  - `ID_SUB_SERIE`
  - `NOMBREAREA`
  - `NOMBRESERIE`
  - `NOMBRESUBSERIE`
- Conservar tipo documental desde frontend:
  - `ID_TIPODOCUMENTO`
  - `TIPODOCUMENTO`
  - `IdTipoDocumento`
  - `NombreTipoDocumento`
- Usar seed frontend como fallback permitido para campos TRD faltantes.
- Registrar el provider en `AddStorageEngine`, dentro del extension method modular.
- Agregar pruebas focales de prioridad, frontend-owned document type, warnings, validacion runtime y DI.
- Crear documentacion tecnica del ticket bajo `Docs/GestorDocumental/AlmacenamientoDocumental/Core/SCRUM-280-trd-provider-radicacion/`.

## Out Of Scope

- Crear o modificar controllers/endpoints.
- Cambiar Swagger/OpenAPI.
- Cambiar DTOs publicos o JSON publico.
- Crear repositories nuevos.
- Consultar SQL desde el provider.
- Modificar transacciones, upload temporal, compensaciones o almacenamiento fisico.
- Implementar otro provider.
- Cambiar el contrato de `StorageCabinetIndexResolution`.

## Capabilities

### New Capabilities

- `jira-scrum-280`: provider interno RADICACION para Cabinet Index Providers.

### Modified Capabilities

- `gestor-documental-almacenamiento-cabinet-index`: agrega provider RADICACION que consume fuentes internas y produce resolucion de campos TRD.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-280
- OpenSpec change path: `openspec/changes/scrum-280-trd-provider-radicacion/`
- Backend rules reference: `openspec/context/OPSXJ_BACKEND_RULES.md`
- Backend architecture review standard: `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`

## PR Composition Strategy

Strategy: `multi_repo_compatible_sequence`

Rationale:

- `MiApp.Models` agrega el contrato interno minimo para transportar `DefaultDbAlias`.
- `MiApp.Services` contiene el provider y la validacion runtime.
- `DocuArchi.Api` registra el provider en DI modular.
- `DocuArchiCore` contiene OpenSpec, documentacion y pruebas.
- `MiApp.Repository` y `MiApp.DTOs` no deben cambiar.

Final integration PR: `DocuArchiCore`

Full reconstruct policy: `final_pr_only`

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Models | implementation | repo_build | SCRUM-279 merged | Contexto interno compila sin DTO/SQL/API |
| 2 | MiApp.Services | implementation | repo_build | MiApp.Models | Provider compila y tests provider pasan en final integration |
| 3 | DocuArchi.Api | implementation | architecture_guard | MiApp.Services | DI modular sin Program.cs directo |
| 4 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Models, MiApp.Services, DocuArchi.Api | OpenSpec, docs, tests y evidencia arquitectonica |

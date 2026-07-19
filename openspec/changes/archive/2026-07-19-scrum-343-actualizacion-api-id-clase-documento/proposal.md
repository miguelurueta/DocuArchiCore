## Why

El flujo real de Gestion Respuesta/Workflow adjuntando anexos en gabinete `CORRESPO` falla en almacenamiento cuando el provider `RADICACION` resuelve `IdExpediente` pero no resuelve `IdClaseDocumento`.

El payload cliente no envia `Expediente`; el backend aplica internamente el expediente resuelto por CabinetIndex y luego `ExpedienteUnidadRulesValidator` rechaza el command con `EXP_CLASE_REQUIRED`.

## What Changes

- Completar `StorageExpediente.IdClaseDocumento` desde `StorageTrd.IdTipoDocumento` como fallback backend cuando un provider resuelve `IdExpediente` sin clase documental.
- Mantener prioridad: request explicito, provider, TRD frontend como ultimo fallback.
- Agregar observabilidad del fallback con `requestId`, `usuarioId`, provider, gabinete, expediente, clase y source.
- Validar con build focal y E2E real usando el fixture `gestion-respuesta-anexo-correspo-2600466700021`.

## Capabilities

### New Capabilities
- jira-scrum-343: Completitud de expediente resuelto por provider CabinetIndex para almacenamiento.

### Modified Capabilities
- almacenamiento-cabinet-index-provider: fallback backend de `IdClaseDocumento` desde TRD cuando provider resuelve expediente incompleto.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-343
- OpenSpec change path: openspec/changes/scrum-343-actualizacion-api-id-clase-documento/
- Backend rules reference: openspec/context/OPSXJ_BACKEND_RULES.md
- Backend architecture review standard: Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md
- Backend implementation: `MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/AlmacenarDocumentoUseCase.cs`
- No controller, DTO, repository, model or frontend contract changes are required.

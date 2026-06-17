## Context

- Jira issue key: SCRUM-282
- Jira summary: INTEGRACION-PROVIDER-RADICACION
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-282
- Source prompt scope: integrar la resolucion Cabinet Index Providers en el flujo RADICACION antes de invocar almacenamiento.

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md
- Docs/Architecture/Almacenamiento/CabinetIndexProviders/README.md
- Docs/Architecture/Almacenamiento/CabinetIndexProviders/Tickets/SCRUMCORE-281/01-Ownership-Merge.md
- Docs/GestorDocumental/AlmacenamientoDocumental/Core/ProviderRadicacion/SCRUM-281-merge-validacion-campos-gobernados/
- MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/Core/StorageContext.cs
- MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/Core/AlmacenarDocumentoCommand.cs
- MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/Input/StorageCabinetIndexSeedModel.cs
- MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/AlmacenarDocumentoUseCase.cs
- MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/CabinetIndexResolutionPoint.cs
- MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/Radicacion/RadicacionCabinetIndexProvider.cs
- tests/TramiteDiasVencimiento.Tests/StorageEngine/CabinetIndexProviders/CabinetIndexContractAndFlowTests.cs

## Problem Statement

SCRUM-280 and SCRUM-281 left the Cabinet Index Provider pieces available: seed envelope, provider execution context, RADICACION provider, policy/provider resolvers, merge service, validation service and effective fields on `StorageContext`.

The missing integration is the service-level invocation point. When RADICACION stores a document through the existing storage use case, the Cabinet Index resolution must run after `StorageContext` is built and before the storage orchestrator is invoked, so downstream storage phases consume `StorageContext.CabinetIndexResolution` and `StorageContext.StorageEffectiveCamposIndexacion` already resolved and validated.

This ticket must not move Cabinet Index logic into controllers, transaction coordinators, physical storage or persistence. It is an integration boundary change around the existing storage use case/service flow.

## Goals

- Resolve Cabinet Index data before invoking the existing storage orchestrator when `CabinetIndexSeed` is present.
- Preserve request-only behavior when `CabinetIndexSeed` is absent.
- Execute a single provider resolved from policy, and execute `BuildAsync` exactly once.
- Persist resolution only in memory on `StorageContext`; no database write during resolution.
- Validate provider resolution and effective fields before storage orchestration.
- Ensure RADICACION preserves frontend-owned document type fields and allows TRD inherited fields through existing ownership policy.
- Keep controllers, endpoints, Swagger, upload temporal, transaction coordinator, physical executor and persistence unchanged unless implementation evidence requires a documented exception.
- Add focused tests, documentation, mandatory E2E with real persistence evidence, and architecture-review evidence.

## Non-Goals

- Do not create controllers or endpoints.
- Do not change public HTTP routes or Swagger docs.
- Do not add RADICACION-specific root properties to the storage request contract.
- Do not redefine `StorageCabinetIndexSeedModel`, `CabinetIndexProviderExecutionContext` or equivalent models.
- Do not duplicate common contract data inside `CabinetIndexSeed.Payload`.
- Do not execute more than one provider for one request.
- Do not retry provider execution automatically.
- Do not persist, open transactions or read/write physical files during Cabinet Index resolution.
- Do not recalculate Cabinet Index fields in `StorageTransactionCoordinator`, `StoragePhysicalPhaseExecutor`, `StorageIdentityReservationCoordinator` or `StorageDocumentMetadataAnalyzer`.
- Do not create repositories unless a reviewed implementation blocker proves that the existing RADICACION source service cannot resolve required data.

## Repos and Responsibilities

| Repo | Responsibility for this SCRUM |
|---|---|
| MiApp.Services | Main implementation. Integrate `ICabinetIndexResolutionPoint` into the RADICACION/storage entry path before storage orchestration; add any small service adapter if needed. |
| MiApp.Models | Only if an internal model is missing. Current evidence suggests models already exist. |
| DocuArchi.Api | DI modular registration only if a new service or adapter is introduced. No controller or endpoint changes. |
| MiApp.Repository | Controlled exception: adjust gabinete metadata read query used by storage validation so field existence is not limited to `VISIBLE = 1`; keep DapperCrudEngine + QueryOptions and cover with repository test. |
| MiApp.DTOs | No planned change. Public contract should remain as already extended by prior Cabinet Index work. |
| DocuArchiCore | OpenSpec, tests, docs and coordinator PR. |

## Existing System Anchor

Known existing components:

- `StorageContext.StorageCabinetIndexSeed`
- `StorageContext.CabinetIndexProviderContext`
- `StorageContext.CabinetIndexResolution`
- `StorageContext.StorageEffectiveCamposIndexacion`
- `AlmacenarDocumentoCommand.StorageCabinetIndexSeed`
- `StorageCabinetIndexSeedModel`
- `CabinetIndexResolutionPoint.ResolveAsync(StorageContext)`
- `CabinetIndexProviderExecutionContextBuilder`
- `StorageCabinetIndexPolicyResolver`
- `StorageCabinetIndexProviderResolver`
- `RadicacionCabinetIndexProvider`
- `CabinetIndexEffectiveFieldsService`
- `CabinetIndexValidationService`
- `AlmacenarDocumentoUseCase.BuildStorageContext(...)`
- `AlmacenarDocumentoUseCase.ExecuteAsync(...)`

The preferred implementation is to call `ICabinetIndexResolutionPoint.ResolveAsync(context)` immediately after `BuildStorageContext(...)` and before `_orchestrator.ExecuteAsync(context)`, or to introduce a small service-scoped RADICACION/storage integrator that does the same without duplicating provider logic.

## Target Flow

```text
AlmacenarDocumentoUseCase / RADICACION service entry
  -> ValidateRequest
  -> Ensure upload completed when configured
  -> BuildStorageContext(request)
      - Command
      - StorageCabinetIndexSeed
      - request/common storage fields
  -> ICabinetIndexResolutionPoint.ResolveAsync(context)
      - if no seed: build effective fields from request seed only
      - if seed: validate seed, resolve policy, build execution context
      - resolve provider
      - provider.BuildAsync once
      - validate resolution
      - merge effective fields
      - populate StorageContext.CabinetIndexResolution
      - populate StorageContext.StorageEffectiveCamposIndexacion
  -> existing _orchestrator.ExecuteAsync(context)
  -> downstream storage phases consume context only
```

## RADICACION Seed Contract

No new public endpoint or root contract is planned. The existing `CabinetIndexSeed` envelope is optional.

Expected RADICACION seed:

```json
{
  "SourceModule": "RADICACION",
  "ProviderKey": "RADICACION",
  "Version": "1.0.0",
  "Payload": {
    "ModoResolucion": "RespuestaRadicado"
  }
}
```

Rules:

- `CabinetIndexSeed` is optional.
- `ProviderKey` is a policy/provider hint; provider selection still goes through the resolver.
- `Version` must be strict semver, currently `1.0.0`.
- `Payload` contains specialized values only.
- Common data must remain in existing request blocks: `Inventario`, `Trd`, `Expediente`, `Workflow`, `AnexoRespuesta`, `CamposIndexacion`.
- `Payload` must not duplicate `IdRespuestaRadicado`, `IdTareaWorkflow`, `IdRutaWorkflow`, `IdExpediente`, `IdTipoDocumento`, `NombreTipoDocumento`, area/serie/subserie ids or names.

Allowed specialized payload fields for this scope:

| Field | Use | Rule |
|---|---|---|
| `ModoResolucion` | Functional resolution mode such as `RespuestaRadicado`, `DocumentoOrigen`, `Expediente`, `SeedOnly`. | Required when seed is sent if policy requires non-null payload. |
| `IdDocumentoOrigen` | Explicit origin document fallback when not resolvable from common context. | Optional; must not duplicate an equivalent common reference. |
| `NombreGabineteOrigen` | Explicit origin cabinet fallback. | Controlled exception; must be validated if used. |
| `IdImagenOrigen` | Explicit origin image/document id fallback. | Controlled exception; if paired with origin cabinet, validate both. |

## Legacy RADICACION Sources

SCRUM-282 must implement the storage-index portion of legacy `workflow/ClassAlmacenamiento.vb::AlmacenaDocumentosRadicacion` without moving file handling, physical storage or workflow updates into the provider.

Legacy functions that define the provider behavior:

| Legacy function | Provider responsibility | Tables / fields |
|---|---|---|
| `Class_system1.SolicitaIdGabineteDocuarchi` | Resolve target cabinet id. | `system1.NOMBRE -> system1.id_gabinete`. |
| `Class_ra_registro_general_radicacion.SolicitaNombrePlantillaRadicado` | Resolve radication template from radicado. | `ra_registro_general_radicacion.Consecutivo_Rad -> Nombre_plantilla_radicado`. |
| `Class_system_plantilla_radicado.SolicitaIdPlantillaRadicado` | Resolve template id. | `system_plantilla_radicado.Nombre_Plantilla_Radicado -> id_Plantilla`. |
| `Class_ra_relacion_plantilla_gabinete.SolicitaCamposRelacionPlantillaGabinete` | Map radication template fields into target cabinet fields. | `ra_relacion_plantilla_gabinete`, `ra_campos_relacionados_plantilla_gabinete`, `system_plantilla_radicado_id_Plantilla`, `system1_id_gabinete`. |
| `Class_plantillas_radicacion.AsignaDatosCamposPlantillaRadicadoGabinete` | Read values from the dynamic radication template table by radicado. | `<NombrePlantillaRadicado>.Consecutivo_Rad`. |
| `ClassGaExpediente.SolicitaEstructuraExpedienteDocumentoVinculante` | Locate linked expediente. | Internal/external workflow, radicado, SII cache, workflow-expediente relation, document-origin fallback. |
| `Class_ra_rel_copia_wf_produccion.SolicitaUltimaRelacionExpedienteIdTareaWorkflow` | Fallback expediente from workflow relation. | `ra_rel_copia_wf_produccion.id_tarea_wf`, `id_ruta_wf`, `estado_copia_vincula=2`, latest `id_relacion_wf_produccion`. |
| `ClassRaRelacionRadicadoExternoExpediente.SolicitaExpedienteRadicadoExterno` | External radicado expediente fallback. | `ra_relacion_radicado_externo_expediente.RadicadoExterno -> expediente_archivo_ID_EXPEDIENTE`. |
| `ClassRaSIiCacheExpediente.SolicitaCacheCreacionExpedienteSII` | SII matricula expediente fallback. | `ra_sii_cache_exepediente.Matricula`, `NombreGabinete`, `IdExpediente`. |
| `ClassRadicador.Retorna_nombre_expediente_id_expediente_radicado` | Internal radicado expediente from dynamic template. | `<NombrePlantillaRadicado>.id_Expediente`, `Expediente`, `expediente_archivo.RA_TIP_EXPE_ID_TIPO_EXPEDIENTE`. |
| `ClassGaExpediente.Solicita_datos_expediente_relacion` | Basic expediente identity. | `expediente_archivo.RA_TIP_EXPE_ID_TIPO_EXPEDIENTE`, `CODIGO_UNICO`. |
| `ClassDaGabinete.Solicita_datos_expediente_relacion_gabinete` | Document-origin fallback expediente. | `<NombreGabinete>.ID_EXPEDIENTE`, `ID_TIPO_EXPEDIENTE`, `EXPEDIENTE` by `ID`. |
| `ClassGaExpediente.SolicitaDatosEstructuraExpediente` | Inherit expediente TRD fields. | `expediente_archivo.CODIGO_AREA_TRD`, `NOMBRE_AREA_TRD`, `CODIGO_SERIE_TRD`, `NOMBRE_SERIE_TRD`, `CODIGO_SUB_SERIE_TRD`, `NOMBRE_SUBSERIE_TRD`, `ID_TIPO_UNIDAD_DOCUMENTAL`. |
| `Class_DETALLE_GABIENETE.SolicitaNombreCampoRadicadoGabinete` | Populate target cabinet radicado field. | `detalle_gabienete.CAMPO_RADICADO=1`. |
| `Class_DETALLE_GABIENETE.SolicitaValoresCamposDocumentoGabinete` | Normalize values against target cabinet metadata order. | Modern implementation uses effective fields and full metadata; hidden backend fields remain valid. |

Database validation and all new read repositories must use the existing repository provider: `IDapperCrudEngine` + `QueryOptions` + `DefaultAlias`. No ad hoc MySQL client, raw connection string or out-of-band DB access is allowed in product code.

## RADICACION Resolution Order

1. Validate frontend document type from `Trd.IdTipoDocumento` and `Trd.NombreTipoDocumento`.
2. Resolve target cabinet id through `system1.NOMBRE = NombreGabinete`.
3. Populate radicado field and `ENLASE` from the common radicado context when available.
4. Resolve radication template by radicado and apply template-field to cabinet-field mapping.
5. Resolve expediente through the legacy order:
   - direct `Expediente.IdExpediente` from request;
   - internal radicado dynamic template (`id_Expediente`, `Expediente`);
   - external/SII routes when applicable;
   - latest workflow-expediente relation;
   - document-origin fallback using `ID_EXPEDIENTE`, `ID_TIPO_EXPEDIENTE`, `EXPEDIENTE` from the source cabinet row.
6. If expediente is found, read `expediente_archivo` and inherit TRD/expediente fields as the primary source.
7. Apply default expediente -> gabinete relation when configured for target cabinet through `ra_gabexp_relacion_index_gabinete_expediente.system1_id_gabinete = system1.id_gabinete`.
8. If no inheritable source exists, use request/seed area, serie and subserie values only as allowed fallback with warnings.
9. Always preserve document type fields from frontend through `FrontendOwned` policy.
10. Filter provider-only fields against target cabinet metadata before effective-field merge. Hidden metadata fields are valid; fields absent from target metadata are not emitted by the provider path.

## External Provider Strategy

RADICACION must not hardcode every future external radicado integration into one monolithic resolver. The legacy behavior remains the baseline, but external routes must be modeled as ordered strategies so SII, future external providers and provider-specific business rules can evolve independently.

Introduce a provider-scoped strategy contract inside the RADICACION provider boundary, for example:

```text
IRadicacionExpedienteResolverStrategy
  Name
  Priority
  CanResolve(context)
  ResolveAsync(context)
```

Initial strategies:

| Strategy | Source | Notes |
|---|---|---|
| `ExplicitExpedienteStrategy` | `StorageExpediente.IdExpediente` | Highest priority; request/common context wins. |
| `InternalRadicadoPlantillaStrategy` | RADICACION dynamic template by `Consecutivo_Rad` | Applies to internal radicado flow when context supports it. |
| `ProviderSpecificExternalStrategy` | `CabinetIndexSeed.Payload.ProveedorExterno` plus provider-specific values | Required for SCRUM-282 rework; first implementation must cover the existing SII/radicado externo routes without preventing future providers. |
| `WorkflowRelationStrategy` | `ra_rel_copia_wf_produccion` | Uses latest relation for workflow/ruta. |
| `DocumentoOrigenGabineteStrategy` | respuesta/workflow/payload origin document | Last fallback; inherits expediente from source cabinet row. |

`ProviderSpecificExternalStrategy` owns provider-specific external resolution. For the current implementation it must support:

- `ProveedorExterno = "SII"` with `MatriculaSII` using `ra_sii_cache_exepediente`.
- External radicado relation using `ra_relacion_radicado_externo_expediente`.

Future providers must be added as new provider-specific strategy implementations or sub-strategies, not by adding unrelated conditional branches to storage, transaction, physical storage or controller code.

Allowed specialized payload additions for this strategy:

| Field | Use | Rule |
|---|---|---|
| `ProveedorExterno` | Selects external-provider behavior such as `SII`, future `VENTANILLA`, `PQR`, `EMAIL`, etc. | Optional; when absent, legacy generic external fallback may run only if enough common context exists. |
| `MatriculaSII` / `matriculaSii` | SII expediente lookup. | Optional and provider-specific; must not be copied to root storage contract. |
| `RadicadoExterno` / `radicadoExterno` | External radicado lookup when different from common `Inventario.Radicado`. | Optional; common radicado remains the default when absent. |

Provider strategy output must be structured. A resolved expediente is not just a dynamic field. The provider result must expose, directly or through an internal provider result model:

```text
CamposIndexacion          -> target gabinete fields
ExpedienteResolved        -> IdExpediente, IdTipoExpediente, Expediente, TRD/unidad fields
DocumentoOrigenResolved   -> optional source cabinet/document trace
SourceTrace               -> strategy name, source table family, warnings
```

The service integration point may then copy `ExpedienteResolved` into the storage context before orchestration, using a narrow provider-result adapter. This is the controlled integration point that keeps storage coherent without moving RADICACION-specific lookup logic into base storage.

## Runtime Validation

The integration must fail fast before storage orchestration for:

- `StorageContext` null.
- `StorageContext.Command` null.
- Invalid or duplicated seed/payload data.
- Policy not found or ambiguous.
- Provider not found or duplicated.
- Provider `BuildAsync` returning null.
- Resolution null, incomplete, empty fields or fields without logical name.
- Merge returning null or empty effective fields.
- Cabinet Index validation exception.
- Required effective field empty.

Use existing Cabinet Index error patterns:

- `CABIDX_POLICY_NOT_FOUND`
- `CABIDX_POLICY_AMBIGUOUS`
- `CABIDX_PROVIDER_NOT_FOUND`
- `CABIDX_PROVIDER_DUPLICATED`
- `CABIDX_PARAMETERS_INVALID`
- `CABIDX_EFFECTIVE_FIELDS_INVALID`

Public API errors, if surfaced by the existing storage use case, must continue to use the established storage `AppResponses<T>` error factory and must not leak raw SQL, secrets, file paths or document content.

## Observability

Log at `Information`:

- seed absent/request-only effective fields built;
- policy resolved;
- provider resolved;
- provider build executed;
- merge completed;
- validation passed;
- storage orchestrator invoked with enriched context.

Log at `Warning`:

- provider warnings;
- seed fallback used;
- optional source fields missing;
- non-blocking ownership conflicts.

Log at `Error`:

- policy fail;
- provider fail;
- provider build fail;
- merge fail;
- validation fail.

Minimum structured fields:

```text
requestId
usuarioId
providerName
providerVersion
cabinetName
sourceModule
fieldsResolved
warningsCount
durationMs
errorCode
metaStatus
```

Never log tokens, passwords, connection strings, document content, raw SQL or sensitive SQL values.

## API and Contract Impact

Expected impact: no public HTTP or JSON contract changes in this SCRUM.

`CabinetIndexSeed` already exists from prior work. This ticket may document how RADICACION should populate it, but must not add new RADICACION-specific root properties.

If implementation evidence proves a public API/DTO change is unavoidable, stop implementation and update design, spec and tasks first. Any API change must follow `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`, `[ApiController]`, `[Authorize]`, `AppResponses<T>`, Swagger documentation, error catalog/factory and frontend contract docs.

## Repository and Persistence Impact

Controlled read-only exception: storage validation must compare effective fields against the full gabinete field metadata, not only fields visible to the user. `DETALLE_GABIENETE.VISIBLE` controls UI visibility; it is not a field-existence rule. The metadata read used by `GabineteRequiredFieldsValidator` therefore must not filter by `VISIBLE = 1`.

This exception does not write data, open transactions, change physical storage execution or persist Cabinet Index resolution. It remains a DapperCrudEngine + QueryOptions read and is covered by a repository regression test.

Controlled service read-only exception: before merging provider fields, `CabinetIndexResolutionPoint` reads target cabinet metadata through `IStorageGabineteMetadataProvider` and removes provider-only fields that are absent from target metadata. This preserves strict validation for request fields while preventing inherited source fields such as `NOMBREAREA` from being persisted into cabinets that do not define them.

## Documentation Plan

Create or update:

```text
Docs/GestorDocumental/AlmacenamientoDocumental/Core/ProviderRadicacion/SCRUM-282-integracion-provider-radicacion/
  README.md
  Tecnico/
    01-Modelo-De-Requerimientos.md
    02-Cambios-Tecnicos.md
    03-Funciones.md
    04-Contratos.md
    05-Observabilidad.md
    06-Riesgos-Y-Compatibilidad.md
  Integracion-Frontend/
    README.md
  Pruebas/
    README.md
  Diagramas/
    README.md
    Integracion-Almacenamiento/
    Provider-RADICACION/
  Prompts/
```

Update architecture docs when behavior changes:

```text
Docs/Architecture/Almacenamiento/CabinetIndexProviders/README.md
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Tickets/SCRUMCORE-282/
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/05-Diagramas-Secuencia.md
```

Do not create documents in repo root or directly under `Docs`.

## Test Strategy

Required focused tests under:

```text
tests/TramiteDiasVencimiento.Tests/StorageEngine/CabinetIndexProviders/
tests/TramiteDiasVencimiento.Tests/StorageEngine/
```

Minimum cases:

- Request without `CabinetIndexSeed` keeps request-only compatibility and still populates effective fields from request fields.
- Request with RADICACION seed calls `ICabinetIndexResolutionPoint` before `_orchestrator.ExecuteAsync`.
- Provider `BuildAsync` executes exactly once.
- `StorageContext.CabinetIndexResolution` is populated before storage orchestration.
- `StorageContext.StorageEffectiveCamposIndexacion` is populated before storage orchestration.
- Policy not found fails before storage orchestration.
- Policy ambiguous fails before storage orchestration.
- Provider not found/duplicated fails before storage orchestration.
- Invalid payload/common duplication fails before storage orchestration.
- Validation failure fails before storage orchestration.
- Frontend document type fields are preserved.
- TRD source/fallback behavior remains covered by provider and merge tests.
- Controller/endpoints/upload temporal are not changed.
- DI test if a new integrator/service registration is introduced.

Validation commands:

```powershell
openspec.cmd validate scrum-282-integracion-provider-radicacion --strict
dotnet build DocuArchiCore.sln
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~CabinetIndexProviders|FullyQualifiedName~Almacenamiento"
```

E2E in `Tools/e2e-agent/` is mandatory because this integrates RADICACION with storage. A valid E2E result requires HTTP 200 on `POST /api/gestor-documental/almacenamiento` and direct evidence of rows persisted in the target gabinete table, inventory table and `ra_anexos_respuesta` when `AnexoRespuesta` is sent. A flow-run summary alone is not sufficient if the storage POST returns 4xx/5xx.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Reason: implementation evidence proved that SCRUM-282 changes the RADICACION provider through the backend graph. `MiApp.Models` adds internal resolution models, `MiApp.Repository` adds/adjusts read-only legacy repositories, `MiApp.Services` integrates the provider and strategies before storage orchestration, `DocuArchi.Api` registers the integration, and `DocuArchiCore` carries OpenSpec, documentation, E2E evidence and final integration governance. The sequence must be compatible with `main` at every satellite PR; no PR may require companion branches to compile.

Final integration PR: DocuArchiCore coordinator follow-up after satellite PRs are merged

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Models | bridge | repo_build | none | PR #76 merged and compiles against main |
| 2 | MiApp.Repository | bridge | repo_build | MiApp.Models merged | PR #106 compiles against current MiApp.Services/main; compatibility bridge preserves the existing two-argument repository consumer |
| 3 | MiApp.Services | consumer | repo_build | MiApp.Repository merged | PR #186 compiles against Repository/main and provider tests remain green |
| 4 | DocuArchi.Api | consumer | repo_build | MiApp.Repository and MiApp.Services merged | PR #143 compiles with DI registration against main dependencies |
| 5 | DocuArchiCore | final_integration | full_reconstruct | all satellite PRs merged | OpenSpec, docs, tests, mandatory E2E persistence evidence, architecture review and full reconstruct passed |

`MiApp.DTOs`, `DocuArchiCore.Abstractions` and `DocuArchiCore.Web` remain `no_code_change`. They stay in `sync.md` for explicit traceability and do not require empty PRs.

Operational correction: `DocuArchiCore` PR #363 was merged before the satellite sequence was fully closed. That merge is retained as coordinator evidence, but archive must wait for a follow-up coordinator update that records the real multi-repo PR plan, satellite merge status and final reconstruct evidence.

## Architecture Review Gate

Before `opsxj:orchestrate:publish`:

- run backend architecture review against the final implementation diff;
- write `architecture-review.json` tied to current HEAD;
- resolve blocking findings;
- confirm endpoints, JSON public contract, upload temporal, SQL/persistence and storage coordinators are intact;
- confirm E2E executed with persistence/anexo evidence.

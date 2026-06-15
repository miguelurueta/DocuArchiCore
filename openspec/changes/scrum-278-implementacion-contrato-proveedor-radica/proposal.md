## Why

SCRUM-278 formaliza el contrato de entrada para que RADICACION pueda activar Cabinet Index Providers sin romper el flujo actual de almacenamiento documental.

El flujo ya soporta `CamposIndexacion`, `Trd`, `CabinetIndexSeed`, `StorageContext.CabinetIndexResolution` y `StorageContext.StorageEffectiveCamposIndexacion`. El cambio debe consolidar ese contrato, validar que el seed RADICACION no duplique datos comunes y dejar evidencia tecnica, pruebas y documentacion para los siguientes tickets del provider.

## What Changes

- Documentar y validar el contrato `CabinetIndexSeed` como sobre especializado opcional.
- Confirmar que `Trd.IdTipoDocumento` y `Trd.NombreTipoDocumento` siguen siendo frontend-owned.
- Confirmar que area, serie y subserie pueden viajar como seed y ser completadas por providers posteriores.
- Confirmar que `StorageContext` transporta seed, contexto de provider, resolucion y campos efectivos.
- Reutilizar la infraestructura existente de mapping y validacion sin crear repositorios, controllers, endpoints ni SQL.
- Crear documentacion tecnica del SCRUM-278 en la ruta Core del modulo.
- Mantener trazabilidad con Jira, OpenSpec, reglas OPSXJ y backend-architecture-review.

## Out Of Scope

- Crear `RadicacionCabinetIndexProvider`.
- Resolver TRD desde expediente o documento origen.
- Ejecutar merge de precedencia final de RADICACION.
- Crear APIs, controllers, endpoints o Swagger nuevo.
- Crear repositories o persistencia.
- Modificar upload temporal, transacciones, SQL, compensaciones o almacenamiento fisico.
- Cambiar el shape JSON publico salvo evidencia de incompatibilidad.

## Capabilities

### New Capabilities

- `jira-scrum-278`: contrato de seed RADICACION para Cabinet Index Providers.

### Modified Capabilities

- `gestor-documental-almacenamiento-cabinet-index`: documenta y valida transporte de seed, TRD, contexto de provider y campos efectivos.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-278
- OpenSpec change path: `openspec/changes/scrum-278-implementacion-contrato-proveedor-radica/`
- Prompt fuente: `Docs/Architecture/Almacenamiento/CabinetIndexProviders/Prompts-Radicacion/PROMPT-01-contrato-radicacion-seed-trd.md`
- Backend rules reference: `openspec/context/OPSXJ_BACKEND_RULES.md`
- Backend architecture review standard: `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`

## PR Composition Strategy

Strategy: docs_only

Rationale:

- La implementacion de contrato, mapping y pruebas ya existe en los repos satelite.
- Este SCRUM consolida OpenSpec y documentacion tecnica en el repo coordinador.
- No se requieren PRs satelite mientras no haya cambios funcionales nuevos en `MiApp.DTOs`, `MiApp.Models`, `MiApp.Services`, `MiApp.Repository` o `DocuArchi.Api`.

Final integration PR: DocuArchiCore

Full reconstruct policy: not_required

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | DocuArchiCore | documentation | docs_only | none | openspec_validate + prompt/manual_review |

## Validation

- `openspec.cmd validate scrum-278-implementacion-contrato-proveedor-radica --strict`
- `dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~StorageCommandMappingTests|FullyQualifiedName~CabinetIndexContractAndFlowTests"`
- `dotnet build DocuArchiCore.sln`

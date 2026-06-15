## Context

- Jira issue key: `SCRUM-278`
- Jira summary: `IMPLEMENTACION-CONTRATO-PROVEEDOR-RADICACION`
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-278
- Prompt fuente: `Docs/Architecture/Almacenamiento/CabinetIndexProviders/Prompts-Radicacion/PROMPT-01-contrato-radicacion-seed-trd.md`

## References

- `openspec/context/multi-repo-context.md`
- `openspec/context/OPSXJ_BACKEND_RULES.md`
- `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`

## Current State

El codigo actual ya contiene los elementos principales del contrato:

- `MiApp.DTOs/DTOs/GestorDocumental/AlmacenamientoDocumental/AlmacenarDocumentoRequest.cs`
  - `CamposIndexacion`
  - `Trd`
  - `CabinetIndexSeed`
- `MiApp.DTOs/DTOs/GestorDocumental/AlmacenamientoDocumental/CabinetIndexSeedEnvelope.cs`
  - `SourceModule`
  - `ProviderKey`
  - `Version`
  - `Payload`
- `MiApp.DTOs/DTOs/GestorDocumental/AlmacenamientoDocumental/TrdStorageDto.cs`
  - `IdArea`
  - `IdSerie`
  - `IdSubSerie`
  - `IdTipoDocumento`
  - `NombreArea`
  - `NombreSerie`
  - `NombreSubSerie`
  - `NombreTipoDocumento`
- `MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/Input/StorageCabinetIndexSeedModel.cs`
- `MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/Input/StorageTrdInputModel.cs`
- `MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/Core/StorageContext.cs`
  - `StorageCabinetIndexSeed`
  - `CabinetIndexProviderContext`
  - `CabinetIndexResolution`
  - `StorageEffectiveCamposIndexacion`
- `MiApp.Services/Service/Mapping/GestorDocumental/AlmacenamientoDocumental/StorageCommandManualMapper.cs`
- `MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/CabinetIndexProviderExecutionContextBuilder.cs`
- `MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/CabinetIndexSeedEnvelopeValidationService.cs`
- `tests/TramiteDiasVencimiento.Tests/StorageCommandMappingTests.cs`
- `tests/TramiteDiasVencimiento.Tests/StorageEngine/CabinetIndexProviders/CabinetIndexContractAndFlowTests.cs`

## Problem Statement

RADICACION necesita un contrato estable para transportar seed de indexacion hacia Cabinet Index Providers. El contrato debe permitir que el frontend envie TRD y campos de indexacion sin que el backend pierda la autoridad funcional:

- `IdTipoDocumento` y `NombreTipoDocumento` son propiedad del frontend.
- `IdArea`, `IdSerie`, `IdSubSerie`, `NombreArea`, `NombreSerie` y `NombreSubSerie` pueden ser completados posteriormente por un provider.
- `CabinetIndexSeed.Payload` solo puede contener datos especializados que no existan en el contrato comun.

El riesgo principal es que un agente duplique datos comunes dentro de `Payload`, cree DTOs/modelos paralelos o modifique el flujo transaccional para resolver provider antes de que existan los tickets posteriores.

## Decision

Mantener el contrato actual y tratar SCRUM-278 como consolidacion de contrato, validacion, pruebas y documentacion.

No se deben crear:

- controllers;
- endpoints;
- repositories;
- SQL;
- providers RADICACION;
- DI nuevo;
- infraestructura paralela de mapping.

Solo se permite ajustar codigo si una validacion demuestra brecha real sobre:

- mapping `AlmacenarDocumentoRequest -> AlmacenarDocumentoCommand`;
- transporte `StorageContext`;
- validacion de `CabinetIndexSeed`;
- contract tests de seed/TRD.

## Official Flow

```text
AlmacenarDocumentoRequest
  -> StorageCommandManualMapper.MapToCommand(...)
  -> AlmacenarDocumentoCommand
  -> StorageContext
  -> CabinetIndexSeedEnvelopeValidationService
  -> CabinetIndexProviderExecutionContextBuilder
  -> CabinetIndexResolutionPoint futuro
  -> StorageCabinetIndexResolution futura
  -> StorageEffectiveCamposIndexacion
```

## Field Ownership

Frontend-owned para RADICACION:

```text
IdTipoDocumento
NombreTipoDocumento
ID_TIPODOCUMENTO
TIPODOCUMENTO
```

Provider-owned condicional posterior:

```text
IdArea
IdSerie
IdSubSerie
NombreArea
NombreSerie
NombreSubSerie
ID_AREA
ID_SERIE
ID_SUB_SERIE
NOMBREAREA
NOMBRESERIE
NOMBRESUBSERIE
```

SCRUM-278 solo transporta esta informacion. La precedencia final pertenece a SCRUM posteriores de provider/merge.

## Canonical Routes

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/ = NO APLICA
MiApp.DTOs/DTOs/GestorDocumental/AlmacenamientoDocumental/
MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/
MiApp.Services/Service/Mapping/GestorDocumental/AlmacenamientoDocumental/
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/
MiApp.Repository/Repositorio/<Dominio>/<Componente>/ = NO APLICA
Docs/GestorDocumental/AlmacenamientoDocumental/Core/SCRUM-278-contrato-proveedor-radicacion/
```

## API And Swagger

No aplica para este ticket. Si se detecta necesidad de tocar API, el cambio debe detenerse y actualizar OpenSpec antes de implementar.

Reglas obligatorias si aplica en una ampliacion futura:

- `[ApiController]`
- `[Authorize]`
- `AppResponses<T>`
- Swagger/OpenAPI
- controller sin SQL ni acceso directo a repositorios
- documentacion `05-Contratos-Api.md` y `06-Documento-Tecnico-Frontend.md`

## Repository And Persistence

No aplica para este ticket. Si por excepcion aprobada se crea repository, debe usar `DapperCrudEngine + QueryOptions`, SQL parametrizado y documentacion de excepcion.

## Dependency Injection

No aplica para este ticket. Si se registra un servicio nuevo, debe hacerse en extension method modular bajo:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
```

`Program.cs` solo puede recibir llamada de alto nivel.

## Testing Strategy

Pruebas focales esperadas:

- mapping completo de `Trd` y `CabinetIndexSeed`;
- `CabinetIndexSeed` opcional;
- semver invalido falla;
- payload que duplica datos comunes falla;
- `ExecutionContextBuilder` separa common context y payload especializado;
- frontend-owned `ID_TIPODOCUMENTO` se conserva ante conflicto;
- resolution point sin seed mantiene compatibilidad;
- resolution point con seed ejecuta provider una vez;
- provider faltante falla antes de resolver.

## Documentation Strategy

Crear documentacion tecnica formal:

```text
Docs/GestorDocumental/AlmacenamientoDocumental/Core/SCRUM-278-contrato-proveedor-radicacion/
  01-Resumen.md
  02-Cambios-Tecnicos.md
  03-Funciones.md
  04-Contratos.md
  05-Pruebas.md
  06-Observabilidad.md
```

Actualizar documentacion arquitectonica existente si el cambio altera reglas generales de Cabinet Index Providers.

## Risks

- El contrato ya existe; duplicarlo generaria deuda tecnica.
- `CabinetIndexSeed.Payload` puede crecer sin control si no se mantiene la validacion de datos comunes.
- Ejecutar E2E no es obligatorio para este ticket si no se toca flujo end-to-end ni API, pero debe justificarse.

## PR Composition Strategy

Strategy: docs_only

Final integration PR: DocuArchiCore

Full reconstruct policy: not_required

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | DocuArchiCore | documentation | docs_only | none | openspec_validate + prompt/manual_review |

## Context

- Jira issue key: `SCRUM-280`
- Jira summary: `TRD-PROVIDER-RADICACION`
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-280

## References

- `openspec/context/multi-repo-context.md`
- `openspec/context/OPSXJ_BACKEND_RULES.md`
- `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`
- `Docs/GestorDocumental/AlmacenamientoDocumental/Core/SCRUM-278-contrato-proveedor-radicacion/`
- `Docs/GestorDocumental/AlmacenamientoDocumental/Core/SCRUM-279-fuentes-provider-radicacion/`
- `Docs/Architecture/Almacenamiento/CabinetIndexProviders/Prompts-Radicacion/PROMPT-03-provider-radicacion-prioridad-trd.md`

## Problem Statement

El flujo de Cabinet Index ya puede transportar seed/TRD y ya tiene fuentes RADICACION internas. Falta el provider que convierta esas fuentes en una `StorageCabinetIndexResolution` consumible por el punto de resolucion de almacenamiento.

Riesgos principales:

- Implementar SQL o repositories dentro del provider.
- Sobrescribir tipo documental frontend-owned.
- Duplicar reglas ya existentes en `CabinetIndexEffectiveFieldsService`.
- Extender `StorageCabinetIndexResolution` sin necesidad.
- Registrar DI directamente en `Program.cs`.
- Ejecutar E2E innecesario para un cambio interno sin API.

## Current Code Observations

Existe infraestructura base:

- `IStorageCabinetIndexProvider`
- `StorageCabinetIndexProviderResolver`
- `StorageCabinetIndexResolution`
- `StorageCabinetIndexField`
- `CabinetIndexResolutionPoint`
- `CabinetIndexEffectiveFieldsService`
- `CabinetIndexValidationService`

SCRUM-279 ya dejo disponibles:

- `IRadicacionCabinetIndexSourceService`
- `RadicacionCabinetIndexSourceService`
- `RadicacionTrdHerenciaResult`
- repositories internos de expediente/documento origen
- DI de fuentes RADICACION

La forma actual de `StorageCabinetIndexField` es:

```csharp
public sealed class StorageCabinetIndexField
{
    public required string LogicalName { get; init; }
    public string? Value { get; init; }
    public bool IsRequired { get; init; }
    public string? Source { get; init; }
}
```

Por tanto, SCRUM-280 no debe inventar propiedades como `physicalColumn` u `ownership` dentro del field. La gobernanza de ownership debe seguir en `CabinetIndexEffectiveFieldsService` y `StorageCabinetIndexProviderPolicy`.

## Decision

Implementar `RadicacionCabinetIndexProvider` como provider interno de `MiApp.Services`.

El provider:

1. Valida contexto, policy/source module y TRD frontend-owned.
2. Consume `IRadicacionCabinetIndexSourceService`.
3. Construye campos TRD provider-owned desde fuente encontrada.
4. Completa faltantes permitidos desde seed frontend.
5. Fuerza tipo documental desde `StorageTrd`.
6. Retorna `StorageCabinetIndexResolution` con warnings.

No crea repositories nuevos. No consulta SQL. No toca API.

## Canonical Routes

### Services

```text
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/Radicacion/
```

Archivo esperado:

```text
RadicacionCabinetIndexProvider.cs
```

### DI

```text
DocuArchi.Api/Infrastructure/DependencyInjection/StorageServiceCollectionExtensions.cs
```

Registro esperado:

```csharp
services.AddScoped<IStorageCabinetIndexProvider, RadicacionCabinetIndexProvider>();
```

### Tests

```text
tests/TramiteDiasVencimiento.Tests/StorageEngine/CabinetIndexProviders/
```

Archivo esperado:

```text
RadicacionCabinetIndexProviderTests.cs
```

Actualizar si aplica:

```text
RadicacionDependencyInjectionTests.cs
```

### Docs

```text
Docs/GestorDocumental/AlmacenamientoDocumental/Core/SCRUM-280-trd-provider-radicacion/
```

## Provider Flow

```text
BuildAsync(context)
  -> validate context/common context/policy/source module
  -> validate StorageTrd.IdTipoDocumento
  -> validate StorageTrd.NombreTipoDocumento
  -> sourceService.ResolveAsync(context, defaultDbAlias)
  -> validate source result
  -> add TRD fields from source when present
  -> add TRD fields from seed for missing allowed fields
  -> add ID_TIPODOCUMENTO from StorageTrd.IdTipoDocumento
  -> add TIPODOCUMENTO from StorageTrd.NombreTipoDocumento
  -> return StorageCabinetIndexResolution
```

## Field Matrix

| Logical field | Primary source | Fallback | Ownership |
|---|---|---|---|
| `ID_AREA` | expediente/documento origen | seed TRD | ProviderOwnedWhenSourceExists |
| `ID_SERIE` | expediente/documento origen | seed TRD | ProviderOwnedWhenSourceExists |
| `ID_SUB_SERIE` | expediente/documento origen | seed TRD | ProviderOwnedWhenSourceExists |
| `NOMBREAREA` | expediente/documento origen | seed TRD | ProviderOwnedWhenSourceExists |
| `NOMBRESERIE` | expediente/documento origen | seed TRD | ProviderOwnedWhenSourceExists |
| `NOMBRESUBSERIE` | expediente/documento origen | seed TRD | ProviderOwnedWhenSourceExists |
| `ID_TIPODOCUMENTO` | seed TRD | none | FrontendOwned |
| `TIPODOCUMENTO` | seed TRD | none | FrontendOwned |

## Runtime Validation

Fail-fast:

- `context == null`
- `context.CommonContext == null`
- `context.CommonContext.NombreGabinete` vacio
- `context.Policy == null`
- `ProviderVersion` vacia
- `SourceModule` distinto de `RADICACION`
- `StorageTrd == null`
- `StorageTrd.IdTipoDocumento <= 0`
- `StorageTrd.NombreTipoDocumento` vacio
- source result null
- source result `Found=true` sin campos TRD
- resolution sin fields
- campos duplicados generados por el provider

Warnings no bloqueantes:

- expediente no encontrado
- documento origen no encontrado
- fuente opcional ausente
- TRD opcional tomado desde seed frontend

## Observability

Logs esperados:

- Information: provider start.
- Information: source service resolved.
- Information: resolution built.
- Warning: source not found but seed fallback allowed.
- Warning: optional field missing.
- Error: validation failure.

Campos minimos:

```text
requestId
providerName
providerVersion
cabinetName
sourceModule
sourceName
fieldsResolved
warningsCount
durationMs
errorCode
```

No registrar:

```text
tokens
passwords
connection strings
contenido documental
SQL sensible
```

## Testing Strategy

Pruebas obligatorias:

- Expediente/source found genera TRD fields.
- Si source found, seed solo completa faltantes permitidos.
- Si no hay source, seed TRD completa campos permitidos.
- `ID_TIPODOCUMENTO` siempre sale de `StorageTrd.IdTipoDocumento`.
- `TIPODOCUMENTO` siempre sale de `StorageTrd.NombreTipoDocumento`.
- Seed sin tipo documental requerido falla.
- Source result null falla.
- Source found sin campos TRD falla.
- Provider retorna warnings sin bloquear.
- DI registra `IStorageCabinetIndexProvider`.
- Provider resolver puede resolver `RADICACION`.

E2E:

- No se ejecuta si el cambio queda limitado al provider interno sin endpoint, controller, DTO/JSON o flujo end-to-end nuevo.
- Si se toca API o el flujo funcional completo, ejecutar `Tools/e2e-agent/` o documentar justificacion formal.

## Documentation Strategy

Crear:

```text
Docs/GestorDocumental/AlmacenamientoDocumental/Core/SCRUM-280-trd-provider-radicacion/
  01-Resumen.md
  02-Cambios-Tecnicos.md
  03-Funciones.md
  04-Contratos.md
  05-Runtime-Validation.md
  06-Pruebas.md
  07-Observabilidad.md
  08-Changelog.md
```

No crear documentos en raiz del repo ni directamente en la raiz de `Docs`.

## PR Composition Strategy

Strategy: `multi_repo_compatible_sequence`

Final integration PR: `DocuArchiCore`

Full reconstruct policy: `final_pr_only`

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Models | implementation | repo_build | SCRUM-279 merged | Contexto interno compila sin DTO/SQL/API |
| 2 | MiApp.Services | implementation | repo_build | MiApp.Models | Provider compila y tests provider pasan en final integration |
| 3 | DocuArchi.Api | implementation | architecture_guard | MiApp.Services | DI modular sin Program.cs directo |
| 4 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Models, MiApp.Services, DocuArchi.Api | OpenSpec, docs, tests y evidencia arquitectonica |

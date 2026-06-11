# SCRUM-267 - Documento Tecnico Publicable CabinetIndexSeed

## 1. Resumen Ejecutivo

SCRUM-267 extiende StorageEngineV2 con `CabinetIndexSeed`, un envelope opcional
para activar providers de indices de gabinete sin cambiar el endpoint ni hacer
crecer el contrato raiz por cada servicio funcional.

La capacidad permite que el frontend envie datos comunes en el contrato actual y
parametros especializados en `CabinetIndexSeed.Payload`. Backend valida el
`ProviderKey` contra un catalogo configurable y resuelve un provider registrado
en DI.

## 2. Principio Arquitectonico

```text
Contrato raiz
  = almacenamiento + contexto documental comun

CabinetIndexSeed.Payload
  = parametros especializados del provider

StorageContext.EffectiveCamposIndexacion
  = fuente interna final para validacion y persistencia
```

El diseño evita propiedades raiz por provider y evita acoplar providers al DTO
HTTP completo.

## 3. Contrato API

Endpoint existente:

```http
POST /api/gestor-documental/almacenamiento
```

Propiedad nueva opcional:

```csharp
public CabinetIndexSeedEnvelope? CabinetIndexSeed { get; init; }
```

Envelope:

```csharp
public sealed class CabinetIndexSeedEnvelope
{
    public string? SourceModule { get; init; }
    public string? ProviderKey { get; init; }
    public string? Version { get; init; }
    public JsonElement? Payload { get; init; }
}
```

Ejemplo:

```json
{
  "CabinetIndexSeed": {
    "SourceModule": "RADICACION",
    "ProviderKey": "RADICACION",
    "Version": "1.0.0",
    "Payload": {
      "ModoResolucion": "RespuestaRadicado",
      "IdDocumentoOrigen": 456
    }
  }
}
```

## 4. Catalogo Configurable

Los providers permitidos no se hardcodean en el resolver. Se configuran en:

```text
DocuArchi.Api/appsettings.json
StorageCabinetIndexProviders:Providers
```

Ejemplo de entrada:

```json
{
  "ProviderKey": "RADICACION",
  "ProviderName": "RADICACION",
  "ProviderVersion": "1.0.0",
  "SourceModule": "RADICACION",
  "AllowNullPayload": false,
  "AllowedProperties": [
    "ModoResolucion",
    "IdDocumentoOrigen",
    "NombreGabineteOrigen",
    "IdImagenOrigen"
  ],
  "ForbiddenCommonProperties": [
    "IdRespuestaRadicado",
    "IdTareaWorkflow",
    "IdRutaWorkflow",
    "IdExpediente",
    "IdTipoDocumento",
    "NombreTipoDocumento"
  ],
  "FieldOwnership": {
    "IdTipoDocumento": "FrontendOwned",
    "NombreTipoDocumento": "FrontendOwned",
    "ID_TIPODOCUMENTO": "FrontendOwned",
    "TIPODOCUMENTO": "FrontendOwned"
  }
}
```

## 5. Flujo

```mermaid
flowchart TD
    A[AlmacenarDocumentoRequest] --> B[AlmacenarDocumentoUseCase]
    B --> C[StorageContext]
    C --> D[DocumentStorageOrchestrator]
    D --> E[CabinetIndexResolutionPoint]
    E --> F{CabinetIndexSeed?}
    F -->|No| G[EffectiveCamposIndexacion desde request]
    F -->|Si| H[Validate Envelope]
    H --> I[PolicyResolver]
    I --> J[PolicyCatalog desde appsettings]
    J --> K[ProviderResolver]
    K --> L[IStorageCabinetIndexProvider.BuildAsync]
    L --> M[CabinetIndexValidationService]
    M --> N[FieldOwnershipPolicy]
    N --> O[EffectiveCamposIndexacion]
    G --> P[StorageValidationPipeline]
    O --> P
    P --> Q[MetadataAnalyzer]
    Q --> R[IdentityReservation]
    R --> S[StorageTransactionCoordinator]
    S --> T[PhysicalPhaseExecutor]
```

## 6. Integracion en StorageEngineV2

| Componente | Cambio |
|---|---|
| `AlmacenarDocumentoRequest` | Agrega `CabinetIndexSeed` opcional. |
| `AlmacenarDocumentoCommand` | Transporta `CabinetIndexSeed`. |
| `StorageContext` | Agrega seed, provider context y resolution. |
| `DocumentStorageOrchestrator` | Ejecuta `CabinetIndexResolutionPoint` antes de validacion, metadata, identidad y transaccion. |
| `StorageCabinetIndexProviderPolicyCatalog` | Lee policies desde `StorageCabinetIndexProviders:Providers`. |
| `StorageCabinetIndexProviderResolver` | Selecciona un provider registrado en DI. |
| `StorageTransactionCoordinator` | No resuelve providers; consume `EffectiveCamposIndexacion`. |

## 7. Registro DI

Servicios base:

```csharp
builder.Services.Configure<CabinetIndexProviderCatalogOptions>(
    builder.Configuration.GetSection("StorageCabinetIndexProviders"));

builder.Services.AddScoped<ICabinetIndexSeedEnvelopeValidationService, CabinetIndexSeedEnvelopeValidationService>();
builder.Services.AddScoped<ICabinetIndexProviderExecutionContextBuilder, CabinetIndexProviderExecutionContextBuilder>();
builder.Services.AddScoped<IStorageCabinetIndexProviderPolicyCatalog, StorageCabinetIndexProviderPolicyCatalog>();
builder.Services.AddScoped<IStorageCabinetIndexPolicyResolver, StorageCabinetIndexPolicyResolver>();
builder.Services.AddScoped<IStorageCabinetIndexProviderResolver, StorageCabinetIndexProviderResolver>();
builder.Services.AddScoped<ICabinetIndexFieldOwnershipPolicy, CabinetIndexFieldOwnershipPolicy>();
builder.Services.AddScoped<ICabinetIndexEffectiveFieldsService, CabinetIndexEffectiveFieldsService>();
builder.Services.AddScoped<ICabinetIndexValidationService, CabinetIndexValidationService>();
builder.Services.AddScoped<ICabinetIndexResolutionPoint, CabinetIndexResolutionPoint>();
```

Providers concretos:

```csharp
builder.Services.AddScoped<IStorageCabinetIndexProvider, RadicacionCabinetIndexProvider>();
```

## 8. Validaciones

| Validacion | Error |
|---|---|
| `ProviderKey` ausente | `CABIDX_SEED_PROVIDER_REQUIRED` |
| `Version` no semver | `CABIDX_SEED_VERSION_UNSUPPORTED` |
| Payload invalido | `CABIDX_SEED_PAYLOAD_INVALID` |
| Policy no configurada | `CABIDX_POLICY_NOT_FOUND` |
| Policy duplicada | `CABIDX_POLICY_AMBIGUOUS` |
| Provider no registrado | `CABIDX_PROVIDER_NOT_FOUND` |
| Provider duplicado | `CABIDX_PROVIDER_DUPLICATED` |
| Campos efectivos invalidos | `CABIDX_EFFECTIVE_FIELDS_INVALID` |

## 9. Reglas de Ownership

`FieldOwnership` resuelve conflictos entre campos enviados por frontend y campos
resueltos por provider.

Estrategias soportadas:

- `FrontendOwned`
- `ProviderOwned`
- `ProviderOwnedWhenSourceExists`
- `FailOnConflict`
- `WarnAndKeepRequest`
- `WarnAndKeepProvider`

Las reglas viven en configuracion, no en el resolver.

## 10. Anti-Hardcode

Queda prohibido agregar condiciones por provider dentro de
`StorageCabinetIndexPolicyResolver`.

Incorrecto:

```csharp
if (providerKey == "RADICACION") { ... }
```

Correcto:

```text
StorageCabinetIndexProviders:Providers
  + IStorageCabinetIndexProvider registrado en DI
```

## 11. Observabilidad

Campos minimos:

- `requestId`
- `nombreGabinete`
- `sourceModule`
- `providerKey`
- `payloadVersion`
- `providerName`
- `providerVersion`
- `fieldsInputCount`
- `providerFieldsCount`
- `effectiveFieldsCount`
- `ownershipConflicts`
- `warningsCount`
- `durationMs`

## 12. Evidencia

Validaciones ejecutadas:

```powershell
dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~CabinetIndexContractAndFlowTests"
node src/cli.js e2e-agent --config .tmp/config.scrum267.local.json --flow auto --no-interactive --target almacenamiento --input-file fixtures/scrum-267-storage-without-cabinet-index-seed.inputs.json --fixture smallPdf --allow-mutations --allow-destructive
```

Resultado:

- Build API: `0` errores.
- Tests CabinetIndex: `8/8` correctos.
- E2E StorageEngine sin `CabinetIndexSeed`: `passed`, `6/6` pasos, `0` fallos.

Evidencia E2E:

- `Tools/e2e-agent/reports/api-e2e-auto-20260611T220733Z-almacenamiento/api-e2e-auto-20260611T220733Z.summary.json`
- `Tools/e2e-agent/reports/api-e2e-auto-20260611T220733Z-almacenamiento/api-e2e-auto-20260611T220733Z.report.html`

## 13. Documentacion Relacionada

- `../StorageEngine/SCRUM-267-Arquitectura-CabinetIndexSeed.md`
- `../StorageEngine/SCRUM-267-Implementacion-Detallada-CabinetIndexSeed.md`
- `../StorageEngine/SCRUM-267-Pruebas-CabinetIndexSeed.md`
- `../StorageEngine/SCRUM-267-Observabilidad-CabinetIndexSeed.md`
- `../StorageEngine/SCRUM-267-Metadata.md`

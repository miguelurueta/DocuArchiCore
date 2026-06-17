# Pruebas

## Pruebas Focales Esperadas

Comando:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~StorageCommandMappingTests|FullyQualifiedName~CabinetIndexContractAndFlowTests"
```

Cobertura:

| Prueba | Cobertura |
| --- | --- |
| `StorageCommandMappingTests.MapToCommand_ShouldMapRequestAndInternalInputModels` | Mapping de DTO publico a command interno, incluyendo `Trd` y `CabinetIndexSeed`. |
| `AlmacenarDocumentoRequest_ShouldAcceptNullCabinetIndexSeed` | Compatibilidad request-only sin seed. |
| `SeedValidation_ShouldRejectInvalidSemver` | Version semver obligatoria. |
| `SeedValidation_ShouldRejectCommonContextDuplicationInPayload` | Payload no puede duplicar datos comunes. |
| `ExecutionContextBuilder_ShouldSeparateCommonContextAndSpecializedPayload` | Separacion CommonContext vs SpecializedPayload. |
| `EffectiveFields_ShouldKeepFrontendOwnedRadicacionTypeFields` | Proteccion frontend-owned de tipo documental. |
| `ResolutionPoint_WithoutSeed_ShouldBuildEffectiveFieldsWithoutProvider` | No se ejecuta provider si no hay seed. |
| `ResolutionPoint_WithSeed_ShouldExecuteProviderOnceAndFillResolution` | Provider se ejecuta una vez y llena resolucion. |
| `ResolutionPoint_WithSeedAndMissingProvider_ShouldFailBeforeResolution` | Provider faltante falla controlado antes de resolver. |

## Build

Comando esperado:

```powershell
dotnet build DocuArchiCore.sln
```

## Contract Tests

Las pruebas focales validan contrato de transporte DTO/Model interno y compatibilidad sin seed. No se requiere contract test HTTP porque SCRUM-278 no cambia controller, endpoint, Swagger ni shape JSON obligatorio.

## DI Tests

No aplican para este SCRUM porque no se agrega DI nuevo.

## Repository Tests

No aplican para este SCRUM porque no se agrega repository ni persistencia.

## E2E

No aplica para este SCRUM porque:

- no se crea API;
- no se cambia endpoint;
- no se integra aun el provider real RADICACION;
- no se modifica flujo funcional end-to-end;
- no se toca transaccion, fisico, compensacion ni persistencia.

Cobertura alternativa:

- pruebas focales de mapping;
- pruebas focales de validacion de seed;
- pruebas focales de contexto de provider;
- pruebas focales de resolution point sin seed y con seed.

## Evidencia Ejecutada

### OpenSpec

Comando:

```powershell
openspec.cmd validate scrum-278-implementacion-contrato-proveedor-radica --strict
```

Resultado:

```text
Change 'scrum-278-implementacion-contrato-proveedor-radica' is valid
```

Nota: el CLI emitio errores de telemetria PostHog por red restringida. No afectan la validacion del cambio.

### Build

Comando:

```powershell
dotnet build DocuArchiCore.sln
```

Resultado:

```text
Compilacion correcta.
0 errores.
9 advertencias existentes.
```

Advertencias observadas:

```text
NU1510 Microsoft.AspNetCore.Authorization probablemente no necesario.
CS860x nulabilidad en codigo existente.
```

### Tests Focales

Comando:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~StorageCommandMappingTests|FullyQualifiedName~CabinetIndexContractAndFlowTests"
```

Resultado:

```text
Correctas.
Superado: 9
Con error: 0
Omitido: 0
```

Advertencias observadas:

```text
NU1900 por acceso bloqueado a api.nuget.org para datos de vulnerabilidad.
CS8765/CS860x/CS862x en tests existentes.
```

## Pruebas No Ejecutadas

### E2E

No ejecutada.

Motivo:

```text
SCRUM-278 no crea API, no modifica endpoint, no integra provider real RADICACION y no cambia flujo funcional end-to-end.
```

Cobertura alternativa:

```text
OpenSpec strict
Build completo
Tests focales de mapping y Cabinet Index contract/flow
```

### DI

No ejecutada como suite especifica.

Motivo:

```text
No se agrega DI nuevo.
```

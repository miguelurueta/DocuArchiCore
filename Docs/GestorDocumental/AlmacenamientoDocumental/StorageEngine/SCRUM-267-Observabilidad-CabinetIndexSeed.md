# SCRUM-267 Observabilidad CabinetIndexSeed

## Objetivo

Permitir diagnosticar el comportamiento del nuevo punto de resolucion de indices
sin abrir transacciones ni depender de logs internos de providers especificos.

## Punto observable

Servicio:

```text
CabinetIndexResolutionPoint
```

Etapa registrada en el orchestrator:

```text
orchestrator.cabinetIndexResolution
```

La medicion se ejecuta antes de `StorageValidationPipeline`, metadata, identidad
y transaccion.

## Campos minimos esperados

| Campo | Uso |
|---|---|
| `requestId` | Correlacion de la operacion de almacenamiento. |
| `nombreGabinete` | Gabinete destino. |
| `sourceModule` | Modulo funcional que envia el seed. |
| `providerKey` | Hint recibido para policy. |
| `payloadVersion` | Version semver del payload. |
| `providerName` | Provider resuelto. |
| `providerVersion` | Version del provider. |
| `fieldsInputCount` | Campos recibidos en `CamposIndexacion`. |
| `providerFieldsCount` | Campos resueltos por provider. |
| `effectiveFieldsCount` | Campos finales usados por StorageEngine. |
| `ownershipConflicts` | Conflictos request/provider resueltos por policy. |
| `warningsCount` | Warnings generados por provider o ownership. |
| `durationMs` | Duracion de resolucion. |

## Eventos principales

### Information

- Seed ausente y campos efectivos construidos desde request.
- Policy resuelta.
- Provider resuelto.
- `BuildAsync` ejecutado.
- Resolution validada.
- Effective fields generados.

### Warning

- Warnings reportados por provider.
- Conflictos de ownership resueltos sin bloquear.
- Campos opcionales ausentes cuando la policy lo permita.

### Error

- Envelope invalido.
- Version no soportada.
- Payload invalido.
- Policy inexistente o ambigua.
- Provider inexistente o duplicado.
- Resolution nula o inconsistente.
- Effective fields invalidos.

## Fail-fast esperado

```mermaid
flowchart TD
    A[CabinetIndexSeed recibido] --> B[Validate Envelope]
    B -->|Fail| X[Error controlado sin transaccion]
    B -->|OK| C[Resolve Policy]
    C -->|Fail| X
    C -->|OK| D[Resolve Provider]
    D -->|Fail| X
    D -->|OK| E[BuildAsync]
    E -->|Fail/null| X
    E -->|OK| F[Validate Resolution]
    F -->|Fail| X
    F -->|OK| G[EffectiveCamposIndexacion]
    G --> H[Continua StorageEngine]
```

## Diagnostico rapido

| Sintoma | Revisar |
|---|---|
| Request viejo falla | Confirmar que `CabinetIndexSeed` este null/ausente y que `CamposIndexacion` conserve el formato anterior. |
| `CABIDX_SEED_VERSION_UNSUPPORTED` | Confirmar version semver `x.y.z`. |
| `CABIDX_SEED_PAYLOAD_INVALID` | Revisar JSON object, tamano, duplicados comunes y nombres fisicos prohibidos. |
| `CABIDX_POLICY_NOT_FOUND` | Confirmar entrada en `StorageCabinetIndexProviders:Providers` para `ProviderKey + Version`. |
| `CABIDX_POLICY_AMBIGUOUS` | Confirmar que no existan entradas duplicadas para el mismo `ProviderKey + Version`. |
| `CABIDX_PROVIDER_NOT_FOUND` | Confirmar que el provider real este registrado en DI. |
| Campos obligatorios faltantes | Revisar `EffectiveCamposIndexacion`, no solo `CamposIndexacion`. |
| Conflicto de valores | Revisar `FieldOwnershipPolicy` del provider. |

## Metricas sugeridas

Estas metricas quedan definidas como contrato de observabilidad para endurecer
en tickets posteriores si se conecta un backend de metricas:

```text
cabinet_index_seed_received_total
cabinet_index_provider_resolution_duration_ms
cabinet_index_effective_fields_count
cabinet_index_ownership_conflicts_total
cabinet_index_validation_fail_total
```

## Diagnostico de catalogo

```text
ProviderKey no configurado
  -> CABIDX_POLICY_NOT_FOUND

ProviderKey configurado, clase provider no registrada
  -> CABIDX_PROVIDER_NOT_FOUND

ProviderKey configurado, mas de una clase coincide
  -> CABIDX_PROVIDER_DUPLICATED
```

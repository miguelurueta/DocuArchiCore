# Cambios Tecnicos

## Estado Del Codigo

La exploracion confirma que el contrato base ya existe y no requiere recreacion.

## Rutas Revisadas

### DTOs

```text
MiApp.DTOs/DTOs/GestorDocumental/AlmacenamientoDocumental/AlmacenarDocumentoRequest.cs
MiApp.DTOs/DTOs/GestorDocumental/AlmacenamientoDocumental/TrdStorageDto.cs
MiApp.DTOs/DTOs/GestorDocumental/AlmacenamientoDocumental/CabinetIndexSeedEnvelope.cs
```

### Models

```text
MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/Input/StorageTrdInputModel.cs
MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/Input/StorageCabinetIndexSeedModel.cs
MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/Core/StorageContext.cs
```

### Services

```text
MiApp.Services/Service/Mapping/GestorDocumental/AlmacenamientoDocumental/StorageCommandManualMapper.cs
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/CabinetIndexSeedEnvelopeValidationService.cs
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/CabinetIndexProviderExecutionContextBuilder.cs
```

### Tests

```text
tests/TramiteDiasVencimiento.Tests/StorageCommandMappingTests.cs
tests/TramiteDiasVencimiento.Tests/StorageEngine/CabinetIndexProviders/CabinetIndexContractAndFlowTests.cs
```

## Decisiones

| Decision | Resultado |
| --- | --- |
| Crear nuevo DTO `RequestIndexSeed` | No. El contrato existente usa `CabinetIndexSeedEnvelope`. |
| Crear nuevo modelo `RequestTrdSeed` | No. El modelo existente es `StorageTrdInputModel`. |
| Cambiar controller/API | No aplica. |
| Crear repository | No aplica. |
| Registrar DI nuevo | No aplica. |
| Modificar JSON publico | No aplica. |

## Flujo Tecnico

```text
AlmacenarDocumentoRequest
  -> StorageCommandManualMapper.MapToCommand(...)
  -> AlmacenarDocumentoCommand
  -> StorageContext
  -> CabinetIndexSeedEnvelopeValidationService
  -> CabinetIndexProviderExecutionContextBuilder
```

## Compatibilidad

El seed es opcional. Si `CabinetIndexSeed` no llega, el flujo request-only debe conservar el comportamiento actual y construir campos efectivos desde `CamposIndexacion`.

## Reglas De Seguridad

- `CabinetIndexSeed.Payload` no puede duplicar datos comunes.
- `CabinetIndexSeed.Version` debe usar semver estricto.
- `ProviderKey` es obligatorio cuando se envia seed.
- No se aceptan propiedades fisicas o SQL en `Payload`.

## Persistencia

No hay cambios de persistencia. No se crean repositories ni SQL.

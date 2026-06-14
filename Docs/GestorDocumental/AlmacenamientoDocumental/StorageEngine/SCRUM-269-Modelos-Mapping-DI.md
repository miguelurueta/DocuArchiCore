# SCRUM-269 - Modelos Internos, Mapping y DI de Storage Engine

## Regla estructural

El flujo de almacenamiento documental no debe usar DTOs publicos como modelos internos.

Direccion oficial:

```text
DTOs publicos -> Services mapping -> Models internos -> Repository
```

Regla:

```text
MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental
  no referencia MiApp.DTOs
```

Los DTOs publicos siguen siendo la frontera HTTP/API y permanecen en `MiApp.DTOs`.

## Modelos internos

Los modelos internos de entrada viven en:

```text
MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/Input/
```

Modelos creados:

- `StorageDocumentInputModel`
- `StorageIndexFieldInputModel`
- `StorageInventoryInputModel`
- `StorageTrdInputModel`
- `StorageExpedienteInputModel`
- `StorageWorkflowInputModel`
- `StorageAnexoRespuestaInputModel`
- `StorageCabinetIndexSeedModel`
- `StorageCabinetIndexPayloadModel`

Estos modelos representan datos internos del proceso de almacenamiento. No son contratos HTTP y no deben exponerse desde controllers.

## Mapping oficial

La traduccion DTO -> modelo interno vive en:

```text
MiApp.Services/Service/Mapping/GestorDocumental/AlmacenamientoDocumental/
```

Archivos:

- `StorageCommandMapping.cs`
- `StorageCabinetIndexMapping.cs`
- `StorageCommandManualMapper.cs`

`StorageCommandManualMapper` se usa para preservar la normalizacion existente de `requestId` antes de construir `AlmacenarDocumentoCommand`.

`StorageTemporaryUploadMapping.cs` no se creo porque los DTOs de TemporaryUpload siguen siendo contratos de frontera del API de upload y no modelos internos del command/context de almacenamiento.

## Matriz DTO -> modelo

| DTO publico | Modelo interno |
|---|---|
| `AlmacenarDocumentoRequest` | `AlmacenarDocumentoCommand` |
| `DocumentoEntradaDto` | `StorageDocumentInputModel` |
| `CampoIndexacionDto` | `StorageIndexFieldInputModel` |
| `InventarioDocumentalDto` | `StorageInventoryInputModel` |
| `TrdStorageDto` | `StorageTrdInputModel` |
| `ExpedienteStorageDto` | `StorageExpedienteInputModel` |
| `WorkflowStorageDto` | `StorageWorkflowInputModel` |
| `AnexoRespuestaStorageDto` | `StorageAnexoRespuestaInputModel` |
| `CabinetIndexSeedEnvelope` | `StorageCabinetIndexSeedModel` |

## DI oficial

La composicion DI de Storage Engine vive en:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/StorageServiceCollectionExtensions.cs
```

Punto oficial:

```csharp
builder.Services.AddStorageEngine(builder.Configuration);
```

`Program.cs` no debe registrar directamente servicios, repositorios, reglas, options ni hosted services de:

- `AlmacenamientoDocumental`
- `EliminarDocumento`
- `TemporaryUpload`
- `CabinetIndex`
- `StorageDelete`

Los lifetimes actuales deben preservarse. Las reglas de eliminacion mantienen el orden de registro previo.

## Deuda externa identificada

La independencia completa de `MiApp.Models` respecto de `MiApp.DTOs` no puede cerrarse dentro de SCRUM-269 sin ampliar alcance fuera de almacenamiento.

Referencias no-storage pendientes:

```text
Models/Auntetnicacion/UserAuthContext.cs
Models/Auntetnicacion/SecondFactorAuthPayload.cs
Models/Radicacion/Tramite/CDeRelacionEstadoRetriccionD.cs
```

Estas referencias pertenecen a autenticacion y radicacion. Deben tratarse en un cambio separado antes de eliminar el `ProjectReference` completo de `MiApp.Models` hacia `MiApp.DTOs`.

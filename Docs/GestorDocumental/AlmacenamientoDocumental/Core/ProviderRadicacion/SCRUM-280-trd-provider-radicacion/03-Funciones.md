# Funciones

## RadicacionCabinetIndexProvider.BuildAsync

Ruta:

```text
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/Radicacion/RadicacionCabinetIndexProvider.cs
```

Firma:

```csharp
Task<StorageCabinetIndexResolution> BuildAsync(CabinetIndexProviderExecutionContext context)
```

Descripcion:

Construye la resolucion de campos gobernados TRD para source module `RADICACION`.

Parametros:

| Parametro | Tipo | Descripcion |
| --- | --- | --- |
| `context` | `CabinetIndexProviderExecutionContext` | Contexto interno del provider con request, gabinete, politica, seed TRD, payload especializado y `DefaultDbAlias`. |

Validaciones:

- `context` requerido.
- `CommonContext` requerido.
- `RequestId` requerido.
- `DefaultDbAlias` requerido.
- `NombreGabinete` requerido.
- `Policy` requerida.
- `SourceModule` o `Policy.SourceModule` debe ser `RADICACION`.
- `StorageTrd` requerido.
- `IdTipoDocumento` debe venir desde frontend y ser mayor a cero.
- `NombreTipoDocumento` debe venir desde frontend.

Salida:

```text
StorageCabinetIndexResolution
```

Campos generados:

| Campo | Fuente preferente | Fallback | Observacion |
| --- | --- | --- | --- |
| `ID_AREA` | Fuente RADICACION | Seed frontend | Warning si usa fallback. |
| `ID_SERIE` | Fuente RADICACION | Seed frontend | Warning si usa fallback. |
| `ID_SUB_SERIE` | Fuente RADICACION | Seed frontend | Warning si usa fallback. |
| `NOMBREAREA` | Fuente RADICACION | Seed frontend | Warning si usa fallback. |
| `NOMBRESERIE` | Fuente RADICACION | Seed frontend | Warning si usa fallback. |
| `NOMBRESUBSERIE` | Fuente RADICACION | Seed frontend | Warning si usa fallback. |
| `ID_TIPODOCUMENTO` | Seed frontend | No aplica | Campo obligatorio frontend-owned. |
| `TIPODOCUMENTO` | Seed frontend | No aplica | Campo obligatorio frontend-owned. |

## CabinetIndexProviderExecutionContextBuilder

Ruta:

```text
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/CabinetIndexProviderExecutionContextBuilder.cs
```

Responsabilidad:

Construir el contexto especializado de providers desde `StorageContext`.

Detalle agregado:

Propaga `StorageContext.DefaultDbAlias` hacia `CabinetIndexProviderExecutionContext.DefaultDbAlias`.

## AddStorageEngine

Ruta:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/StorageServiceCollectionExtensions.cs
```

Responsabilidad:

Centralizar DI de Storage Engine.

Detalle agregado:

Registra `RadicacionCabinetIndexProvider` como implementacion scoped de `IStorageCabinetIndexProvider`.


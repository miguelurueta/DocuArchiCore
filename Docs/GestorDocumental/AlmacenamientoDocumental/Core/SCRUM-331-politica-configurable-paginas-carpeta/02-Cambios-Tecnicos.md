# Cambios Tecnicos

## Archivos modificados

| Repo | Ubicacion | Pieza | Responsabilidad | Alcance |
|---|---|---|---|---|
| MiApp.Models | `Models/GestorDocumental/AlmacenamientoDocumental/Options/StorageFolderPolicyOptions.cs` | Options | Define defaults y validacion de politica de carpeta | Nuevo modelo de configuracion |
| MiApp.Models | `Models/GestorDocumental/AlmacenamientoDocumental/Identity/StorageIdentityReservationResult.cs` | Resultado | Expone valores efectivos de la politica para observabilidad | Extension interna |
| MiApp.Services | `Service/GestorDocumental/AlmacenamientoDocumental/Identity/StorageIdentityPolicy.cs` | Policy | Calcula carpeta por paginas con umbral configurable y guardrail | Cambio funcional |
| MiApp.Services | `Service/GestorDocumental/AlmacenamientoDocumental/Identity/StorageIdentityAllocator.cs` | Allocator | Loguea warning cuando carpeta llega al umbral | Observabilidad |
| DocuArchi.Api | `Infrastructure/DependencyInjection/StorageServiceCollectionExtensions.cs` | DI | Registra options `StorageEngine:FolderPolicy` | Composicion modular |
| DocuArchi.Api | `appsettings*.json` | Configuracion | Define valor operativo recomendado 700 | Configuracion host |
| DocuArchiCore | `tests/TramiteDiasVencimiento.Tests` | Tests | Cubre default, 700, limite 99999 y warning | Pruebas focales |

## Flujo antes

`StorageIdentityPolicy` usaba una constante interna de 230 paginas:

```text
rotar = NUMPAG_CARP + paginasDocumento > 230
```

## Flujo despues

`StorageIdentityPolicy` recibe `StorageFolderPolicyOptions` por `IOptions<T>` y conserva constructor sin argumentos para pruebas/default legacy.

```text
rotar = NUMPAG_CARP + paginasDocumento > MaxPaginasPorCarpeta
carpetaNueva = rotar ? NUMCARP + 1 : NUMCARP
si carpetaNueva > MaxNumeroCarpeta => StorageTransactionException
```

## Configuracion

```json
{
  "StorageEngine": {
    "FolderPolicy": {
      "MaxPaginasPorCarpeta": 700,
      "MaxNumeroCarpeta": 99999,
      "WarnNumeroCarpetaDesde": 90000
    }
  }
}
```

Si falta la seccion, el default efectivo es `230/99999/90000`.

## Validaciones

- `MaxPaginasPorCarpeta >= 230`.
- `MaxNumeroCarpeta > 0`.
- `WarnNumeroCarpetaDesde > 0`.
- `WarnNumeroCarpetaDesde < MaxNumeroCarpeta`.

## Observabilidad

El warning vive en `StorageIdentityAllocator`, que tiene contexto operacional y logger. Campos incluidos: `requestId`, `usuarioId`, `nombreGabinete`, `disco`, `carpetaActual`, `carpetaNueva`, `numPagCarpActual`, `paginasDocumento`, `maxPaginasPorCarpeta`, `maxNumeroCarpeta`, `warnNumeroCarpetaDesde`.

## Rollback

Quitar la seccion `StorageEngine:FolderPolicy` vuelve al comportamiento legacy 230. No requiere migracion de datos ni cambios de tabla.

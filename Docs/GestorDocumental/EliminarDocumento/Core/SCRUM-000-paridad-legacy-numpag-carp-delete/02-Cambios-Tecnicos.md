# Cambios tecnicos

## Archivos modificados

- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Transaction/StorageDeleteTransactionCoordinator.cs`
- `tests/TramiteDiasVencimiento.Tests/StorageDeleteTransactionCoordinatorTests.cs`
- `tests/TramiteDiasVencimiento.Tests/StorageDeleteDbIntegrationTests.cs`
- `openspec/changes/scrum-330-actualizacion-eliminar-numpag-carp/specs/jira-scrum-330/spec.md`
- Documentacion historica de delete StorageEngine bajo `Docs/GestorDocumental/EliminarDocumento/StorageEngine/`.

## Flujo antes

1. Lock documento.
2. Lock `disco_detalle`.
3. Calcular `NUMERO_IMAGENES - paginasLiberadas`.
4. Calcular `NUMPAG_CARP - paginasLiberadas`.
5. Bloquear si cualquiera quedaba negativo.
6. Actualizar ambos contadores.

## Flujo despues

1. Lock documento.
2. Lock `disco_detalle`.
3. Calcular `NUMERO_IMAGENES` con regla legacy.
4. Registrar warning si `NUMPAG_CARP` no alcanza, sin bloquear.
5. Eliminar documento.
6. Actualizar solo `NUMERO_IMAGENES`.

## Regla final NUMERO_IMAGENES

```csharp
var nuevoNumeroImagenes = lockedDisk.NumeroImagenes;
if (lockedDisk.NumeroImagenes > paginasLiberadas)
{
    nuevoNumeroImagenes = lockedDisk.NumeroImagenes - paginasLiberadas;
}
```

Si `NUMERO_IMAGENES <= paginasLiberadas`, se conserva el valor y se registra warning por paridad legacy.

## Regla final NUMPAG_CARP

`NUMPAG_CARP` no se decrementa durante delete. Si `NumPagCarp <= 0` o `NumPagCarp < paginasLiberadas`, se registra warning estructurado y la transaccion continua.

## RowsAffected

`RowsAffected["update_disk_folder_pages"]` queda en `0` porque el update no se ejecuta. No se reportan filas afectadas para una mutacion inexistente.

## Riesgos controlados

- El metodo `UpdateDiskFolderPagesAsync` permanece disponible en el repositorio para otros flujos.
- No se modificaron clases de almacenamiento ni calculo de carpeta activa.
- Los codigos de error existentes se mantienen; solo se elimina el falso bloqueo por `NUMPAG_CARP`.


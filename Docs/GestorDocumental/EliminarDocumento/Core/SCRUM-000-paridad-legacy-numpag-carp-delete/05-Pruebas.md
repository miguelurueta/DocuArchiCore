# Pruebas

## Unitarias agregadas

- `ExecuteAsync_ShouldNotBlockDelete_WhenNumPagCarpIsZero`
  - `NumeroImagenes = 32361`
  - `NumPagCarp = 0`
  - `Paginas = 861`
  - Espera `DELETE_DB_OK`, `UpdateDiskUsageAsync(..., 31500, ...)` y `UpdateDiskFolderPagesAsync` nunca invocado.

- `ExecuteAsync_ShouldPreserveNumeroImagenes_WhenLegacyDeleteWouldMakeItNegative`
  - `NumeroImagenes = 3`
  - `Paginas = 8`
  - Espera `DELETE_DB_OK`, `NUMERO_IMAGENES = 3`, warning operativo y `UpdateDiskFolderPagesAsync` nunca invocado.

## Pruebas ajustadas

- Tests exitosos del coordinador ya no configuran update de `NUMPAG_CARP`.
- Tests de integracion mockeada ya no configuran `UpdateDiskFolderPagesAsync`.
- El test aislado de repositorio para `UpdateDiskFolderPagesAsync` se conserva porque el metodo sigue existiendo.

## Comandos

```powershell
dotnet build
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "StorageDeleteTransactionCoordinatorTests|StorageDeleteWriteRepositoryTests" -nologo
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "Storage|Almacenamiento|Delete" -nologo
openspec.cmd validate scrum-330-actualizacion-eliminar-numpag-carp
```

## Resultado

- `dotnet build`: exitoso, 0 errores. Warnings preexistentes de nulabilidad/plataforma y `NU1510`.
- Pruebas focales: 29 superadas, 0 fallidas, 0 omitidas.
- Regresion `Storage|Almacenamiento|Delete`: 420 superadas, 0 fallidas, 3 omitidas por escenarios Docker/Testcontainers.
- `openspec.cmd validate scrum-330-actualizacion-eliminar-numpag-carp`: change valida. La CLI reporto fallo posterior de telemetria PostHog por red restringida.

## Evidencia de almacenamiento

No se modificaron clases, repositorios ni pruebas del flujo de almacenamiento. El cambio queda acotado al delete transaccional.

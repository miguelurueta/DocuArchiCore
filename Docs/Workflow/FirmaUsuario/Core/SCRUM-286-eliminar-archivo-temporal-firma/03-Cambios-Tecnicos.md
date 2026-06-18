# Cambios técnicos

## Rutas de código modificadas
- `MiApp.Services/Service/Workflow/Usuario/ServiceFirmaTemporalUsuarioWorkflow.cs`
- `MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/TemporaryUpload/StorageUploadCleanupService.cs`
- `tests/TramiteDiasVencimiento.Tests/ServiceFirmaTemporalUsuarioWorkflowTests.cs`
- `tests/TramiteDiasVencimiento.Tests/FirmaTemporalUsuarioWorkflowControllerTests.cs`
- `tests/TramiteDiasVencimiento.Tests/StorageUploadCleanupServiceTests.cs`

## ServiceFirmaTemporalUsuarioWorkflow
Se agregó callback de eviction al registro en `IMemoryCache`. Cuando el token sale del cache, se intenta borrar el archivo físico asociado.

El borrado valida:
- Root temporal.
- Subcarpeta `signatures`.
- Prefijo `firma_workflow_`.
- Extensión `.png`.

## StorageUploadCleanupService
Se agregó limpieza de archivos vencidos en `{TempRoot}/signatures` con patrón `firma_workflow_*.png`.

El cleanup conserva:
- Firmas recientes.
- Archivos no relacionados dentro de `signatures`.
- Backups `replacement-versions`.

## Contrato API
Sin cambios. `Download(token)` sigue retornando el archivo y no elimina inmediatamente el temporal.

## DI
Sin cambios. No se agregaron servicios ni registros.

## Repository
Sin cambios. No se agregaron repositorios ni SQL.

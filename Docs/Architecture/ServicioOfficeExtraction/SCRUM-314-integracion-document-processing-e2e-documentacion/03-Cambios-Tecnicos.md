# Cambios Tecnicos

## MiApp.Services

- `DocumentProcessingService.SelectProcessor` amplia routing Office.
- `PhysicalPathDocumentProcessingSourceResolver` valida:
  - ruta requerida;
  - ruta absoluta;
  - normalizacion segura;
  - archivo existente;
  - pertenencia a `allowedPhysicalPathRoot`, `physicalPathRoot` o `%TEMP%` por defecto.
- `StoredDocumentDocumentProcessingResolver` resuelve:
  - metadata fisica con `IReemplazoPdfDocumentLocationRepository`;
  - rutas activas con `IStorageRouteRepository`;
  - carpeta legacy con `IStorageFolderLegacyPolicy`;
  - raiz segura con `IStoragePathResolver`.

## DocuArchi.Api

- `AddDocumentProcessing` registra `StoredDocumentDocumentProcessingResolver`.
- Se registran dependencias de storage usadas por el resolver cuando el modulo Document Processing se carga.

## Persistencia

No hay migracion nueva. Se reutilizan:

- `ra_docproc_job`
- `ra_docproc_artifact`
- `ra_docproc_event`
- `ra_office_job`
- `ra_office_artifact`
- `ra_office_text_chunk`

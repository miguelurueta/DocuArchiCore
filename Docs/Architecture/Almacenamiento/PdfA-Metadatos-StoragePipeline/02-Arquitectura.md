# Arquitectura objetivo

## 1. Flujo real actual

El sistema actual no comienza almacenando. Primero realiza upload temporal:

```text
POST upload-temporal/init
  -> StorageLargeUploadService.InitAsync

PUT upload-temporal/{ruta}/{archivo}/chunk/{index}
  -> StorageLargeUploadService.UploadChunkAsync

POST upload-temporal/{ruta}/{archivo}/complete
  -> StorageLargeUploadService.CompleteAsync
  -> valida chunks
  -> arma archivo temporal final
  -> valida tamano/hash
  -> marca Completed

POST api/gestor-documental/almacenamiento
  -> AlmacenamientoDocumentalController
  -> AlmacenarDocumentoUseCase
  -> EnsureCompletedAsync
  -> DocumentStorageOrchestrator
  -> StorageValidationPipeline
  -> StorageDocumentMetadataAnalyzer
  -> StorageIdentityReservationCoordinator
  -> StorageTransactionCoordinator
  -> StoragePhysicalPhaseExecutor
```

## 2. Decision arquitectonica

El procesamiento documental se implementa despues de que el documento queda almacenado correctamente.

```text
Almacenamiento actual completado
  -> crear jobs documentales
  -> responder al cliente
  -> worker procesa PDF/A y metadata
  -> actualizar estados
```

## 3. Extension propuesta dentro del flujo real

```text
DocumentStorageOrchestrator
  -> ValidationPipeline
  -> MetadataAnalyzer
  -> IdentityReservation
  -> TransactionCoordinator
  -> PhysicalPhaseExecutor
  -> StorageProcessingPolicyResolver       NUEVO
  -> StorageProcessingJobEnqueuer          NUEVO
```

El worker vive fuera del orchestrator:

```text
StorageDocumentProcessingWorker
  -> StorageProcessingJobRepository
  -> DocumentProcessingService
  -> PdfAConverter
  -> PdfMetadataEmbedder
  -> PdfAValidator
```

## 4. Componentes propuestos

| Componente | Capa | Responsabilidad |
| --- | --- | --- |
| `IDocumentProcessingService` | Services | Orquestar conversion PDF/A, metadata y validacion. |
| `IPdfAConverter` | Services/Adapter | Convertir PDF a PDF/A sin acoplar libreria concreta. |
| `IPdfMetadataEmbedder` | Services/Adapter | Escribir XMP/metadatos dentro del PDF. |
| `IPdfAValidator` | Services/Adapter | Validar cumplimiento PDF/A. |
| `IStorageProcessingPolicyResolver` | Services | Determinar si aplica PDF/A/metadata segun contexto. |
| `IStorageProcessingJobEnqueuer` | Services | Crear jobs despues del almacenamiento. |
| `IStorageProcessingJobRepository` | Repository | Persistir, adquirir y actualizar jobs. |
| `StorageDocumentProcessingWorker` | Worker | Ejecutar jobs asincronos y reintentos. |
| `DocumentProcessingController` | API | Exponer PDF/A/metadata como API independiente. |

## 5. Politicas

Ejemplo conceptual:

```json
{
  "policyName": "workflow-contabil",
  "gabinete": "CONTABIL",
  "sourceModule": "WORKFLOW",
  "pdfA": {
    "enabled": true,
    "mode": "async",
    "profile": "PDF/A-2B",
    "maxAttempts": 3
  },
  "metadata": {
    "enabled": true,
    "writeToDatabase": true,
    "writeToPdf": true,
    "mode": "async"
  }
}
```

## 6. Regla de responsabilidad

| Elemento | Debe hacer | No debe hacer |
| --- | --- | --- |
| Controller almacenamiento | HTTP, claims, feature flag, use case | PDF/A, metadata, worker |
| UseCase | Validacion basica, contexto | Conversion documental |
| Orchestrator | Flujo documental y creacion de jobs | Ejecutar worker directamente |
| Worker | Procesamiento pesado y reintentos | Abrir transaccion principal de almacenamiento |
| Repository | Persistencia | Reglas de negocio |

## 7. Estrategia de primera version

- PDF/A async.
- Metadata embebida async.
- Metadata de gabinete/BD conserva flujo actual.
- Job auditable obligatorio.
- Reintento manual o programado.
- API independiente para conversion y metadata.
- Sin reemplazar el flujo actual de almacenamiento.


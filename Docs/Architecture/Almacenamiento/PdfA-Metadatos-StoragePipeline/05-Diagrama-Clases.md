# Diagrama de clases y contratos

## 1. Diagrama Mermaid

```mermaid
classDiagram
    class DocumentStorageOrchestrator {
        +ExecuteAsync(StorageContext context)
    }

    class IStorageProcessingPolicyResolver {
        +ResolveAsync(StorageContext context, StorageTransactionResult result)
    }

    class IStorageProcessingJobEnqueuer {
        +EnqueueAsync(StorageProcessingJobRequest request)
    }

    class IStorageProcessingJobRepository {
        +CreatePendingAsync(job)
        +TryAcquireNextAsync()
        +MarkRunningAsync(jobId)
        +MarkCompletedAsync(jobId)
        +MarkRetryPendingAsync(jobId)
        +MarkFailedAsync(jobId)
    }

    class StorageDocumentProcessingWorker {
        +ExecuteAsync()
    }

    class IDocumentProcessingService {
        +ConvertToPdfAAsync(request)
        +EmbedMetadataAsync(request)
        +ConvertAndEmbedAsync(request)
        +ValidatePdfAAsync(request)
    }

    class IPdfAConverter {
        +ConvertAsync(request)
    }

    class IPdfMetadataEmbedder {
        +EmbedAsync(request)
    }

    class IPdfAValidator {
        +ValidateAsync(request)
    }

    class DocumentProcessingController {
        +ConvertToPdfA()
        +EmbedMetadata()
        +ConvertAndEmbed()
    }

    DocumentStorageOrchestrator --> IStorageProcessingPolicyResolver
    DocumentStorageOrchestrator --> IStorageProcessingJobEnqueuer
    IStorageProcessingJobEnqueuer --> IStorageProcessingJobRepository
    StorageDocumentProcessingWorker --> IStorageProcessingJobRepository
    StorageDocumentProcessingWorker --> IDocumentProcessingService
    IDocumentProcessingService --> IPdfAConverter
    IDocumentProcessingService --> IPdfMetadataEmbedder
    IDocumentProcessingService --> IPdfAValidator
    DocumentProcessingController --> IDocumentProcessingService
```

## 2. Contratos sugeridos

```csharp
public interface IStorageProcessingPolicyResolver
{
    Task<StorageProcessingPolicy> ResolveAsync(
        StorageContext context,
        StorageTransactionResult transactionResult,
        CancellationToken cancellationToken);
}
```

```csharp
public interface IStorageProcessingJobEnqueuer
{
    Task<IReadOnlyList<StorageProcessingJobResult>> EnqueueAsync(
        StorageProcessingJobRequest request,
        CancellationToken cancellationToken);
}
```

```csharp
public interface IDocumentProcessingService
{
    Task<DocumentProcessingResult> ConvertToPdfAAsync(
        PdfAConversionRequest request,
        CancellationToken cancellationToken);

    Task<DocumentProcessingResult> EmbedMetadataAsync(
        MetadataEmbeddingRequest request,
        CancellationToken cancellationToken);

    Task<DocumentProcessingResult> ConvertAndEmbedAsync(
        ConvertAndEmbedRequest request,
        CancellationToken cancellationToken);
}
```

## 3. Responsabilidades

| Clase/Interfaz | Responsabilidad |
| --- | --- |
| `DocumentStorageOrchestrator` | Mantener flujo actual y crear jobs despues de la fase fisica. |
| `IStorageProcessingPolicyResolver` | Resolver politica aplicable. |
| `IStorageProcessingJobEnqueuer` | Traducir politica en jobs persistentes. |
| `IStorageProcessingJobRepository` | Persistir y controlar concurrencia de jobs. |
| `StorageDocumentProcessingWorker` | Ejecutar jobs fuera del request. |
| `IDocumentProcessingService` | Orquestar capacidades documentales reutilizables. |
| `IPdfAConverter` | Adaptador de conversion PDF/A. |
| `IPdfMetadataEmbedder` | Adaptador de metadata embebida. |
| `IPdfAValidator` | Adaptador de validacion PDF/A. |


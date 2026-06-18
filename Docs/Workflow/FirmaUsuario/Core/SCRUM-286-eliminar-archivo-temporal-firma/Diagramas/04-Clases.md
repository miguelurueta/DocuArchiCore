# Clases

```mermaid
classDiagram
    class FirmaTemporalUsuarioWorkflowController {
        +Get()
        +Download(token)
    }

    class IServiceFirmaTemporalUsuarioWorkflow {
        +SolicitaFirmaTemporalAsync(idUsuarioWorkflow, alias)
        +TryResolveFirmaTemporal(token, idUsuarioWorkflow, out filePath, out contentType, out fileName)
    }

    class ServiceFirmaTemporalUsuarioWorkflow {
        -IMemoryCache memoryCache
        -IStorageUploadPathResolver pathResolver
        -TryDeleteSignatureFile(fullPath, tempRoot)
    }

    class StorageUploadCleanupService {
        +CleanupExpiredAsync()
        -CleanupExpiredSignatureFiles(root, ttl, now)
    }

    FirmaTemporalUsuarioWorkflowController --> IServiceFirmaTemporalUsuarioWorkflow
    ServiceFirmaTemporalUsuarioWorkflow ..|> IServiceFirmaTemporalUsuarioWorkflow
    ServiceFirmaTemporalUsuarioWorkflow --> StorageUploadCleanupService : comparte temp root
```

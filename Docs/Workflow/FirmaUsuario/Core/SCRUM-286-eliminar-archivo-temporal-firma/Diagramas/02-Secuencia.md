# Secuencia

```mermaid
sequenceDiagram
    autonumber
    participant FE as Frontend
    participant API as FirmaTemporalUsuarioWorkflowController
    participant SRV as ServiceFirmaTemporalUsuarioWorkflow
    participant FS as Temp/signatures
    participant MC as IMemoryCache
    participant CL as StorageUploadCleanupService

    FE->>API: GET /firma-temporal
    API->>SRV: SolicitaFirmaTemporalAsync
    SRV->>FS: WriteAllBytesAsync(firma_workflow_*.png)
    SRV->>MC: Set token TTL + eviction callback
    SRV-->>API: AppResponses<FirmaTemporalUsuarioWorkflowDto>
    API-->>FE: 200 metadata
    FE->>API: GET /firma-temporal/download/{token}
    API->>SRV: TryResolveFirmaTemporal
    SRV-->>API: path/contentType/fileName
    API-->>FE: FileContentResult
    MC-->>FS: Eviction callback borra archivo asociado
    CL->>FS: Cleanup vencidos firma_workflow_*.png
```

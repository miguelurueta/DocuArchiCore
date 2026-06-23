# Secuencia

```mermaid
sequenceDiagram
  participant W as Worker
  participant S as DocumentExtractionService
  participant I as DocumentIndexRepository
  participant L as LocationRepository
  participant R as StorageRouteRepository
  participant F as FileSystem
  participant E as EventRepository

  W->>S: RunBatchAsync(options)
  S->>I: GetByStableSourceIdAsync
  S->>L: GetLocationByIdAsync
  S->>R: GetRoutesAsync
  S->>F: Resolver DIG########.*
  S->>F: Leer TXT/PDF o clasificar extension
  S->>I: UpdateExtractionAsync
  S->>E: InsertAsync(document_extraction)
  S-->>W: AppResponses<BatchResult>
```


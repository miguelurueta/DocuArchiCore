# Diagrama De Secuencia

```mermaid
sequenceDiagram
  autonumber
  participant UI as UI/Herramienta Operativa
  participant API as RespuestaHistoricalContextIndexacionController
  participant Admin as DocumentExtractionAdminService
  participant Extractor as DocumentExtractionService
  participant Repo as ContextPersistenceRepository
  participant DB as MySQL ra_context_history_*

  UI->>API: POST /extraer-documentos
  API->>API: Validar JWT, defaulalias, usuarioid, perm
  API->>Admin: RunAsync(request, alias, usuario, requestId)
  Admin->>Repo: Buscar documentos por respuesta/rango/stableSourceIds
  Repo->>DB: SELECT ra_context_history_document_index
  DB-->>Repo: Documentos candidatos
  Repo-->>Admin: Lista documentos
  Admin->>Admin: Validar limites y deduplicar gabinete+id_documento
  Admin->>Extractor: RunBatchAsync(stableSourceIds, options)
  loop Por documento
    Extractor->>Repo: Obtener indice y ubicacion documental
    Extractor->>Extractor: Extraer texto y evaluar calidad
    alt Texto util
      Extractor->>Repo: Insertar fragmentos
      Extractor->>Repo: Actualizar estado ready
    else Requiere OCR o no usable
      Extractor->>Repo: Limpiar fragmentos previos
      Extractor->>Repo: Actualizar estado pending_ocr
    else Formato no soportado
      Extractor->>Repo: Actualizar estado unsupported
    else Error
      Extractor->>Repo: Actualizar estado failed
    end
    Extractor->>Repo: Insertar evento document_extraction
  end
  Extractor-->>Admin: Conteos por estado
  Admin-->>API: Response sanitizado
  API-->>UI: AppResponses<RunResponseDto>
```

## Notas

- El controller no accede directamente a repositorios.
- El texto documental completo nunca retorna a UI.
- `dryRun=true` corta antes de persistir cambios.

# Secuencia completa

```mermaid
sequenceDiagram
    autonumber
    actor O as Operador
    participant UI as Frontend
    participant API as IndexacionController
    participant AUTH as Claims y permisos
    participant ADM as ExtractionAdminService
    participant IDX as IndexRepository
    participant EXT as ExtractionService
    participant FAC as RequestFactory
    participant ADP as DocProcessingAdapter
    participant DP as IDocumentProcessingService
    participant MAP as ResultMapper
    participant DBH as DB histórico
    participant DPD as DB DocProc

    O->>UI: Define selección y opciones
    UI->>API: POST extraer-documentos + Bearer
    API->>AUTH: Validar alias, usuario y permiso
    alt claim inválido
      API-->>UI: 400/401 INVALID_CLAIM
    else permiso ausente
      API-->>UI: 403 FORBIDDEN
    else autorizado
      API->>ADM: RunAsync(request, context)
      ADM->>ADM: Validar selección, límites, force y OCR
      alt request inválido
        ADM-->>UI: 400 INVALID_REQUEST
      else válido
        alt stableSourceIds
          ADM->>IDX: SearchByStableSourceIdsAsync
        else id o rango
          ADM->>IDX: SearchByRangeAsync
        end
        IDX->>DBH: SELECT parametrizado
        DBH-->>ADM: candidatos
        ADM->>ADM: limitar y deduplicar
        alt cero candidatos
          ADM-->>UI: 200 status empty
        else dryRun
          ADM->>EXT: RunBatchAsync dryRun
          EXT-->>UI: 200 simulación
        else ejecución real
          loop cada documento único, máximo 20
            ADM->>EXT: ProcessDocumentAsync
            EXT->>IDX: Obtener índice
            IDX->>DBH: SELECT documento
            DBH-->>EXT: record y metadata
            EXT->>FAC: FromDocumentIndex
            FAC-->>EXT: request interno
            EXT->>ADP: ProcessAsync
            ADP->>FAC: ToDocumentProcessingRequest
            FAC-->>ADP: request canónico
            ADP->>DP: CreateJobAsync
            DP->>DPD: INSERT job y evento
            DPD-->>ADP: accepted + jobId
            alt rechazado
              ADP->>MAP: FromAccepted
            else aceptado
              ADP->>DP: GetJobAsync(jobId)
              DP->>DPD: SELECT status y artefactos
              DPD-->>ADP: job status
              ADP->>MAP: FromStatus
            end
            MAP-->>EXT: estado normalizado
            EXT->>IDX: UpdateExtractionAsync
            IDX->>DBH: UPDATE índice y metadata
            opt estado ready
              EXT->>IDX: Reemplazar fragmentos
              IDX->>DBH: DELETE e INSERT fragmentos
            end
          end
          alt fallo global
            ADM-->>UI: error sanitizado
          else documentos fallidos
            ADM-->>UI: 200 meta partial
          else completo
            ADM-->>UI: 200 meta success
          end
        end
      end
    end
```

## Correlación

| Identificador | Origen | Uso |
|---|---|---|
| requestId | header o TraceIdentifier | petición y soporte |
| operationId | AdminService | lote completo |
| stableSourceId | índice histórico | documento lógico |
| docprocJobId | Document Processing | job interno; no requerido por UI |

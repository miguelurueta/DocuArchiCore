# Casos De Uso

```mermaid
flowchart LR
    Operador[Operador backend o job historico]
    Servicio[RespuestaHistoricalDocumentExtractionService]
    Factory[RespuestaHistoricalDocumentProcessingRequestFactory]
    Adapter[IRespuestaHistoricalDocumentProcessingAdapter]
    DocProc[IDocumentProcessingService]
    Historico[(ra_context_history_document_index)]
    Jobs[(ra_docproc_job / ra_docproc_event)]

    Operador -->|Solicita extraccion historica| Servicio
    Servicio -->|Lee documento historico| Historico
    Servicio -->|Construye contrato interno| Factory
    Factory -->|RespuestaHistoricalDocumentProcessingRequest| Adapter
    Adapter -->|CreateJobAsync / GetJobAsync| DocProc
    DocProc -->|Crea job y evento| Jobs
    Adapter -->|Resultado normalizado| Servicio
    Servicio -->|metadata_json.document_processing| Historico
```

## Casos cubiertos

| Caso | Actor | Resultado esperado |
|---|---|---|
| CU-01 Procesar documento historico | Servicio interno de Contexto Historico | Crea job DocProc y persiste trazabilidad historica. |
| CU-02 Reintento diagnostico | Operador/backend job | Reutiliza `stableSourceId` y puede forzar reproceso sin romper metadata previa. |
| CU-03 Documento no soportado | Adapter DocProc | Normaliza a estado historico compatible y conserva `original_status`. |

# Integracion Contexto Historico con Document Processing

## Proposito

Esta carpeta contiene la secuencia de prompts para migrar el consumidor funcional de Contexto Historico hacia `IDocumentProcessingService`, conservando los servicios OCR y Office existentes como motores internos reutilizables y evitando duplicar procesamiento documental.

## Decision arquitectonica

Contexto Historico no debe orquestar directamente OCR ni Office. Debe resolver sus documentos de dominio y solicitar procesamiento a Document Processing.

```text
ContextoHistorico.DocumentExtraction
        |
        v
IDocumentProcessingService
        |
        v
DocumentProcessingOrchestrator
        |
        +--> OCR interno reutilizado
        +--> Office interno reutilizado
```

## Secuencia de prompts

1. `01-contexto-historico-adaptador-consumo-docproc.md`
   - Adapta el servicio actual de Contexto Historico para consumir Document Processing.
   - Mantiene compatibilidad del flujo actual.

2. `02-contexto-historico-persistencia-estados-fragmentos.md`
   - Mapea resultados de Document Processing hacia tablas `ra_context_history_*`.
   - Impide indexar fragmentos corruptos.

3. `03-contexto-historico-e2e-real-documentacion-cierre.md`
   - Ejecuta E2E real con respuestas historicas existentes.
   - Documenta evidencia SQL, tablas afectadas, permisos y riesgos.

## Relacion con prompts superiores

Depende de:

- `Docs/Architecture/ServicioDocumentProcessing/Pormpts/01-docproc-modelo-datos-ra-docproc.md`
- `Docs/Architecture/ServicioDocumentProcessing/Pormpts/02-docproc-api-servicio-contratos.md`
- `Docs/Architecture/ServicioDocumentProcessing/Pormpts/03-docproc-source-resolvers-temporary-stored-physical.md`
- `Docs/Architecture/ServicioDocumentProcessing/Pormpts/04-docproc-orquestador-routing-ocr-office.md`
- `Docs/Architecture/SevicioOCR/Pormpts/05-ocr-integracion-document-processing-e2e-documentacion.md`
- `Docs/Architecture/ServicioOfficeExtraction/Pormpts/05-office-integracion-document-processing-e2e-documentacion.md`

## Regla central

Los servicios existentes bajo:

`MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/`

no deben duplicarse. Deben quedar como fachadas de compatibilidad o consumidores de `IDocumentProcessingService`, mientras OCR y Office se encapsulan como procesadores internos reutilizables.

## Estado SCRUM-323

Implementado el primer adaptador incremental:

- `DocumentExtraction/DocumentProcessing/Requests/RespuestaHistoricalDocumentProcessingModels.cs`
- `DocumentExtraction/DocumentProcessing/Requests/RespuestaHistoricalDocumentProcessingRequestFactory.cs`
- `DocumentExtraction/DocumentProcessing/Mappers/RespuestaHistoricalDocumentProcessingResultMapper.cs`
- `DocumentExtraction/DocumentProcessing/Adapters/IRespuestaHistoricalDocumentProcessingAdapter.cs`
- `DocumentExtraction/DocumentProcessing/Adapters/RespuestaHistoricalDocumentProcessingAdapter.cs`

Decision de compatibilidad: el modelo historico actual no tiene estado `low_quality`; por eso `low_quality`, `warning` y estados pendientes de Document Processing se mapean a `pending_ocr` y se conserva el estado original en `metadata_json.document_processing.original_status`.

Documentacion tecnica del cambio: `Docs/DocumentProcessing/ContextoHistorico/Core/SCRUM-323-contexto-historico-consumo-document-processing/01-integracion-contexto-historico-docproc/`.

## Estado SCRUM-325

Implementado el cierre E2E real y documental:

- Prueba viva: `Tools/e2e-agent/test/scrum325ContextHistoryDocumentProcessingCloseout.live.e2e.test.js`.
- Habilitacion explicita: `RUN_SCRUM325_LIVE_E2E=1`.
- Fixture por defecto: `SCRUM325_ID_RESPUESTA_RADICADO=615`.
- Permiso validado en JWT: `gcor.ctxhist.index.operar`.
- Evidencia SQL sobre `ra_docproc_*`, `ra_context_history_*` y referencias condicionales a `ra_ocr_job` / `ra_office_job`.

La tabla real de eventos de Contexto Historico es `ra_context_history_context_events` en plural. Cualquier validacion manual debe usar ese nombre.

Documentacion tecnica del cierre: `Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/SCRUM-325-implementacion-pruebas-e2e-integracion-historico/03-e2e-real-cierre-contexto-historico-docproc/`.

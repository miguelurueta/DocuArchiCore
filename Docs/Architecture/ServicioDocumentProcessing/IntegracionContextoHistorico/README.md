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
# SCRUM-323 - Contexto Historico consumo Document Processing

## Identificacion

- SCRUM: `SCRUM-323`
- Modulo: `DocumentProcessing/ContextoHistorico`
- Cambio OpenSpec: `scrum-323-contexto-histrico-consumo-document-proce`
- Prompt base: `Docs/Architecture/ServicioDocumentProcessing/IntegracionContextoHistorico/01-contexto-historico-adaptador-consumo-docproc.md`
- Tipo de cambio: proceso end-to-end interno, multi-repo, sin API publica nueva.

## Objetivo

Adaptar la extraccion documental de Contexto Historico para consumir `IDocumentProcessingService` como punto unico de procesamiento documental, sin duplicar motores OCR/Office y sin romper los contratos actuales de indexacion historica.

## Repos impactados

| Repo | Impacto | Motivo |
|---|---|---|
| `MiApp.Services` | Codigo | Adapter, factory, mapper e integracion en servicios de extraccion documental historica. |
| `MiApp.Models` | Codigo | Nuevo campo interno `UsuarioId` en opciones de extraccion para resolver `stored-document` sin usuario hardcodeado. |
| `DocuArchi.Api` | Codigo | Registro DI modular en `RespuestaHistoricalContextServiceCollectionExtensions`. |
| `DocuArchiCore` | Docs/tests/OpenSpec | Documentacion, pruebas focales, E2E live y artefactos OpenSpec. |

## Rutas de codigo modificadas

- `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/IRespuestaHistoricalDocumentExtractionService.cs`
- `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/IRespuestaHistoricalDocumentExtractionAdminService.cs`
- `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/DocumentProcessing/`
- `MiApp.Models/Models/GestionCorrespondencia/AgentContext/ContextoHistorico/RespuestaHistoricalDocumentExtractionModels.cs`
- `DocuArchi.Api/Infrastructure/DependencyInjection/RespuestaHistoricalContextServiceCollectionExtensions.cs`
- `DocuArchiCore/Tools/e2e-agent/test/scrum323ContextHistoryDocumentProcessing.live.e2e.test.js`
- `DocuArchiCore/tests/TramiteDiasVencimiento.Tests/RespuestaHistoricalDocumentProcessingAdapterTests.cs`
- `DocuArchiCore/tests/TramiteDiasVencimiento.Tests/RespuestaHistoricalContextDependencyInjectionTests.cs`

## Contratos afectados

- No se crea API publica nueva.
- Se mantiene `IRespuestaHistoricalDocumentExtractionService.RunBatchAsync`.
- Se agrega contrato interno `IRespuestaHistoricalDocumentProcessingAdapter`.
- Se extiende modelo interno `RespuestaHistoricalDocumentExtractionOptions` con `UsuarioId`.
- Se reutiliza `IDocumentProcessingService`.

## Flujo funcional

1. Contexto Historico selecciona documentos por `stableSourceId`.
2. La extraccion resuelve metadata funcional del documento.
3. El factory construye solicitud `stored-document` o `physical-path`.
4. El adapter invoca `IDocumentProcessingService.CreateJobAsync`.
5. El mapper normaliza estados hacia estados historicos existentes.
6. El servicio persiste estado y trazabilidad DocProc en `metadata_json`.
7. No se crean fragmentos para documentos no `ready`.

## Validaciones

- `id_respuesta_radicado`, `stableSourceId`, `operationId`, `defaultAlias` y `usuarioId` viajan hasta Document Processing.
- `processorType` no lo decide Contexto Historico.
- `low_quality` y estados pendientes de DocProc se mapean a `pending_ocr` porque el modelo historico no tiene estado `low_quality`.
- No se guardan rutas fisicas, connection strings ni contenido documental en logs o metadata diagnostica.

## Pruebas ejecutadas

- Focales .NET: 12/12 OK.
- E2E live: 2/2 OK con API local, JWT real, DB real y `id_respuesta_radicado=615`.
- OpenSpec validate: OK.

## Riesgos residuales

- Los jobs DocProc de la corrida live quedaron `queued`; el procesamiento final depende de workers OCR/Office asincronos.
- La persistencia de texto/fragmentos listos queda para prompts posteriores de la secuencia Contexto Historico.

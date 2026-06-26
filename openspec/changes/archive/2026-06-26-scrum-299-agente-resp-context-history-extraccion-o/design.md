## Context

- Jira issue key: SCRUM-299
- Jira summary: AGENTE-RESP-CONTEXT-HISTORY-EXTRACCION-OCR
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-299

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

Prompt 14 - OCR local extensible para documentos digitalizados de contexto historico ROL ESPERADO Actua como arquitecto senior .NET/C# especializado en procesamiento documental backend, OCR local headless, pipelines asincronos operativos, observabilidad de procesos batch, seguridad de archivos y pruebas E2E reales para componentes consumidos por agentes de IA. Tu trabajo es extender el servicio de extraccion documental historica existente con OCR real local, sin redisenar el flujo actual ni duplicar responsabilidades fuera del servicio IRespuestaHistoricalDocumentExtractionService . CONTEXTO El contexto historico de respuestas ya cuenta con: Servicio interno IRespuestaHistoricalDocumentExtractionService . API administrativa existente para extraccion documental en RespuestaHistoricalContextIndexacionController . Descubrimiento documental en ra_context_history_document_index . Persistencia de fragmentos en ra_context_history_document_fragment . Eventos operativos en ra_context_history_context_event . Estados documentales existentes: pending , ready , pending_ocr , unsupported , failed , skipped , skipped_duplicate . Validacion de calidad textual implementada en SCRUM-297. Regla obligatoria: no persistir fragmentos corruptos o ilegibles. Regla obligatoria: si un documento deja de ser ready , se deben limpiar fragmentos anteriores. E2E real existente con ID_RESPUESTA_RADICADO = 615 . Problema observado en produccion/pruebas reales: document_context_id=4
id_respuesta_radicado=615
gabinete=CORRESPO
id_documento=9706
texto extraido desde PDF ilegible / corrupto / glyphs no utilizables
estado esperado= pending_ocr La mayoria de documentos historicos pueden ser digitalizados o escaneados. El extractor actual puede detectar baja calidad textual y marcar pending_ocr , pero no existe un motor OCR real que permita reprocesar esos documentos y convertirlos en fragmentos utiles para el agente. OBJETIVO Implementar OCR real local para documentos digitalizados dentro del flujo existente de extraccion documental historica. Alcance esperado: Crear una abstraccion extensible para motores OCR. Implementar un proveedor local inicial basado en Tesseract OCR por CLI/headless. Integrar el OCR al flujo de IRespuestaHistoricalDocumentExtractionService . Permitir reprocesar documentos en estado pending_ocr . Persistir fragmentos solo cuando el texto OCR pase validacion de calidad. Registrar eventos, metricas, errores y artefactos operativos suficientes para soporte. Mantener la arquitectura abierta para proveedores externos futuros como Azure Document Intelligence, AWS Textract o Google Document AI sin cambiar el contrato principal. HERRAMIENTA LOCAL RECOMENDADA Usar Tesseract OCR como motor local inicial. Motivos: Es local y no requiere API externa. Es open source. Funciona headless por linea de comandos. Soporta idioma espanol mediante spa.traineddata . Permite salida txt , tsv , hocr o PDF buscable. La salida tsv o hocr permite calcular confianza OCR y calidad por pagina/bloque. Se integra bien con procesos .NET mediante ProcessStartInfo sin acoplar el dominio a una libreria comercial. OCRmyPDF puede quedar como adaptador opcional futuro para PDFs escaneados cuando se requiera generar PDF con capa de texto. No debe ser obligatorio en esta implementacion salvo aprobacion explicita. FUERA DE ALCANCE No contratar ni consumir APIs externas en esta primera implementacion. No implementar Azure/AWS/Google OCR todavia; solo dejar el contrato preparado. No instalar Tesseract desde el codigo. No modificar documentos originales del gabinete. No escribir artefactos OCR dentro del almacenamiento original del documento. No exponer paths fisicos, bytes, texto completo ni rutas temporales en respuestas administrativas. No persistir fragmentos cuando el texto OCR sea corrupto, vacio o de baja confianza. No hacer OCR masivo sin limites de rango, concurrencia y timeout. No hacer OCR sin trazabilidad operacional. No sustituir el servicio de extraccion documental existente por un pipeline paralelo. RESTRICCIONES CRITICAS Reutilizar IRespuestaHistoricalDocumentExtractionService como punto de integracion. No duplicar extraccion ni persistencia en controllers. Mantener permisos existentes de operacion: gcor.ctxhist.index.operar . Mantener compatibilidad con el flujo actual de extraer-documentos . El estado pending_ocr debe representar documento pendiente de OCR o OCR no concluyente. Si OCR falla por motor no instalado/configurado, registrar error operacional claro y no marcar ready . Si OCR produce texto ilegible, mantener pending_ocr con codigo especifico. Si OCR produce texto valido, persistir fragmentos usando el mismo mecanismo de hashes actual. Todo fragmento OCR debe tener stable_source_id , stable_source_hash , fragment_id , fragment_hash , sequence , metadata_json y created_at . La implementacion debe ser idempotente bajo force=true . No romper documentos ya ready . No limpiar fragmentos validos salvo cuando se reprocesa el mismo documento con force=true o cuando la calidad determine que ya no debe estar ready . ESTRUCTURA AFECTADA Revisar y modificar solo lo necesario en: DocuArchiCore/
  DocuArchi.Api/
    Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/
      RespuestaHistoricalContextIndexacionController.cs
    Infrastructure/HostedServices/
    Infrastructure/DependencyInjection/

  MiApp.Services/
    Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/
      DocumentExtraction/
      Indexacion/

  MiApp.Repository/
    Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/

  MiApp.Models/
    Models/GestionCorrespondencia/AgentContext/ContextoHistorico/

  MiApp.DTOs/
    DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/

  tests/
    TramiteDiasVencimiento.Tests/

  Tools/e2e-agent/ RUTA ESPERADA DE LOS NUEVOS SERVICIOS Crear los nuevos servicios bajo la misma frontera del componente: MiApp.Services/
  Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/
    DocumentExtraction/
      Ocr/
        IRespuestaHistoricalOcrEngine.cs
        RespuestaHistoricalOcrRequest.cs
        RespuestaHistoricalOcrResult.cs
        TesseractRespuestaHistoricalOcrEngine.cs
        RespuestaHistoricalOcrOptions.cs
        RespuestaHistoricalOcrQualityEvaluator.cs Si se requiere pipeline asincrono/worker, ubicarlo de forma explicita: DocuArchi.Api/
  Infrastructure/HostedServices/
    RespuestaHistoricalOcrWorkerHostedService.cs

MiApp.Services/
  Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/
    DocumentExtraction/
      Ocr/
        IRespuestaHistoricalOcrQueueService.cs
        RespuestaHistoricalOcrQueueService.cs No crear servicios OCR en carpetas genericas ni en controllers. CONFIGURACION OBLIGATORIA Agregar configuracion tipada para OCR local: {
  "RespuestaHistoricalContext": {
    "DocumentExtraction": {
      "Ocr": {
        "Enabled": false,
        "Provider": "TesseractLocal",
        "TesseractExecutablePath": "tesseract",
        "Languages": "spa+eng",
        "ArtifactsRootPath": "App_Data/AgentContext/ContextoHistorico/OcrArtifacts",
        "TimeoutSeconds": 120,
        "MaxConcurrentJobs": 1,
        "MinMeanConfidence": 60,
        "MinTextLength": 80,
        "KeepArtifactsOnSuccess": false,
        "KeepArtifactsOnFailure": true
      }
    }
  }
} Reglas: Enabled=false por defecto. No asumir que Tesseract esta instalado. Si TesseractExecutablePath no existe o falla, retornar error operacional controlado. ArtifactsRootPath debe ser una carpeta propia del componente, nunca el gabinete original. Todo path debe normalizarse y validarse para evitar path traversal. FLUJO OFICIAL El flujo debe quedar asi: Descubrir documentos desde el flujo existente. Intentar extraccion textual actual. Evaluar calidad textual. Si el texto es valido: Fragmentar. Persistir fragmentos. Marcar ready . Si el texto es ilegible, corrupto, vacio o requiere OCR: Marcar pending_ocr . No persistir fragmentos. Limpiar fragmentos anteriores si existen. Registrar evento con codigo operacional. Si OCR esta habilitado y el request incluye reproceso OCR: Ejecutar OCR local via IRespuestaHistoricalOcrEngine . Evaluar calidad del texto OCR. Si pasa calidad, persistir fragmentos y marcar ready . Si no pasa calidad, conservar pending_ocr . Si falla el motor, marcar failed o pending_ocr segun causa configurada, pero registrar codigo claro. OPERACIONES ADMINISTRATIVAS ESPERADAS Mantener compatibilidad con la API existente extraer-documentos . Agregar, si el diseno actual lo requiere, parametros de control: {
  "desdeIdRespuestaRadicado": 615,
  "hastaIdRespuestaRadicado": 615,
  "estados": ["pending_ocr"],
  "force": true,
  "includeOcr": true,
  "ocrProvider": "TesseractLocal"
} Si se agrega endpoint dedicado, debe ser administrativo y no reemplazar el existente: POST /api/.../contexto-historico/indexacion/reprocesar-pending-ocr Debe soportar: Rango de respuestas. Lista explicita de document_context_id . Limite maximo de documentos. dryRun . force . Operacion idempotente con operation_id . Resumen por estado final. OBSERVABILIDAD OBLIGATORIA Registrar eventos en ra_context_history_context_event o estructura equivalente ya existente para: Documento encolado para OCR. OCR iniciado. OCR exitoso. OCR sin texto util. OCR con baja confianza. OCR fallido por timeout. OCR fallido por ejecutable no encontrado. OCR fallido por extension no soportada. OCR fallido por archivo no disponible. OCR con artefacto generado. Codigos sugeridos: CTX_HIST_OCR_PENDING
CTX_HIST_OCR_STARTED
CTX_HIST_OCR_READY
CTX_HIST_OCR_LOW_CONFIDENCE
CTX_HIST_OCR_NO_TEXT
CTX_HIST_OCR_TIMEOUT
CTX_HIST_OCR_ENGINE_NOT_FOUND
CTX_HIST_OCR_UNSUPPORTED_EXTENSION
CTX_HIST_OCR_SOURCE_NOT_FOUND
CTX_HIST_OCR_ARTIFACT_FAILED
CTX_HIST_OCR_FAILED El reporte operativo debe incluir: Total documentos pending_ocr . Total encolados OCR. Total procesados OCR. Total ready posterior a OCR. Total aun pending_ocr . Total fallidos. Promedio de confianza OCR. Duracion total y por documento. Lista acotada de errores por codigo. No exponer texto completo OCR en logs ni respuestas. PRUEBAS OBLIGATORIAS Agregar pruebas unitarias para: Motor Tesseract no instalado/configurado. OCR deshabilitado por configuracion. OCR exitoso con texto valido. OCR con texto vacio. OCR con baja confianza. OCR timeout. Documento pending_ocr con fragmentos anteriores: debe limpiar fragmentos antes de reprocesar. Reproceso force=true idempotente: no duplicar fragmentos. No persistir fragmentos cuando OCR no pasa calidad. Persistir metadata_json con proveedor, idioma, confianza, pagina y duracion. Agregar pruebas de integracion cuando aplique: Registro de eventos OCR. Actualizacion de ra_context_history_document_index . Persistencia de fragmentos OCR. Conteo operativo de pendientes OCR. E2E REAL OBLIGATORIO Debe existir una prueba E2E real, no solo mocks. Escenario minimo: Seleccionar un documento real en estado pending_ocr . Ejecutar API administrativa con includeOcr=true . Validar que el proceso invoca el motor local cuando OCR esta habilitado. Validar estados finales: ready si OCR obtiene texto util. pending_ocr si OCR no obtiene texto util. error operacional claro si Tesseract no esta instalado. Validar que no quedan fragmentos corruptos. Validar que los fragmentos creados tienen hashes obligatorios. Validar reporte operativo de pendientes OCR. El E2E debe documentar: Comando exacto. Variables de entorno usadas. Precondiciones. SQL de validacion. Resultado esperado. Evidencia de tablas afectadas. SQL DE VALIDACION MINIMO El documento tecnico debe incluir SQL equivalente a: SELECT
  id,
  id_respuesta_radicado,
  source_type,
  id_documento,
  gabinete,
  extraction_status,
  extraction_error_code,
  extraction_error_message,
  last_attempt_at,
  fragment_count
FROM ra_context_history_document_index
WHERE extraction_status IN ('pending_ocr', 'ready', 'failed')
ORDER BY updated_at DESC, id DESC; SELECT
  f.id,
  f.document_context_id,
  d.id_respuesta_radicado,
  d.id_documento,
  d.gabinete,
  f.fragment_id,
  f.fragment_hash,
  f.sequence,
  LEFT(f.fragment_text, 500) AS fragment_preview,
  f.metadata_json
FROM ra_context_history_document_fragment f
JOIN ra_context_history_document_index d ON d.id = f.document_context_id
WHERE d.id_respuesta_radicado = 615
ORDER BY d.id, f.sequence; SELECT
  operation_id,
  event_type,
  event_status,
  id_respuesta_radicado,
  id_documento,
  gabinete,
  error_code,
  error_message,
  created_at
FROM ra_context_history_context_event
WHERE event_type LIKE '%ocr%'
ORDER BY created_at DESC; DOCUMENTACION TECNICA OBLIGATORIA Actualizar o crear documentacion tecnica del SCRUM bajo la ruta oficial correspondiente. Debe incluir: Objetivo del cambio. Arquitectura OCR. Contrato de IRespuestaHistoricalOcrEngine . Configuracion requerida. Instalacion operativa esperada de Tesseract fuera del codigo. Flujo con pending_ocr . Estados y codigos de error. Artefactos generados. Tablas afectadas. SQL de validacion. Pruebas unitarias. Prueba E2E real. Riesgos operativos. Plan de rollback. Extension futura a APIs externas. Actualizar tambien documentacion tecnica existente que toque codigo documentado en: Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/
Docs/GestionCorrespondencia/Respuestas/AgentContext/ContextoHistorico/
openspec/changes/
openspec/specs/ CRITERIOS DE ACEPTACION Existe contrato OCR extensible. Existe implementacion local Tesseract controlada por configuracion. El flujo actual de IRespuestaHistoricalDocumentExtractionService integra OCR sin duplicar logica. pending_ocr puede reprocesarse de forma controlada. Los fragmentos OCR se persisten solo cuando pasan calidad textual. No se indexan fragmentos corruptos. Existen eventos y resumen operativo OCR. El sistema funciona aunque Tesseract no este instalado, dejando error claro y sin romper la API. Hay pruebas unitarias y E2E real. La documentacion tecnica queda actualizada. ENTREGABLES Codigo del contrato OCR y proveedor Tesseract local. Configuracion tipada y registro DI. Integracion con IRespuestaHistoricalDocumentExtractionService . Operacion administrativa para reprocesar pending_ocr . Eventos y reporte operativo. Pruebas unitarias. E2E real documentado. Documentacion tecnica del SCRUM. SQL de validacion. Evidencia de ejecucion.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-299-agente-resp-context-history-extraccion-o.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: DocuArchiCore coordinator PR https://github.com/miguelurueta/DocuArchiCore/pull/390

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | n/a | Request/response OCR fields compile and preserve backward compatibility |
| 2 | MiApp.Models | implementation | repo_build | MiApp.DTOs | Internal extraction options/results expose OCR controls and counters |
| 3 | MiApp.Services | implementation | repo_build | MiApp.DTOs, MiApp.Models | OCR engine and document extraction integration compile; OCR unit tests pass |
| 4 | DocuArchi.Api | implementation | repo_build | MiApp.Services | OCR options and DI registrations compile |
| 5 | DocuArchiCore | final_integration | full_reconstruct | MiApp.DTOs, MiApp.Models, MiApp.Services, DocuArchi.Api | OpenSpec validation, focused tests, E2E evidence and documentation complete |

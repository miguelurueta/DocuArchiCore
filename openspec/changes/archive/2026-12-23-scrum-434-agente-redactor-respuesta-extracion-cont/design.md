## Context

SCRUM-434: AGENTE-REDACTOR-RESPUESTA-EXTRACION-CONTEXTO. Fuente íntegra preservada en Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/Core/SCRUM-434-adaptador-extraccion-contexto-solicitud/Contexto-SCRUM-434.md. Antecedentes: SCRUM-431 (contratos y autorización), SCRUM-432 (persistencia), SCRUM-433 (indexación/seguimiento).

<!-- code-readability-policy: v1 -->
<!-- documentation-local-policy: v1 -->
<!-- documentation-radiography-policy: v1 -->

## Normas y rutas confirmadas

- Aplicar openspec/context/OPSXJ_BACKEND_RULES.md y Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md. Las rutas provienen del issue y del código inventariado; no requieren otra selección del usuario.
- Aplicar Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08): métodos nuevos/modificados en español, Async, XML útil en interfaces, constructores y métodos públicos/privados, parámetros reales y retornos. Excepciones de compatibilidad justificadas por miembro; sin renombrado histórico general.
- Aplicar Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08), radiografia-v1, qualityPolicy, inventario/miembros reales, secuencia por API, detalles internos y recorrido textual, visor SVG/PNG y revisión semántica/visual vigente. Validación local, sin tareas nuevas en CI.
- Aplicar Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md (ERR-01..08). Esta entrega contribuye internamente al contrato; conserva frontera/HTTP actuales y prueba propagación de causas. La integración HTTP del adaptador pertenece a SCRUM-435; no inventar cumplimiento de ese recorrido.
- Incorporar AGENTS.md y enlaces a las tres normas explícitamente en Traspaso-Implementacion.md para Services y Api; no se heredan automáticamente.

## Decisiones

1. Añadir IStorageProcessingPreparedTextReadService/StorageProcessingPreparedTextReadService en Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud. Consume SQL ya implementado para OCR y Office, autentica la identidad documental por ACL actual y revalida disponibilidad/versiones/referencias. Solo consulta tablas; no referencia verificadores físicos, parsers, OCR, colas o resolutores de bytes.
2. Añadir ISolicitudDocumentalExtractionService/SolicitudDocumentalExtractionService en Service/GestionCorrespondencia/GestionSolicitud/AgentContext/DocumentExtraction. PrepararReferenciasDocumentoAsync transforma la observación común en una proyección validada sin texto. El indexador mantiene admisión durable y único commit CAS existente. LeerReferenciasPreparadasAsync usa el servicio de metadata/autorización existente, lee asociaciones vigentes y consulta resultados comunes sin invocar preparación/persistencia.
3. Compartir la derivación actual de identidad del contexto en InventarioContextoSolicitud, conservando sus bytes y el ámbito por actor. El adaptador no genera fragmentId ni sourceVersion/extractionRef.
4. Revalidar inventario/ACL/contextVersion/observaciones al terminar. Una carrera global rechaza la entrega; una referencia rota o versión discordante nunca recupera texto histórico como vigente. Contextos sin asociaciones mantienen estados explícitos y cero jobs nuevos.
5. Límites actuales de request (documentos, fragmentos, caracteres) y presupuesto servidor de 4000 tokens estimados mediante unidades de cuatro caracteres Unicode. No se afirma tokenización exacta de un modelo. Cortar sin dividir pares sustitutos, remover controles no imprimibles y conservar IDs/página/summary null. No crear fragmentos sintéticos.
6. Sin cambios de esquema: reutilizar ra_contex_solic_context_index, document_index, document_fragment, document_event y checkpoint existentes; texto autoritativo en tablas comunes OCR/Office. No ejecutar DDL. Si la inspección real revela una falta, preparar SQL y dejar su aplicación al usuario.
7. La API existente conserva respuesta y errores durante esta entrega. SCRUM-435 consumirá la lectura preparada; no crear una API administrativa ni otro controlador de producción para probar este ticket.

## Pruebas y evidencia

Inventario inicial: .tmp/scrum434-inspeccion-inicial.json y ejecución real de e2e:inventory --scope solicitud --format json. Distinguir pruebas con dobles, integración MySQL y frame .NET coordinado por HTTP real. Reutilizar fixtures/runners de 433 para OCR multipágina, Office y multiarchivo con resultados ya persistidos, sin DDL ni creación artificial de evidencia. Casos: dos solicitudes reutilizan la extracción, referencia ajena/rota, revisión o versión cambiada, permiso revocado, límites, Unicode, página null, summary null, ausencia/exclusión/pausa y cero extracción desde lectura. Conservar entradas/salidas y SQL antes/después nuevos, sanitizados.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Topology template: none

Final integration PR: DocuArchiCore

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Services | implementation | repo_build | none | CI y revisión aprobadas |
| 2 | DocuArchi.Api | consumer | repo_build | MiApp.Services | Services integrado con CI |
| 3 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Services, DocuArchi.Api | Reconstrucción inmutable y CI de todos los repos con código |

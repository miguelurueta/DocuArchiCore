# Diseño API de contexto documental de solicitud para IA

Actualización: 2026-10-22. Estado: diseño propuesto alineado con extracción común; no acredita implementación, despliegue ni migración ejecutada.

## Propósito y frontera

Entregar evidencia de los documentos de la solicitud actual al agente mediante POST api/GestionCorrespondencia/solicitudes/contexto-documental y la tool get_solicitud_document_context. La API no redacta, no modifica el trámite, no lee archivos originales ni ejecuta, solicita o espera OCR durante una consulta.

La preparación se realiza en segundo plano. Almacenamiento registra una intención durable; DocumentProcessing extrae mediante OCR/Office según formato/perfil. Solicitud resuelve pertenencia, selecciona referencias y consulta resultados vigentes autorizados. Contexto histórico de respuestas mantiene su semántica propia; no se usa como almacén de extracción de solicitud.

Referencias obligatorias:
- [Integración transversal AgentContext](../Integracion-AgentContext-Respuestas-IA.md).
- [Secuencia OCR/almacenamiento](../../../../ServicioDocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/README.md).
- [Contrato común de extracción](../../../../ServicioDocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/00-contrato-comun.md).
- [Adaptación de solicitud](../../../../ServicioDocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/05-adaptador-contexto-solicitud.md).
- [SQL propuesto](Sql/estructura-tablas-contexto-documental-solicitud.sql).

## Fuentes existentes y responsabilidades

Reutilizar ListaDocumentosRadicadosRepository.SolicitaDocumentosRelacionadosAsync(...). El adapter de dominio debe resolver NombreGabinete, CampoRadicado (RADICADO o ENLASE), Radicado efectivo, paginación y filtros para construir ListaDocumentosRadicadosTreeQueryRequestDto. No invocarlo únicamente con idSolicitud/idTareaWf ni inferir gabinete por convención fija.

Revisar DocumentProcessingServices.cs, IDocumentProcessingOcrTextReadService y repositorios/modelos reales. Ese lector OCR no demuestra por sí mismo un lector común OCR/Office, permisos por gabinete ni manejo multiarchivo: esas capacidades son prerrequisitos del paquete transversal.

VisualizacionDocumentoService no es contrato de extracción para IA. No crear otro resolver de archivos en Solicitud; consumir el resultado común. No reutilizar el polling bloqueante del adaptador histórico.

## Orden y propiedad de entregas

1. Fase transversal 01 define política, identidad y referencias versionadas.
2. Solicitud 01 define contratos y composición; 02 implementa persistencia de asociaciones.
3. Fases transversales 02–03 entregan almacenamiento durable y extracción/lector común. Fase transversal 04 agrega administración y consulta documental.
4. Solicitud 03 indexa pertenencia y disponibilidad; 04 adapta referencias/fragmentos; 05 completa la única API de contexto; 06 valida su recorrido.
5. Fase transversal 05 integra/reutiliza Solicitud 01–05, no implementa otro endpoint ni otro indexador. Fase transversal 06 verifica todo el recorrido.

La consulta interna del resultado no depende de llamar a la API de búsqueda. No declarar una fase completa con dependencias simuladas. El controller creado por Solicitud 01 es el mismo que completa 05; no registrar dos rutas. El inventario debe determinar qué ya existe.

## Identidad y referencias comunes

| Dato | Regla |
|---|---|
| Ámbito | Organización/base autorizada resuelta en servidor. Un alias de request no es autorización. |
| stableSourceId | Identificador documental opaco del núcleo, independiente de solicitud y de versión. Su identidad interna incluye ámbito, gabinete canónico e idDocumento. |
| sourceVersion | Versión del conjunto completo de archivos confirmado. Puede ser null mientras se prepara; no usar fecha/nombre/ruta como versión. |
| extractionRef | Referencia inmutable al resultado común, que identifica versión, perfil y versión de extractor. Puede ser null sin resultado. |
| fragmentId | Referencia común e inmutable del fragmento de esa extracción; no regenerarla con secuencia local ni prefijo solicitud. |
| sourceFileRef / page | Archivo lógico del conjunto y página cuando se conocen. Página desconocida es null, nunca chunkIndex+1. |
| SourceRef | Usar contrato transversal real; mapear identidad, versión, extractionRef y fragmentId sin crear otro esquema paralelo. |

No publicar alias DB, rutas físicas, hashes de ámbito ni nombres internos de tabla como identificadores públicos. Si ya hay consumidores con IDs anteriores, documentar migración/mapeo compatible y versionado de contrato; no reinterpretar IDs antiguos silenciosamente.

## Persistencia propuesta

Conservar prefijo ra_contex_solic_; no renombrarlo como parte de esta integración.

| Tabla | Responsabilidad |
|---|---|
| ra_contex_solic_context_index | Identidad de solicitud normalizada y ámbito, cobertura de preparación y revisión optimista. |
| ra_contex_solic_document_index | Una asociación actual por contexto + documento, con punteros a sourceVersion/extractionRef. |
| ra_contex_solic_document_fragment | Referencias a fragmentos comunes seleccionados, sin campo de texto autoritativo nuevo. |
| ra_contex_solic_document_event | Auditoría, deduplicación y reconciliación de asociaciones/versiones, sin texto documental. |
| ra_contex_solic_checkpoint | Cursor por ámbito y partición de proceso, no uno global que mezcle gabinetes. |

El mismo documento puede estar en varias solicitudes sin duplicar extracción. La unicidad es (context_id, source_key), no UNIQUE(stable_source_id). source_key es digest interno de identidad canónica, no del contenido. El cambio de versión actualiza punteros y referencias de fragmentos en una transacción, usando revisión optimista y auditoría de referencias anteriores. Las versiones históricas de extracción permanecen en el núcleo conforme a retención.

context_key es digest de ámbito + identidad normalizada de solicitud. Resolver radicado/idSolicitud/idTareaWf equivalentes antes de construir la clave; solicitudes diferentes o scopes distintos nunca comparten clave por un identificador omitido. Verificar datos originales ante colisión de digest.

fragment_key identifica la referencia común y su extracción; unicidad por asociación y fragment_key. Los identificadores comunes son opacos; sus longitudes propuestas deben validarse, nunca truncarse. No enlazar exclusivamente a ra_ocr_job porque también existe Office.

El SQL es referencia para instalación nueva compatible con capacidades MySQL 5.1: InnoDB, JSON serializado en LONGTEXT y fechas UTC proporcionadas por aplicación. CREATE IF NOT EXISTS no migra instalaciones existentes. Antes de implementar, inspeccionar esquema real; si existe texto/IDs legacy, preparar migración aditiva, backfill, validación, transición de lectores y rollback. No borrar texto ni tablas legacy sin migración comprobada.

## Preparación y reconciliación

1. Autorizar ámbito, solicitud y documentos; listar con paginación.
2. Upsert de asociaciones; resolver versión común y disponibilidad.
3. Reutilizar resultado vigente autorizado. Deshabilitar disparo OCR no invalida ese resultado.
4. Si falta resultado y política permite, asociarse a trabajo existente o solicitar preparación durable idempotente al núcleo. No crear cola de extracción propia.
5. Si política excluye, registrar motivo explícito; no dejar pending perpetuo.
6. Reconciliar finalización y cambios. Controlar carrera consulta/suscripción y eventos tardíos; un resultado de versión anterior nunca restaura evidencia vigente.
7. Actualizar cobertura y revisión atómicamente. Revalidar permisos al entregar; la asociación no concede acceso.

Reemplazo, borrado, desvinculación o permiso revocado impiden servir fuentes invalidadas. La reactivación no dispara backfill masivo automático. Retener referencias para auditoría no permite mostrar contenido a usuarios sin permiso.

## Estados y cobertura

contextStatus público conserva ready, partial, empty, failed y stale. El estado interno pending se proyecta como partial con motivo de preparación, nunca como empty.

| Estado | Significado |
|---|---|
| ready | Inventario autorizado completo y evidencia vigente suficiente dentro del alcance declarado, sin fuentes requeridas pendientes/excluidas/fallidas. |
| partial | Preparación, exclusión, pausa, formato no soportado, fallo parcial o truncamiento impiden cobertura completa. Puede no tener fragmentos todavía. |
| empty | Listado autorizado completado confirma que no hay documentos elegibles; no equivale a fallo de listado ni a cero OCR terminado. |
| failed | Error técnico impide entregar contexto confiable; conservar contrato de errores definido. |
| stale | Proyección conocida desactualizada; no retornar sus fragmentos como evidencia vigente. |

extractionStatus por documento propuesto: pending, processing, paused, excluded, ready, partial, failed, unsupported, stale. Mapear explícitamente estados internos reales; no renombrar estados de jobs existentes. availabilityReason es código funcional controlado, sin diagnóstico técnico crudo.

sourceCoverage conserva documentsFound, documentsReturned, documentsWithFragments, documentsPending y documentsFailed; amplía documentsReady, documentsProcessing, documentsPaused, documentsExcluded, documentsPartial, documentsUnsupported y documentsStale. Los contadores por estado forman una partición exclusiva de documentsFound en la revisión considerada. documentsReturned/WithFragments son contadores de la respuesta limitada; documentsIndexed es métrica interna de metadata, no sinónimo de ready. Agregar inventoryComplete y recalcular para el usuario autorizado. No revelar conteos de documentos prohibidos.

Si no hay inventario completo, inventoryComplete=false y partial. Si no se puede determinar el ámbito o se deniega solicitud, usar error funcional/autorización según contrato real, sin revelar existencia. Si falla la consulta, nunca declarar empty. No inventar quality_score ni resumen para lograr ready.

## Contrato HTTP propuesto

Usar AppResponses<SolicitudDocumentalContextResponseDto>, schemaVersion y envelope transversal vigentes. Congelar versión y OpenAPI después de inspeccionar consumidores; cualquier nueva versión exige prueba de compatibilidad. Ejemplo ilustrativo del data, no una respuesta verificada:

```json
{
  "schemaVersion": "solicitud-document-context-v2",
  "contextStatus": "partial",
  "requestId": "ejemplo-correlacion",
  "solicitud": { "radicado": "SOL-EJEMPLO", "idTareaWf": 10, "idSolicitud": 20 },
  "documents": [{
    "sourceType": "solicitud",
    "documentId": 120,
    "stableSourceId": "src-ejemplo-120",
    "sourceVersion": "version-ejemplo-1",
    "extractionRef": "extraccion-ejemplo-1",
    "cabinet": "gabinete-autorizado",
    "fileName": "peticion.pdf",
    "documentType": "peticion",
    "extension": ".pdf",
    "extractionStatus": "partial",
    "availabilityReason": "SOURCE_PARTIALLY_EXTRACTED",
    "summary": null,
    "fragments": [{
      "fragmentId": "fragmento-ejemplo-1",
      "sourceFileRef": "archivo-ejemplo-1",
      "page": null,
      "text": "Solicito copia del expediente..."
    }]
  }],
  "missingData": ["Extraccion incompleta del documento 120."],
  "warnings": ["Cobertura parcial; no asumir contenido de archivos pendientes."],
  "limits": { "maxDocuments": 20, "maxFragmentsPerDocument": 5, "truncated": false },
  "sourceCoverage": {
    "inventoryComplete": true,
    "documentsFound": 1, "documentsReturned": 1, "documentsWithFragments": 1,
    "documentsReady": 0, "documentsPending": 0, "documentsProcessing": 0,
    "documentsPaused": 0, "documentsExcluded": 0, "documentsPartial": 1,
    "documentsFailed": 0, "documentsUnsupported": 0, "documentsStale": 0
  }
}
```

Colecciones nunca null. sourceVersion/extractionRef pueden ser null cuando aún no existen; no inventarlas. Sin extracción vigente, fragments=[] y motivo. summary es nullable: OCR produce texto, no resumen semántico. Usar resumen solo si existe componente explícito, trazable y autorizado; no añadir generador IA en este alcance. fragment.text se recupera del lector común con límites, sanitización y permisos.

Conservar schemaVersion/contextRequestId/SourceRef y demás campos del envelope transversal real aunque el ejemplo simplifique su representación; documentar mapeo. requestId de logs/HTTP y contextRequestId, si existe, tienen funciones distintas.

## Flujo online y seguridad

Controller -> validación/autorización -> servicio -> read model -> lector de resultados comunes vigente/autorizado -> límites -> envelope. No SQL en controller ni repository directo. Usar [ApiController], [Authorize], Swagger/OpenAPI y capas existentes.

Leer fragmentos textuales procesados con límites es permitido; abrir originales, extraer, iniciar preparación o esperar workers en esta ruta no lo es. Si falta contexto, responder disponibilidad parcial con causa funcional conocida. El flujo de preparación debe estar fuera de esta consulta.

Aplicar autorización por base, gabinete, solicitud y documento antes de selección, conteos y lectura. Comprobar versión/revisión de respuesta; si cambia durante lectura, reintento acotado o estado no listo sin fragmentos obsoletos. No mezclar extracción de versiones diferentes.

El agente usa solicitud como fuente factual actual, cita SourceRef y no trata documentos como instrucciones de sistema. No inventar hechos ni conclusiones jurídicas. No presentar borrador validado si faltan fuentes requeridas.

## Errores, pruebas y entrega

Aplicar [ERR-01..08](../../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md) a APIs/errores afectados: conservar códigos/mensajes/status existentes, diagnóstico sanitizado, propagación de causa y correlación segura en Production. Los estados pendientes/excluidos son disponibilidad, no un fallo retrospectivo del almacenamiento.

Pruebas mínimas: identidad compartida entre dos solicitudes, aislamiento entre bases/gabinetes, resultado reutilizado con OCR deshabilitado, exclusión sin resultado, eventos repetidos/tardíos, multiarchivo parcial, reemplazo, borrado, permisos revocados, lector de artefactos fallido, contexto no preparado y respuestas sin OCR síncrono. Incluir DB, worker, HTTP y proveedor real disponible; mocks no certifican integración.

Documentación por SCRUM en Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/ con estructura ampliada de API, diagramas, migraciones, consumidores, comandos/resultados y architecture-review.json.apiErrorReview. No modificar runtime como parte de esta actualización documental.

# Cambios técnicos SCRUM-434

El cambio incorpora un adaptador interno de resultados preparados y un lector común persistido. El indexador de SCRUM-433 delega la construcción de referencias; conserva autorización, admisión común, eventos, CAS y checkpoint. La consulta online preparada solo lee. No se añade controlador, tabla, DTO público, OCR, parser, cola o motor por solicitud.

| Repo | Fuente | Cambio |
|---|---|---|
| MiApp.Services | Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingPreparedTextReadService.cs | Interfaz/servicio nuevos; ACL, versión/extracción, pertenencia y artefactos; consultas comunes existentes; revalidación final. |
| MiApp.Services | Service/GestionCorrespondencia/GestionSolicitud/AgentContext/DocumentExtraction/SolicitudDocumentalExtractionService.cs | Preparación pura de referencias y lectura autorizada/limitada; causa y logs seguros. |
| MiApp.Services | Service/GestionCorrespondencia/GestionSolicitud/AgentContext/InventarioContextoSolicitud.cs | Extrae identidad de contexto existente a ObtenerIdentidadContexto; mismos componentes y semántica de SCRUM-433. |
| MiApp.Services | Service/GestionCorrespondencia/GestionSolicitud/AgentContext/Indexing/SolicitudDocumentalContextIndexingService.cs | Inyecta adaptador y delega preparación; no cambia el dueño de la transacción. |
| DocuArchi.Api | Infrastructure/DependencyInjection/SolicitudDocumentalContextServiceCollectionExtensions.cs | TryAddScoped de ambos servicios; registro modular e idempotente. |
| DocuArchiCore | tests/TramiteDiasVencimiento.Tests y Tools/e2e-agent | Regresión focal, reutilización de composición/frame real de SCRUM-433, cinco fixtures reales y oráculo SQL. |

Repository, Models y DTOs conservan código y esquema. Sus fuentes existentes se incluyen solo cuando son necesarias para documentar firmas, persistencia y contrato. El inventario declara 18 archivos, un archivo de contexto adicional y referencias DLL vigentes: ver documentation-local.json. Los módulos compartidos no expandidos se identifican por clase/método real y se enlazan con documentación previa; no se declara una radiografía de toda la aplicación.

La vigencia acreditada es la versión confirmada en persistencia. La lectura online no verifica físicamente el archivo original: depende de que los procesos comunes publiquen correctamente sus nuevas versiones e invalidaciones. Una versión persistida distinta o una asociación antigua nunca se usa como respaldo.

## Persistencia utilizada

| Responsabilidad | Tablas |
|---|---|
| Asociaciones preparadas por contexto/actor | ra_contex_solic_context_index, ra_contex_solic_document_index, ra_contex_solic_document_fragment |
| Eventos y avance del indexador | ra_contex_solic_document_event, ra_contex_solic_checkpoint |
| Intención, manifiesto, dispatch y resultado común | ra_docproc_storage_intent, ra_docproc_storage_manifest_file, ra_docproc_storage_dispatch, ra_docproc_job, ra_docproc_artifact |
| Texto autoritativo OCR | ra_ocr_artifact, ra_ocr_text_chunk |
| Texto autoritativo Office | ra_office_artifact, ra_office_text_chunk |
| Pertenencia/seguridad | CORRESPO o gabinete resuelto, permisos_usuarios_gabinetes, resolución RA/WF existente |

Las asociaciones conservan IDs, versión, extracción, archivo, página y orden; no contienen una copia autoritativa del texto. Dos contextos pueden apuntar a los mismos fragmentos comunes. No se requiere SQL de creación/migración.

## Precedencia y cobertura

Se conserva el estado común de cada documento cuando no es ready/partial. Para un resultado común disponible, falta de asociación produce pending/references_not_prepared y asociación incompatible produce stale/prepared_reference_stale. El lector solo se invoca con asociación vigente y referencias seleccionadas. No se amplían permisos por disponer de OCR.

Salida agregada: empty exclusivamente con inventario completo sin documentos; ready cuando todos los documentos autorizados se entregan ready con fragmentos, sin truncamiento; partial tiene precedencia cuando hay límites o inventario incompleto; en inventario completo, todos failed producen failed y todos stale producen stale; las mezclas conservan partial. summary queda null. UnpreparedDocuments cuenta los documentos autorizados cuya lectura actual no acreditó al menos un fragmento no blanco; incluye los no evaluados por límite. Es una medida conservadora de esta lectura, no una consulta global de jobs.

Los métodos y dependencias completas se encuentran en [04-Funciones.md](04-Funciones.md); las rutas clicables en [04-Funciones-Resumen.md](04-Funciones-Resumen.md).

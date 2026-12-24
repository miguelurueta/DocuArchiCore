# Cambios técnicos

| Repo | Ruta relativa | Responsabilidad del cambio |
|---|---|---|
| MiApp.DTOs | DTOs/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextRequestDto.cs | Flags incluirFragmentos/incluirResumen/incluirUrlsTemporales con valores predeterminados visibles en OpenAPI. |
| MiApp.DTOs | DTOs/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextResponseDto.cs | Versión propia y nueve contadores exclusivos del inventario autorizado. |
| MiApp.DTOs | DTOs/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentFragmentDto.cs | sourceFileRef del manifiesto común acreditado, sin ruta física. |
| MiApp.Services | Service/GestionCorrespondencia/GestionSolicitud/AgentContext/ConsultaContextoPreparadoSolicitudService.cs | Interfaz y orquestador nuevos, cancelación, envelope y traducción segura de causas. |
| MiApp.Services | Service/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextService.cs | Rechazo contractual de URLs temporales; preserva precedencia y autorización. |
| MiApp.Services | Service/GestionCorrespondencia/GestionSolicitud/AgentContext/DocumentExtraction/SolicitudDocumentalExtractionService.cs | Flags, cobertura independiente de selección, sourceFileRef, correlación con punto, causa disponible y logging con códigos cerrados. |
| MiApp.Services | Service/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextErrorResponseFactory.cs | Conflictos preparados a409, etapa/operación reales, causa de resultado sin excepción y fallos secundarios. |
| DocuArchi.Api | Controllers/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextController.cs | Misma acción/ruta; inyección del orquestador preparado. |
| DocuArchi.Api | Infrastructure/DependencyInjection/SolicitudDocumentalContextServiceCollectionExtensions.cs | TryAddScoped modular del orquestador. |

La composición es Controller → ConsultaContextoPreparadoSolicitudService → SolicitudDocumentalExtractionService → SolicitudDocumentalContextService e índices/lector común. El indexador de fondo conserva su propio recorrido y el dueño del CAS; no se llama desde HTTP. Las funciones reales, interfaces, parámetros y rutas están en [inventario](04-Funciones.md) y [resumen](04-Funciones-Resumen.md).

El alcance documental incluye 19 archivos productivos explícitos de cuatro repos y contexto/referencias indicados en documentation-local.json. Incluye colaboradores preexistentes para contrastar la cadena; no significa que todos hayan sido modificados. Los módulos comunes fuera del inventario se identifican por clase/método en el flujo TXT y la documentación previa.

## Tablas y filtros

| Capa | Tablas / filtros reales |
|---|---|
| Resolución adicional | ra_respuesta_radicado: solo ID_RESPUESTA_RADICADO,RADICADO,ID_REMIT_DEST_INT,ID_AREA; consulta por ID cuando existe, o por radicado; verifica responsable/área/empresa. |
| Radicación | ra_rad_estados_modulo_radicacion JOIN tipo_doc_entrante; consecutivo_radicado y radicador acreditado, tipo opcional. |
| Workflow | estados_tarea_workflow + DAT_ADIC_TAR de la ruta validada + actividades/configuración; tarea, radicado, actividad, asignación directa y estados operativos. |
| Documentos / ACL | Gabinete acreditado (CORRESPO en E2E), ENLASE exacto; permisos_usuarios_gabinetes y autorización por documento antes/después. |
| Referencias preparadas | ra_contex_solic_context_index, ra_contex_solic_document_index, ra_contex_solic_document_fragment por scope/contexto/actor. Lectura de revisión vigente. |
| Resultados comunes | ra_docproc_storage_intent, ra_docproc_storage_manifest_file, ra_docproc_storage_dispatch, ra_docproc_job y artefactos comunes por identidad/intención/archivo. |
| Texto | ra_ocr_text_chunk JOIN ra_ocr_artifact; ra_office_text_chunk JOIN ra_office_artifact. Referencias exactas; no búsqueda libre de otro documento. |

No se consumen ID_RUTA_WF,ID_TAREA_WF,GABINETE,ID_IMAGEN históricos de ra_respuesta_radicado. IdRespuestaRadicado sigue siendo opcional. No hay nuevas tablas/migraciones ni modificación de Dapper.

Las asociaciones guardan procedencia y versión, no otra copia autoritativa del texto. Una asociación ausente produce pending cuando el resultado común está disponible; una incompatible produce stale. Los demás estados comunes se conservan. Se verifica la versión persistida; no se abre el archivo original para verificar cambios físicos online.

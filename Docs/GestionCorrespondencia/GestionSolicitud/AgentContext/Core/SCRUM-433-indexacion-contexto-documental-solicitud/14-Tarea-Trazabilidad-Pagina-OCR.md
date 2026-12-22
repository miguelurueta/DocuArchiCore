# Tarea 9.13 — Conservar la página real de origen del OCR

Estado: **implementada y verificada; E2E multipágina completo hasta el índice aprobado**. Resultados y límites en [15-Resultado-Correccion-Pagina-OCR.md](15-Resultado-Correccion-Pagina-OCR.md). No se aplicó DDL ni se rellenaron páginas históricas.

## Hallazgo y alcance

En el E2E real de CORRESPO/10077, job OCR 131, `page_number` quedó null. La referencia persistida del índice conservó `PageNumber: null`. En la versión anterior, `OcrTextChunkService.BuildChunks` dividía el texto por caracteres sin asignar esa propiedad; el repositorio la inserta únicamente cuando el modelo la informa. El [E2E anterior](13-Resultado-E2E-Completo-Datos-Existentes.md) validó disponibilidad, texto, versiones y referencias; no acreditó ubicación por página.

El alcance incluye el productor OCR compartido y su propagación hasta el índice. El indexador no debe ejecutar OCR, abrir originales para calcular páginas, duplicar texto ni deducir la página. No se requiere por defecto una tabla, columna o API nueva: `page_number` ya existe y es nullable.

## Rutas reales a revisar

Rutas relativas al coordinador; son puntos de revisión, no una orden de modificar todos los archivos.

| Repo | Ruta | Responsabilidad |
|---|---|---|
| MiApp.Services | `Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/Ocr/TesseractRespuestaHistoricalOcrEngine.cs` | Conservar procedencia de página desde el proveedor y revisar las rutas PDF/imagen afectadas. |
| MiApp.Services | `Service/DocumentProcessing/Core/DocumentProcessingOcrJobProcessor.cs` | Transportar texto y procedencia al almacenamiento/fragmentación. |
| MiApp.Services | `Service/DocumentProcessing/Ocr/Artifacts/OcrArtifactServices.cs` | `OcrTextChunkService.ChunkAsync`, `CrearFragmentosPorPaginaAsync` y `ConstruirFragmentosTexto`: fragmentación por página acreditada, offsets y solapamiento. |
| MiApp.Models | `Models/DocumentProcessing/Ocr/OcrPersistenceModels.cs` | Modelo existente `OcrTextChunk.PageNumber`; ampliar contratos internos solo si resulta necesario tras revisar consumidores. |
| MiApp.Repository | `Repositorio/DocumentProcessing/Ocr/Configuration/OcrConfigurationRepository.cs` | `OcrTextChunkRepository.CreateManyAsync` y lecturas de página; comprobar persistencia real. |
| MiApp.Repository | `Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingTextQueryRepository.cs` | Conservar página y referencia común sin fabricar metadata. |
| MiApp.Services | `Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/DisponibilidadPersistidaProcesamientoService.cs` | Propagar la página publicada a `ReferenciaFragmentoComun.Pagina`. |
| MiApp.Services | `Service/GestionCorrespondencia/GestionSolicitud/AgentContext/Indexing/SolicitudDocumentalContextIndexingService.cs` | Proyectar la página del núcleo a la referencia del índice. |
| MiApp.Repository | `Repositorio/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextIndexRepository.cs` | Comprobar la página almacenada en `ra_contex_solic_document_fragment`. |

Revisar la representación del resultado del engine y sus consumidores antes de decidir si cambian Models/DTOs; los cambios de impacto multi-repo se actualizarán al determinar el diseño concreto.

## Criterios de aceptación

1. La página física conocida empieza en uno y procede de evidencia del productor. No usar un valor 1 predeterminado ni `chunk_index + 1`.
2. Cuando exista un mapa fiable, cada chunk pertenece a una sola página. Varios chunks de la misma página conservan su número; el solapamiento no mezcla páginas.
3. Las páginas vacías no generan texto ficticio ni desplazan la numeración de las siguientes.
4. Se conserva la semántica documentada de texto, `char_start`, `char_end`, orden e identidad de referencias. Documentar cualquier cambio de segmentación y evaluar versión de extractor/resultado antes de reprocesar; no afirmar hashes inmutables si cambió el contenido del chunk.
5. La página realmente desconocida sigue siendo null, incluidos formatos sin paginación acreditable y resultados históricos sin procedencia. No convertir una fila de hoja de cálculo o el parámetro HTTP `page` en página física.
6. La tabla OCR, la lectura común y la referencia asociada al índice conservan el mismo número conocido. Ninguna capa reconstruye una página supuesta.
7. No modificar históricos con un UPDATE que rellene páginas por aproximación. Si se requiere reprocesar, usar el mecanismo común existente respetando identidad, versiones, auditoría y permisos.

## Pruebas y evidencia exigidas

| Tipo | Casos y comprobaciones |
|---|---|
| Unidad/aceptación | Una página acreditada; varias páginas; vacía intermedia; varios chunks por página; solapamiento; procedencia ausente; formatos sin página acreditable. |
| Regresión | Texto/offsets/orden, versiones/referencias, lecturas y serialización compatibles; no confundir paginación HTTP con página física. Conservar autorización, cancelación e idempotencia. |
| E2E real | Extender los runners existentes y usar documentos reales autorizados. Para el caso de una página acreditar el número desde el productor; para varias páginas acreditar el mapa real, sin sustituirlo por un supuesto. |
| Persistencia | Capturar entrada, salida, consulta y filas reales de `ra_ocr_text_chunk.page_number` y `ra_contex_solic_document_fragment.page_number`, comparadas con la respuesta del lector común. Conservar tablas antes/después y comandos. |

El E2E actual de una página no prueba por sí solo el caso multipágina. Si faltan datos reales aptos para otro caso, registrar el caso pendiente y el motivo; no presentarlo como ejecutado. Los resultados previos se conservan como antecedente, no como PASS de esta tarea.

## Reglas del traspaso y cierre

Aplicar explícitamente `AGENTS.md`, `Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md` (LEG-01..08), `Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md` (DOC-01..08/radiografia-v1) y `Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md` (ERR-01..08 según aplicabilidad) en cada traspaso a hermanos: esas instrucciones no se heredan automáticamente. Métodos C# nuevos/modificados con nombres descriptivos en español y XML útil; justificar excepciones por compatibilidad, sin renombrado histórico general.

Revisar consumidores y contratos antes de cambiarlos; si cambia contrato/errores HTTP, aportar las pruebas serializadas, causa, sanitización, correlación, Production y compatibilidad aplicables. Actualizar funciones, diagramas/flujo textual, pruebas y evidencias de esta carpeta; CI remota en cada repo con código y reconstrucción inmutable antes de merge/cierre, sin nuevos workflows o tareas documentales de CI. Si se necesitara SQL, prepararlo para aplicación del usuario, sin ejecutarlo.


Actualización de cierre local de tarea9.13: [resultado completo del E2E multipágina](19-Resultado-E2E-Multipagina-Hasta-Indice.md). Se conserva lo no ejecutado de otros asuntos del SCRUM.

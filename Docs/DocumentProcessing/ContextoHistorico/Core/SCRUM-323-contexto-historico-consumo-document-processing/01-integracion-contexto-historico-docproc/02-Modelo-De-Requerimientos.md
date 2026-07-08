# Modelo De Requerimientos

## Objetivo funcional

Centralizar el procesamiento documental de Contexto Historico en `IDocumentProcessingService`, evitando llamadas nuevas directas a OCR/Office y preservando la compatibilidad de indexacion historica.

## Actores

| Actor | Responsabilidad |
|---|---|
| Operador backend/API | Ejecuta extraccion documental desde endpoint existente de indexacion historica. |
| Contexto Historico | Selecciona documentos y conserva `stableSourceId`. |
| Document Processing | Resuelve fuente, selecciona procesador y crea jobs. |
| OCR/Office internos | Procesan documentos como motores internos de Document Processing. |

## Precondiciones

- Usuario autenticado con claim `usuarioid`.
- Alias DB disponible por claim `defaulalias`.
- Permiso tecnico `gcor.ctxhist.index.operar`.
- Documento existe en `ra_context_history_document_index`.
- `id_respuesta_radicado` real con documentos indexados.

## Postcondiciones

- Existe job en `ra_docproc_job` por cada documento procesado.
- Contexto Historico conserva trazabilidad DocProc en `metadata_json.document_processing`.
- Documentos no `ready` no tienen fragmentos nuevos.

## Reglas de negocio

- No se suben nuevamente documentos almacenados.
- Contexto Historico no decide `processorType`.
- El estado historico publicado debe pertenecer al conjunto existente.
- `low_quality` se conserva como `original_status` y se presenta como `pending_ocr`.
- No se indexa texto corrupto.

## Casos de uso

| Caso | Descripcion | Resultado esperado |
|---|---|---|
| CU-01 | Procesar documento de gabinete | `source=stored-document`, job DocProc y metadata de trazabilidad. |
| CU-02 | Procesar ruta interna segura | `source=physical-path`, sin exponer ruta por API publica. |
| CU-03 | Documento pendiente/low_quality | Estado historico `pending_ocr`, sin fragmentos falsos. |
| CU-04 | Documento no soportado | Estado `unsupported`, error preservado. |

## Flujo principal

1. Endpoint existente recibe solicitud de extraccion.
2. Admin service selecciona documentos reales.
3. Agrega `UsuarioId` al contrato interno de opciones.
4. Extraction service resuelve documento.
5. Factory genera request DocProc.
6. Adapter crea job DocProc y consulta estado.
7. Mapper normaliza estado.
8. Extraction service persiste resultado.

## Flujos alternos

| Flujo | Condicion | Resultado |
|---|---|---|
| A1 | Adapter no registrado | Se conserva compatibilidad con flujo legado. |
| A2 | Document Processing falla | Estado historico `failed`, error sanitizado. |
| A3 | Documento no soportado | Estado `unsupported`, sin fragmentos. |
| A4 | DocProc queda `queued` | Estado `pending_ocr`, trazabilidad para worker posterior. |

## Validaciones

- `OperationId` requerido.
- `StableSourceId` requerido.
- `IdRespuestaRadicado` mayor que cero.
- `UsuarioId` mayor que cero para `stored-document`.
- `Gabinete` e `IdDocumento` requeridos para `stored-document`.
- `SafePhysicalPath` requerido para `physical-path`.

## Restricciones

- No crear OCR/Office paralelo.
- No crear API publica nueva.
- No crear repository nuevo.
- No crear DDL ni migracion.
- No exponer rutas fisicas.
- No guardar texto documental en metadata.

## Criterios de aceptacion

- Contexto Historico consume `IDocumentProcessingService`.
- Hay adapter/factory/mapper separados.
- DI resuelve componentes nuevos.
- E2E live usa datos reales.
- Documentacion queda en `Docs/DocumentProcessing/ContextoHistorico/Core/SCRUM-323-contexto-historico-consumo-document-processing/`.

## Dependencias

- `IDocumentProcessingService`.
- Resolvers existentes `stored-document` y `physical-path`.
- Tablas `ra_docproc_*`.
- Tabla `ra_context_history_document_index`.

## Fuera de alcance

- Finalizar worker OCR/Office.
- Reconstruir fragmentos desde artefactos DocProc.
- Crear endpoints nuevos para frontend.
- Cambiar permisos o claims.

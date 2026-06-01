# SCRUM-234 Catalogo de Codigos de Error Almacenamiento

## Objetivo

Catalogo oficial de errores `STO-*` para `AlmacenamientoDocumental`. Cada codigo es estable y permite que frontend, soporte, pruebas E2E y observabilidad identifiquen la causa sin depender de texto tecnico.

## Regla de contrato

- `message`: diagnostico tecnico resumido, sanitizado y con `requestId`.
- `errors[].Message`: mensaje amigable para usuario.
- `errors[].Code`: codigo funcional estable.
- `errors[].UserMessage`: mismo mensaje amigable para consumidores que ya usen este campo.
- `meta.status`: semantica frontend.
- `meta.requestId`: correlacion de soporte.

## Catalogo

| Codigo | Tipo | Causa probable | Mensaje tecnico | Mensaje usuario | Fase | HTTP | meta.status | Accion sugerida |
|---|---|---|---|---|---|---:|---|---|
| `STO-VAL-REQUEST-NULL` | Validation | Body null o mal formado | Storage request is null | La solicitud de almacenamiento esta vacia | UseCase | 400 | validation | Reenviar payload completo |
| `STO-AUTH-ALIAS-REQUIRED` | Security | Falta claim `defaulalias` | Storage alias claim is missing | No fue posible identificar la base de datos de trabajo | Controller | 400 | validation | Validar JWT y claims |
| `STO-AUTH-USER-UNRESOLVED` | Security | Falta usuario/login en claims | Storage user context is missing | No fue posible identificar el usuario autenticado | Controller | 400 | validation | Renovar sesion o corregir claims |
| `STO-BIZ-FEATURE-DISABLED` | Business | `StorageEngineV2` apagado | StorageEngineV2 feature flag is disabled | El almacenamiento documental no esta habilitado en este ambiente | Controller | 400 | feature_disabled | Habilitar feature o rollback |
| `STO-VAL-GABINETE-REQUIRED` | Validation | `nombreGabinete` vacio | Storage gabinete is required | Debe indicar el gabinete donde se almacenara el documento | Validation | 400 | validation | Seleccionar gabinete |
| `STO-VAL-DOCUMENTOS-REQUIRED` | Validation | `documentos` vacio/null | Storage document list is required | Debe adjuntar al menos un documento para almacenar | Validation | 400 | validation | Adjuntar archivo temporal |
| `STO-TMP-ROUTE-REQUIRED` | Validation | Falta `rutaTemporalId` | Temporary upload route is required | Debe completar la carga temporal antes de almacenar el documento | TemporaryUpload | 400 | validation | Ejecutar upload temporal completo |
| `STO-TMP-FILE-NOT-FOUND` | Validation | Archivo temporal inexistente/expirado/de otro usuario | Temporary upload file was not found | No se encontro el archivo temporal cargado | TemporaryUpload | 400 | validation | Volver a cargar archivo |
| `STO-VAL-CAMPO-OBLIGATORIO` | Validation | Campo dinamico obligatorio sin valor | Required gabinete field is missing | Debe completar los campos obligatorios del gabinete | Metadata | 400 | validation | Completar campos obligatorios |
| `STO-META-CAMPO-TIPO-INVALIDO` | Validation | Valor no coincide con tipo configurado | Gabinete field type is invalid | El valor de un campo no cumple el tipo esperado | Metadata | 400 | validation | Corregir formato de campo |
| `STO-BIZ-EXTENSION-NOT-ALLOWED` | Business | Extension no permitida | Storage file extension is not allowed | El tipo de archivo no esta permitido para este gabinete | Validation | 409 | business | Usar formato permitido |
| `STO-BIZ-TRD-REQUIRED` | Business | TRD activa con IDs faltantes | TRD data is required | Debe seleccionar la informacion TRD requerida | TRD | 409 | business | Seleccionar area/serie/subserie/tipo |
| `STO-BIZ-EXPEDIENTE-REQUIRED` | Business | Expediente requerido incompleto | Expediente data is required | Debe seleccionar el expediente requerido | Expediente | 409 | business | Seleccionar expediente requerido |
| `STO-DB-TRANSACTION-FAILED` | Infrastructure | Fallo transaccional DB | Storage database transaction failed | No fue posible completar el almacenamiento. Intente nuevamente | Transaction | 500 | error | Revisar logs por requestId |
| `STO-FS-COPY-FAILED` | Infrastructure | Fallo copia/ruta/fase fisica | Storage physical file phase failed | No fue posible guardar fisicamente el archivo | FileSystem | 500 | error | Revisar permisos y rutas fisicas |
| `STO-XML-WRITE-FAILED` | Infrastructure | Fallo XML/indice expediente | Storage XML write failed | No fue posible actualizar el indice documental | Xml | 500 | error | Revisar ruta XML y expediente |
| `STO-COMP-PERSISTED` | Infrastructure | Fallo post-commit con compensacion registrada | Storage compensation was persisted | El almacenamiento quedo en revision tecnica | Compensation | 500 | error | Revisar auditoria/compensacion |
| `STO-COMP-FAILED` | Infrastructure | Fallo compensacion post-error | Storage compensation failed | El almacenamiento requiere revision tecnica manual | Compensation | 500 | error | Escalar con requestId/idAlmacen |
| `STO-UNEXPECTED-ERROR` | Error | Excepcion no controlada | Unexpected storage error | Ocurrio un error inesperado durante el almacenamiento del documento | Unexpected | 500 | error | Revisar logs y reportar recurrencia |
| `STO-VAL-STORAGE-INVALID` | Validation | Validador legacy/no catalogado | Storage validation pipeline failed | La solicitud no cumple las validaciones requeridas para almacenar | Validation | 400 | validation | Corregir datos indicados |
| `STO-TMP-CHUNK-INVALID` | Validation | Chunk sin headers/longitud valida | Temporary upload chunk request is invalid | El fragmento de archivo enviado no es valido | TemporaryUpload | 400 | validation | Enviar headers y chunk correctos |
| `STO-TMP-UPLOAD-FAILED` | Validation | Fallo init/status/complete/cancel | Temporary upload operation failed | No fue posible procesar la carga temporal del archivo | TemporaryUpload | 400 | validation | Validar carga temporal y reintentar |

## Seguridad

Las respuestas no deben exponer rutas fisicas, SQL, stacktrace, tokens, passwords, connection strings ni paths temporales completos. El detalle tecnico completo queda solo en logs estructurados.

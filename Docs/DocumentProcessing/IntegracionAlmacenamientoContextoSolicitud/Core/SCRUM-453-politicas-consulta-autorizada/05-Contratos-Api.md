# Contratos HTTP

Prefijo `/api/document-processing/storage`; todas las rutas requieren autenticación. Las nueve primeras exigen además `gd.manager.configuracion` en el caso de uso. El filtro de esta superficie conserva `AppResponses<T>`, códigos públicos y diagnóstico seguro. El challenge de autenticación conserva el comportamiento global 401.

| Verbo/ruta | Entrada | Respuesta |
|---|---|---|
| GET /policy | gabinete opcional | 200 política/configuración efectiva y revisiones |
| PUT /policy | gabinete opcional, mode, profileKey/límites opcionales, expectedRevision presente | 200 política validada y revisión confirmada |
| PUT /pause | gabinete opcional, paused y expectedRevision presentes | 200 gabinete/paused/effectivePaused/revision; independiente del perfil para permitir detener un motor mal configurado |
| GET /intents | gabinete, documentId/status opcionales, page/pageSize | 200 items/page/pageSize/total |
| GET /intents/{intentId} | ID positivo del ámbito | 200 resumen sin snapshot, lease ni ruta |
| POST /intents/{intentId}/retry | expectedRevision positivo, idempotencyKey | 202 operationId/status/statusUrl y Location |
| POST /backfills | gabinete, idempotencyKey, batchSize1..100 | 202 aceptación durable, incluida pausa |
| GET /operations/{operationId} | ID hexadecimal opaco | 200 recurso original con tipo, estado, revisión, contadores, fechas y checkpoint opaco |
| POST /operations/{operationId}/resume | expectedRevision positivo, idempotencyKey | 202 con identidad/Location del recurso original |
| GET /documents/{documentId}/text | gabinete, fileId opcional, page/pageSize | 200 disponibilidad, versión, fragmentos y diagnostics seguros |
| GET /search | gabinete, query, documentId opcional, page/pageSize | 200 total/items y diagnostics de extracciones autorizadas que no estuvieron disponibles |

Ausencia de gabinete significa nivel base solo en política/pausa. Revisión cero permite crear configuración aún ausente; retry/resume siempre requieren revisión positiva. page empieza en1; pageSize default25 y máximo100. Query se recorta para verificar longitud3..200. Los fragmentos de lectura directa corresponden a la página solicitada; la búsqueda devuelve extractos de hasta320 caracteres.

Los DTOs nuevos usan JsonPropertyName explícito porque la API configura PropertyNamingPolicy=null. El envelope conserva `success/message/data/errors/meta`, errores con `Code/UserMessage` y `meta.RequestId`. Los datos nuevos usan los nombres camelCase declarados. No se modifica el serializador global ni el contrato anterior de jobs.

Disponibilidad textual: pending/excluded/processing/ready/partial/failed/unsupported/obsolete. Un GET que localiza una extracción fallida sigue siendo consulta 200; expresa availability=failed y diagnostics con causa controlada. No cambia retroactivamente el éxito del almacenamiento. La primera causa conocida también se proyecta en meta.Metadata.TechnicalCode/TechnicalDetail; Stage/Operation identifican la frontera de consulta. Causa desconocida conserva null, sin inventar precisión.

Errores de petición/recurso:400 validación/presupuesto,403 administración denegada,404 no visible,409 revisión/estado/idempotencia y500 fallo interno controlado. Los errores de binding no incluyen valores introducidos por el cliente. Las claves query ajenas al DTO también se rechazan.

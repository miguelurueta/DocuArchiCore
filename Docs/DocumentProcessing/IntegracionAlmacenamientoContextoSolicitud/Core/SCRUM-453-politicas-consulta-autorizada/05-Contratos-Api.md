# Contratos HTTP de SCRUM-453

Integración individual: [once documentos técnicos, uno por endpoint](Integracion/README.md). Este documento conserva la vista consolidada del contrato; cada guía individual contiene el flujo de consumo y ejemplos completos de su ruta.

## Frontera común

Prefijo: `/api/document-processing/storage`. Controller: `DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingController`. Cada acción y su firma exacta constan en [04-Funciones](04-Funciones.md). Los once endpoints requieren Bearer JWT válido por `[Authorize]`; el challenge global 401 precede al filtro de acciones y no garantiza el envelope local. No se introduce una policy global ni se cambia Program.cs.

Los nueve endpoints administrativos exigen `gd.manager.configuracion` en `ICurrentUserService.HasPermission` y actor `ResolveUsuarioIdOrThrow()` (UsuarioIdInt). Las dos consultas textuales exigen `IdUsuarioDa` positivo y permiso CONSULTA_IMAGEN persistido actual. No aceptar un actor, alias, tenant, scope, tabla, SQL o ruta física del cliente. El alias firmado se resuelve con `ResolveAliasOrThrow()` y `StorageIntegration:BaseScopes` en servidor. Permiso administrativo no concede lectura del documento.

Headers comunes: `Authorization: Bearer <sesión>`, `Accept: application/json`; PUT/POST añaden `Content-Type: application/json`. `X-Correlation-ID` es opcional en la petición; el contexto común lo resuelve y el filtro garantiza un valor seguro de 1..120 caracteres alfanuméricos o `._:-`, devolviéndolo en respuesta y `meta.RequestId`. POST aceptados incluyen `Location=data.statusUrl`. GET no lleva body. No enviar selectores de otra ruta como query: se rechazan claves no pertenecientes al DTO. Los cuerpos rechazan propiedades JSON desconocidas.

Flags: administrar configuración/consultar estado no activa workers. Los comandos consideran `DocumentProcessing:StorageIntegration:Enabled`, `Dispatch:Enabled` y política/pausa efectiva; pueden ser aceptados con estado paused. Las lecturas de texto no dependen de flags OCR para autorizar ni para comprobar vigencia. Los workers OCR/Office conservan sus opciones previas. [Activación y despliegue](Implementacion/Despliegue-Y-Recuperacion.md).

## Envelope y nombres JSON

`AppResponses<T>` conserva `success/message/data/meta/errors`. El serializador global tiene PropertyNamingPolicy=null: los datos nuevos tienen camelCase explícito; AppMeta y objetos de error mantienen PascalCase. La página útil y total están en `data`; `meta.Total/Page/PageSize` no son los contadores de estas APIs. Éxito usa message=OK, aceptación durable message=Accepted. Meta común incluye campos de compatibilidad sin uso (0/null).

Ejemplo completo de éxito de GET /policy (los valores son ilustrativos, no configuración productiva):

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "gabinete": "FACTURA",
    "mode": "inherit",
    "effectiveEnabled": true,
    "effectivePaused": false,
    "profileKey": "perfil_configurado",
    "revision": 2,
    "baseRevision": 1,
    "cabinetRevision": 2,
    "maxBytes": 10485760,
    "maxPages": 50
  },
  "meta": {
    "Total": 0,
    "Page": 0,
    "PageSize": 0,
    "Status": "success",
    "RequestId": "ejemplo-453",
    "ResponseVersion": null,
    "RetryAfterMs": null,
    "Metadata": null
  },
  "errors": []
}
```

Ejemplo completo de error de concurrencia HTTP 409:

```json
{
  "success": false,
  "message": "La configuración u operación cambió. Actualiza la información antes de intentarlo nuevamente.",
  "data": null,
  "meta": {
    "Total": 0,
    "Page": 0,
    "PageSize": 0,
    "Status": "error",
    "RequestId": "ejemplo-453",
    "ResponseVersion": null,
    "RetryAfterMs": null,
    "Metadata": {
      "Stage": "command",
      "Operation": "ActualizarPolitica",
      "TechnicalCode": null,
      "TechnicalDetail": null,
      "SecondaryFailure": false
    }
  },
  "errors": [
    {
      "Code": "STORAGE_PROCESSING_REVISION_CONFLICT",
      "UserMessage": "La configuración u operación cambió. Actualiza la información antes de intentarlo nuevamente."
    }
  ]
}
```

Con causa interna, Metadata también puede incluir SecondaryFailure. TechnicalCode/TechnicalDetail son null sin causa reconocida; no se derivan del mensaje crudo del proveedor. Un diagnóstico de extracción puede aparecer en un GET 200, en data.diagnostics, y su primera causa en meta.Metadata; no es un rechazo HTTP de la consulta.

## Campos, formatos y validaciones

[Diccionario completo de DTOs](Contratos/Diccionario-De-Campos.md) contiene nombre JSON, tipo C#, nulabilidad, atributos, obligatoriedad funcional y descripción por propiedad. Reglas compartidas:

| Campo | Regla de entrada | Regla funcional |
|---|---|---|
| gabinete | 1..80, patrón A-Za-z0-9_ | Se acredita contra metadatos del alias firmado; opcional únicamente en política/pausa para el nivel base |
| mode | enabled, disabled, inherit | inherit solo con gabinete; no enviar paused a PUT policy |
| expectedRevision | Presente; long >=0 en política/pausa y >0 en retry/resume | Usar revisión del recurso leído; 0 crea nivel aún ausente; CAS decide ganador |
| profileKey | Opcional, hasta80, sin espacios exteriores | Perfil/motor de la misma base y límites compatibles; null deja la resolución a la herencia aplicable |
| maxBytes / maxPages | Opcionales, ulong>=1 / int>=1 | Límites efectivos no exceden el perfil; no son permiso ni garantía de capacidad |
| paused | Booleano presente, false es válido | Pausa independiente de validación de motor; pausa base prevalece sobre gabinete |
| idempotencyKey | String presente, 1..120 | Debe tener contenido; misma clave y payload canónico reproducen aceptación; significado distinto produce409 |
| batchSize | Entero1..100, default25 | Lote durable de recorrido, no tamaño de página HTTP |
| intentId / documentId / fileId | Entero positivo long | IDs locales al ámbito/gabinete; fileId es del manifiesto, no nombre lógico ni referencia de fragmento |
| operationId | String hexadecimal minúsculo de32 | Opaco; solo retry/backfill originales son recursos públicos |
| status (filtro) | waiting_physical_confirmation, ready, paused, dispatched, completed, failed, cancelled, obsolete | Estado de intención, distinto de availability y de estado público de operación |
| page / pageSize | >=1 / 1..100; defaults1/25 | Intenciones rechaza offset >int.MaxValue; texto/búsqueda devuelve página vacía si offset lo excede |
| query | String3..200; Trim para contenido efectivo >=3 | Búsqueda literal, collation SQL vigente; !, %, _ escapados, sin comodines del cliente |

Las DataAnnotations no sustituyen autorización, CAS, comprobación de versión ni validación de perfil en servicio/repositorio. En MVC se ejecuta `IValidatableObject` y binding; el caso de uso repite validación al invocarse sin MVC. El filtro local tiene Order=-3000 para conservar envelope ante ModelState inválido.

## Contratos por endpoint

Los ejemplos siguientes muestran request y `data` completos; envolver cada data con el AppResponses anterior. Cada error ejemplificado representa una rama posible, no toda la lista. Todos comparten401 y el catálogo500. No se inventan IDs reales ni claves de perfil desplegadas.

### 01. GET /policy

Controller/acción: `StorageProcessingController.ConsultarPoliticaAsync`. Entrada DTO: `StorageProcessingPolicyQueryDto`. Seguridad: JWT + gd.manager.configuracion + UsuarioIdInt. Headers, flags y envelope: frontera común anterior. Respuesta: 200. Compatibilidad: endpoint nuevo aditivo; no modifica jobs existentes. Cobertura: E2E-01.

gabinete opcional; ausente selecciona política base.

```http
GET /api/document-processing/storage/policy?gabinete=FACTURA
Authorization: Bearer <sesión>
Accept: application/json

```

Data de respuesta success:

```json
{
  "gabinete": "FACTURA",
  "mode": "inherit",
  "effectiveEnabled": true,
  "effectivePaused": false,
  "profileKey": "perfil_configurado",
  "revision": 2,
  "baseRevision": 1,
  "cabinetRevision": 2,
  "maxBytes": 10485760,
  "maxPages": 50
}
```

Ausencia de fila devuelve modo disabled base o inherit gabinete con revisión0. Se resuelve política efectiva, incluidas pausa y revisiones base/gabinete; un perfil efectivo roto puede rechazar la consulta.

Sin política persistida: GET devuelve nivel por defecto con revisión0; PUT puede crear con expectedRevision=0. No enviar un objeto de respuesta vacío.

Respuestas posibles: 400 entrada inválida; 403 permiso; 404 gabinete; 500 perfil efectivo/configuración no resoluble.

Ejemplo error 400 (envelope completo):

```json
{
  "success": false,
  "message": "Revisa el modo, el perfil y los límites de la política.",
  "data": null,
  "meta": {
    "Total": 0,
    "Page": 0,
    "PageSize": 0,
    "Status": "error",
    "RequestId": "ejemplo-453",
    "ResponseVersion": null,
    "RetryAfterMs": null,
    "Metadata": {
      "Stage": "lookup",
      "Operation": "ConsultarPolitica",
      "TechnicalCode": null,
      "TechnicalDetail": null
    }
  },
  "errors": [
    {
      "Code": "STORAGE_PROCESSING_POLICY_INVALID",
      "UserMessage": "Revisa el modo, el perfil y los límites de la política."
    }
  ]
}
```

### 02. PUT /policy

Controller/acción: `StorageProcessingController.ActualizarPoliticaAsync`. Entrada DTO: `UpdateStorageProcessingPolicyRequestDto`. Seguridad: JWT + gd.manager.configuracion + UsuarioIdInt. Headers, flags y envelope: frontera común anterior. Respuesta: 200. Compatibilidad: endpoint nuevo aditivo; no modifica jobs existentes. Cobertura: E2E-02.

Sin query. Body: gabinete opcional, mode y expectedRevision obligatorios; profileKey/maxBytes/maxPages opcionales.

```http
PUT /api/document-processing/storage/policy
Authorization: Bearer <sesión>
Accept: application/json
Content-Type: application/json

{
  "gabinete": "FACTURA",
  "mode": "inherit",
  "expectedRevision": 2
}
```

Data de respuesta success:

```json
{
  "gabinete": "FACTURA",
  "mode": "inherit",
  "effectiveEnabled": true,
  "effectivePaused": false,
  "profileKey": "perfil_configurado",
  "revision": 3,
  "baseRevision": 1,
  "cabinetRevision": 3,
  "maxBytes": 10485760,
  "maxPages": 50
}
```

Conserva pausa actual. Valida política/perfil/motor antes de SaveAsync, que guarda configuración y auditoría atómicamente. La revisión de respuesta debe reemplazar la conservada por UI.

Sin fila previa: expectedRevision=0 permite crear el nivel; respuesta contiene configuración confirmada, no un objeto vacío.

Respuestas posibles: 400 política/perfil/límites; 403 permiso; 404 gabinete; 409 revisión; 500 datos/configuración.

Ejemplo error 409 (envelope completo):

```json
{
  "success": false,
  "message": "La configuración u operación cambió. Actualiza la información antes de intentarlo nuevamente.",
  "data": null,
  "meta": {
    "Total": 0,
    "Page": 0,
    "PageSize": 0,
    "Status": "error",
    "RequestId": "ejemplo-453",
    "ResponseVersion": null,
    "RetryAfterMs": null,
    "Metadata": {
      "Stage": "command",
      "Operation": "ActualizarPolitica",
      "TechnicalCode": null,
      "TechnicalDetail": null,
      "SecondaryFailure": false
    }
  },
  "errors": [
    {
      "Code": "STORAGE_PROCESSING_REVISION_CONFLICT",
      "UserMessage": "La configuración u operación cambió. Actualiza la información antes de intentarlo nuevamente."
    }
  ]
}
```

### 03. PUT /pause

Controller/acción: `StorageProcessingController.ActualizarPausaAsync`. Entrada DTO: `UpdateStorageProcessingPauseRequestDto`. Seguridad: JWT + gd.manager.configuracion + UsuarioIdInt. Headers, flags y envelope: frontera común anterior. Respuesta: 200. Compatibilidad: endpoint nuevo aditivo; no modifica jobs existentes. Cobertura: E2E-03.

Sin query. Body: gabinete opcional, paused y expectedRevision obligatorios, incluso false y 0.

```http
PUT /api/document-processing/storage/pause
Authorization: Bearer <sesión>
Accept: application/json
Content-Type: application/json

{
  "gabinete": "FACTURA",
  "paused": true,
  "expectedRevision": 3
}
```

Data de respuesta success:

```json
{
  "gabinete": "FACTURA",
  "paused": true,
  "effectivePaused": true,
  "revision": 4
}
```

Conserva modo, perfil y límites. No necesita un perfil válido para detener el motor. No inicia un backfill al despausar.

Sin fila previa: expectedRevision=0 permite crear el nivel conservando modo por defecto y pausa explícita.

Respuestas posibles: 400 presencia/tipos; 403 permiso; 404 gabinete; 409 revisión; 500 datos.

Ejemplo error 400 (envelope completo):

```json
{
  "success": false,
  "message": "Indica si deseas pausar el procesamiento y envía la revisión actual de la política.",
  "data": null,
  "meta": {
    "Total": 0,
    "Page": 0,
    "PageSize": 0,
    "Status": "error",
    "RequestId": "ejemplo-453",
    "ResponseVersion": null,
    "RetryAfterMs": null,
    "Metadata": {
      "Stage": "command",
      "Operation": "ActualizarPausa",
      "TechnicalCode": null,
      "TechnicalDetail": null
    }
  },
  "errors": [
    {
      "Code": "STORAGE_PROCESSING_PAUSE_INVALID",
      "UserMessage": "Indica si deseas pausar el procesamiento y envía la revisión actual de la política."
    }
  ]
}
```

### 04. GET /intents

Controller/acción: `StorageProcessingController.ConsultarIntencionesAsync`. Entrada DTO: `StorageProcessingIntentQueryDto`. Seguridad: JWT + gd.manager.configuracion + UsuarioIdInt. Headers, flags y envelope: frontera común anterior. Respuesta: 200. Compatibilidad: endpoint nuevo aditivo; no modifica jobs existentes. Cobertura: E2E-04.

gabinete obligatorio; documentId/status opcionales; page=1 y pageSize=25 por defecto.

```http
GET /api/document-processing/storage/intents?gabinete=FACTURA&page=1&pageSize=25
Authorization: Bearer <sesión>
Accept: application/json

```

Data de respuesta success:

```json
{
  "items": [
    {
      "intentId": 17,
      "gabinete": "FACTURA",
      "documentId": 700002,
      "status": "failed",
      "revision": 4,
      "contentVersion": "version-opaca",
      "profileVersion": "perfil-version-opaca",
      "extractorVersion": "extractor-version-opaca",
      "attempts": 1,
      "lastErrorCode": "STORAGE_PROCESSING_EXTRACTION_FAILED",
      "createdAt": "2026-11-29T18:00:00Z",
      "updatedAt": "2026-11-29T18:01:00Z"
    }
  ],
  "page": 1,
  "pageSize": 25,
  "total": 1
}
```

Total y página usan el mismo scope/gabinete/filtros en transacción; orden descendente de ID de intención. Una página vacía puede tener total positivo si quedó fuera del rango.

Respuesta sin datos o sin extracción (200; mismo envelope):

```json
{
  "items": [],
  "page": 1,
  "pageSize": 25,
  "total": 0
}
```

Respuestas posibles: 400 filtros/página; 403 permiso; 404 gabinete; 500 datos.

Ejemplo error 400 (envelope completo):

```json
{
  "success": false,
  "message": "Revisa el gabinete, los filtros y la consulta; el texto debe tener entre 3 y 200 caracteres.",
  "data": null,
  "meta": {
    "Total": 0,
    "Page": 0,
    "PageSize": 0,
    "Status": "error",
    "RequestId": "ejemplo-453",
    "ResponseVersion": null,
    "RetryAfterMs": null,
    "Metadata": {
      "Stage": "lookup",
      "Operation": "ConsultarIntenciones",
      "TechnicalCode": null,
      "TechnicalDetail": null
    }
  },
  "errors": [
    {
      "Code": "STORAGE_PROCESSING_QUERY_INVALID",
      "UserMessage": "Revisa el gabinete, los filtros y la consulta; el texto debe tener entre 3 y 200 caracteres."
    }
  ]
}
```

### 05. GET /intents/{intentId}

Controller/acción: `StorageProcessingController.ConsultarIntencionAsync`. Entrada DTO: `No aplica`. Seguridad: JWT + gd.manager.configuracion + UsuarioIdInt. Headers, flags y envelope: frontera común anterior. Respuesta: 200. Compatibilidad: endpoint nuevo aditivo; no modifica jobs existentes. Cobertura: E2E-05.

Path intentId: entero long positivo. No admite query.

```http
GET /api/document-processing/storage/intents/17
Authorization: Bearer <sesión>
Accept: application/json

```

Data de respuesta success:

```json
{
  "intentId": 17,
  "gabinete": "FACTURA",
  "documentId": 700002,
  "status": "failed",
  "revision": 4,
  "contentVersion": "version-opaca",
  "profileVersion": "perfil-version-opaca",
  "extractorVersion": "extractor-version-opaca",
  "attempts": 1,
  "lastErrorCode": "STORAGE_PROCESSING_EXTRACTION_FAILED",
  "createdAt": "2026-11-29T18:00:00Z",
  "updatedAt": "2026-11-29T18:01:00Z"
}
```

La intención administrativa no concede permiso de lectura textual. lastErrorCode se limita a códigos estructurados; no se publican snapshots, lease, alias ni rutas.

Sin datos: recurso ausente se rechaza404; no fabricar success con un objeto vacío.

Respuestas posibles: 400 ID no positivo; 403 permiso; 404 intención fuera de ámbito/ausente; 500 datos. Un path no enlazable puede no seleccionar ruta MVC.

Ejemplo error 404 (envelope completo):

```json
{
  "success": false,
  "message": "La intención no está disponible en tu ámbito actual.",
  "data": null,
  "meta": {
    "Total": 0,
    "Page": 0,
    "PageSize": 0,
    "Status": "error",
    "RequestId": "ejemplo-453",
    "ResponseVersion": null,
    "RetryAfterMs": null,
    "Metadata": {
      "Stage": "lookup",
      "Operation": "ConsultarIntencion",
      "TechnicalCode": null,
      "TechnicalDetail": null,
      "SecondaryFailure": false
    }
  },
  "errors": [
    {
      "Code": "STORAGE_PROCESSING_INTENT_NOT_FOUND",
      "UserMessage": "La intención no está disponible en tu ámbito actual."
    }
  ]
}
```

### 06. POST /intents/{intentId}/retry

Controller/acción: `StorageProcessingController.SolicitarReintentoIntencionAsync`. Entrada DTO: `RetryStorageProcessingIntentRequestDto`. Seguridad: JWT + gd.manager.configuracion + UsuarioIdInt. Headers, flags y envelope: frontera común anterior. Respuesta: 202 + Location. Compatibilidad: endpoint nuevo aditivo; no modifica jobs existentes. Cobertura: E2E-06.

Path intentId positivo; sin query; expectedRevision positivo e idempotencyKey obligatorios.

```http
POST /api/document-processing/storage/intents/17/retry
Authorization: Bearer <sesión>
Accept: application/json
Content-Type: application/json

{
  "expectedRevision": 4,
  "idempotencyKey": "recuperacion-17-v1"
}
```

Data de respuesta success:

```json
{
  "operationId": "11111111111111111111111111111111",
  "status": "accepted",
  "statusUrl": "/api/document-processing/storage/operations/11111111111111111111111111111111"
}
```

Solo acepta recuperación vigente comprobada; transacción vuelve a validar revisión/lease/estado. Replay se resuelve antes de verificar de nuevo el físico. Conserva IDs y snapshots de jobs; HTTP no ejecuta OCR.

Sin datos: recurso ausente se rechaza404; no fabricar success con un objeto vacío.

Respuestas posibles: 400 contrato; 403 permiso; 404 intención; 409 revisión/estado/lease/versión/payload; 500 datos.

Ejemplo error 409 (envelope completo):

```json
{
  "success": false,
  "message": "Esta extracción no admite el reintento solicitado. Revisa su estado, versión y diagnóstico antes de continuar.",
  "data": null,
  "meta": {
    "Total": 0,
    "Page": 0,
    "PageSize": 0,
    "Status": "error",
    "RequestId": "ejemplo-453",
    "ResponseVersion": null,
    "RetryAfterMs": null,
    "Metadata": {
      "Stage": "command",
      "Operation": "SolicitarReintentoIntencion",
      "TechnicalCode": "STORAGE_PROCESSING_RETRY_NOT_RECOVERABLE",
      "TechnicalDetail": "La revisión, versión, lease o estado no acredita una recuperación válida.",
      "SecondaryFailure": false
    }
  },
  "errors": [
    {
      "Code": "STORAGE_PROCESSING_RETRY_NOT_RECOVERABLE",
      "UserMessage": "Esta extracción no admite el reintento solicitado. Revisa su estado, versión y diagnóstico antes de continuar."
    }
  ]
}
```

### 07. POST /backfills

Controller/acción: `StorageProcessingController.IniciarBackfillAsync`. Entrada DTO: `StartStorageProcessingBackfillRequestDto`. Seguridad: JWT + gd.manager.configuracion + UsuarioIdInt. Headers, flags y envelope: frontera común anterior. Respuesta: 202 + Location. Compatibilidad: endpoint nuevo aditivo; no modifica jobs existentes. Cobertura: E2E-07.

Sin query. gabinete e idempotencyKey obligatorios; batchSize opcional (25).

```http
POST /api/document-processing/storage/backfills
Authorization: Bearer <sesión>
Accept: application/json
Content-Type: application/json

{
  "gabinete": "FACTURA",
  "idempotencyKey": "recorrido-factura-v1",
  "batchSize": 25
}
```

Data de respuesta success:

```json
{
  "operationId": "11111111111111111111111111111111",
  "status": "pending",
  "statusUrl": "/api/document-processing/storage/operations/11111111111111111111111111111111"
}
```

Registra comando y backfill en la misma transacción. No recorre documentos en HTTP. Aceptar paused no autoriza ejecución.

No hay aceptación vacía: se devuelve la operación durable. El backfill nace pending o paused según gates/política.

Respuestas posibles: 400 gabinete/lote/clave; 403 permiso; 404 gabinete; 409 replay diferente; 500 datos.

Ejemplo error 400 (envelope completo):

```json
{
  "success": false,
  "message": "Revisa el gabinete y el tamaño de lote; debe estar entre 1 y 100.",
  "data": null,
  "meta": {
    "Total": 0,
    "Page": 0,
    "PageSize": 0,
    "Status": "error",
    "RequestId": "ejemplo-453",
    "ResponseVersion": null,
    "RetryAfterMs": null,
    "Metadata": {
      "Stage": "command",
      "Operation": "IniciarBackfill",
      "TechnicalCode": null,
      "TechnicalDetail": null
    }
  },
  "errors": [
    {
      "Code": "STORAGE_PROCESSING_BACKFILL_INVALID",
      "UserMessage": "Revisa el gabinete y el tamaño de lote; debe estar entre 1 y 100."
    }
  ]
}
```

### 08. GET /operations/{operationId}

Controller/acción: `StorageProcessingController.ConsultarOperacionAsync`. Entrada DTO: `No aplica`. Seguridad: JWT + gd.manager.configuracion + UsuarioIdInt. Headers, flags y envelope: frontera común anterior. Respuesta: 200. Compatibilidad: endpoint nuevo aditivo; no modifica jobs existentes. Cobertura: E2E-08.

Path operationId: 32 caracteres hexadecimales minúsculos. No admite query.

```http
GET /api/document-processing/storage/operations/11111111111111111111111111111111
Authorization: Bearer <sesión>
Accept: application/json

```

Data de respuesta success:

```json
{
  "operationId": "11111111111111111111111111111111",
  "kind": "backfill",
  "status": "paused",
  "gabinete": "FACTURA",
  "revision": 2,
  "processedCount": 25,
  "skippedCount": 0,
  "failedCount": 0,
  "checkpoint": "referencia-opaca-no-reenviable",
  "createdAt": "2026-11-29T18:00:00Z",
  "updatedAt": "2026-11-29T18:01:00Z",
  "finishedAt": null
}
```

Estado se proyecta del backfill o intención actual; el comando original no es la fuente del avance. checkpoint es opaco e informativo, no parámetro de resume.

Sin datos: recurso ausente se rechaza404; no fabricar success con un objeto vacío.

Respuestas posibles: 400 formato; 403 permiso; 404 operación/recurso fuera de ámbito o comando resume privado; 500 datos.

Ejemplo error 404 (envelope completo):

```json
{
  "success": false,
  "message": "La operación no está disponible en tu ámbito actual.",
  "data": null,
  "meta": {
    "Total": 0,
    "Page": 0,
    "PageSize": 0,
    "Status": "error",
    "RequestId": "ejemplo-453",
    "ResponseVersion": null,
    "RetryAfterMs": null,
    "Metadata": {
      "Stage": "lookup",
      "Operation": "ConsultarOperacion",
      "TechnicalCode": null,
      "TechnicalDetail": null,
      "SecondaryFailure": false
    }
  },
  "errors": [
    {
      "Code": "STORAGE_PROCESSING_OPERATION_NOT_FOUND",
      "UserMessage": "La operación no está disponible en tu ámbito actual."
    }
  ]
}
```

### 09. POST /operations/{operationId}/resume

Controller/acción: `StorageProcessingController.ReanudarOperacionAsync`. Entrada DTO: `ResumeStorageProcessingOperationRequestDto`. Seguridad: JWT + gd.manager.configuracion + UsuarioIdInt. Headers, flags y envelope: frontera común anterior. Respuesta: 202 + Location. Compatibilidad: endpoint nuevo aditivo; no modifica jobs existentes. Cobertura: E2E-09.

Path operationId original; sin query; expectedRevision positivo e idempotencyKey obligatorios.

```http
POST /api/document-processing/storage/operations/11111111111111111111111111111111/resume
Authorization: Bearer <sesión>
Accept: application/json
Content-Type: application/json

{
  "expectedRevision": 2,
  "idempotencyKey": "reanudar-recorrido-v1"
}
```

Data de respuesta success:

```json
{
  "operationId": "11111111111111111111111111111111",
  "status": "paused",
  "statusUrl": "/api/document-processing/storage/operations/11111111111111111111111111111111"
}
```

expectedRevision es la revisión actual del recurso subyacente expuesta por GET operation. Resume conserva operación pública original y checkpoint; crea un comando privado.

Sin datos: recurso ausente se rechaza404; no fabricar success con un objeto vacío.

Respuestas posibles: 400 contrato; 403 permiso; 404 operación; 409 revisión/estado/lease/versión/payload; 500 datos.

Ejemplo error 409 (envelope completo):

```json
{
  "success": false,
  "message": "La configuración u operación cambió. Actualiza la información antes de intentarlo nuevamente.",
  "data": null,
  "meta": {
    "Total": 0,
    "Page": 0,
    "PageSize": 0,
    "Status": "error",
    "RequestId": "ejemplo-453",
    "ResponseVersion": null,
    "RetryAfterMs": null,
    "Metadata": {
      "Stage": "command",
      "Operation": "ReanudarOperacion",
      "TechnicalCode": null,
      "TechnicalDetail": null,
      "SecondaryFailure": false
    }
  },
  "errors": [
    {
      "Code": "STORAGE_PROCESSING_REVISION_CONFLICT",
      "UserMessage": "La configuración u operación cambió. Actualiza la información antes de intentarlo nuevamente."
    }
  ]
}
```

### 10. GET /documents/{documentId}/text

Controller/acción: `StorageProcessingController.ConsultarTextoDocumentoAsync`. Entrada DTO: `StorageProcessingTextQueryDto`. Seguridad: JWT + IdUsuarioDa + permiso persistido vigente. Headers, flags y envelope: frontera común anterior. Respuesta: 200. Compatibilidad: endpoint nuevo aditivo; no modifica jobs existentes. Cobertura: E2E-10.

Path documentId positivo; gabinete obligatorio; fileId opcional (ID numérico de archivo del manifiesto); page/pageSize opcionales.

```http
GET /api/document-processing/storage/documents/700002/text?gabinete=FACTURA&page=1&pageSize=25
Authorization: Bearer <sesión>
Accept: application/json

```

Data de respuesta success:

```json
{
  "diagnostics": [],
  "gabinete": "FACTURA",
  "documentId": 700002,
  "availability": "ready",
  "contentVersion": "version-opaca",
  "profileVersion": "perfil-version-opaca",
  "extractorVersion": "extractor-version-opaca",
  "page": 1,
  "pageSize": 25,
  "fragments": [
    {
      "referenceKey": "referencia-opaca-de-fragmento",
      "logicalFileId": "DIG00700002.pdf",
      "sequence": 0,
      "pageNumber": 1,
      "text": "DOCUARCHI documento de prueba."
    }
  ]
}
```

Autoriza documento, selecciona última intención, verifica conjunto físico y revalida antes de responder. Fragmentos vacíos no significan texto vacío procesado. La respuesta no incluye total de fragmentos. fileId solo se valida contra archivos cuando existe manifiesto inspeccionable.

Respuesta sin datos o sin extracción (200; mismo envelope):

```json
{
  "diagnostics": [],
  "gabinete": "FACTURA",
  "documentId": 700002,
  "availability": "pending",
  "contentVersion": null,
  "profileVersion": null,
  "extractorVersion": null,
  "page": 1,
  "pageSize": 25,
  "fragments": []
}
```

Respuestas posibles: 400 query/presupuesto; 404 invisible/archivo ajeno; 409 identidad inconsistente; 500 configuración/datos.

Ejemplo error 404 (envelope completo):

```json
{
  "success": false,
  "message": "El documento o gabinete no está disponible para tu sesión.",
  "data": null,
  "meta": {
    "Total": 0,
    "Page": 0,
    "PageSize": 0,
    "Status": "error",
    "RequestId": "ejemplo-453",
    "ResponseVersion": null,
    "RetryAfterMs": null,
    "Metadata": {
      "Stage": "lookup",
      "Operation": "ConsultarTextoDocumento",
      "TechnicalCode": null,
      "TechnicalDetail": null,
      "SecondaryFailure": false
    }
  },
  "errors": [
    {
      "Code": "STORAGE_PROCESSING_DOCUMENT_NOT_VISIBLE",
      "UserMessage": "El documento o gabinete no está disponible para tu sesión."
    }
  ]
}
```

### 11. GET /search

Controller/acción: `StorageProcessingController.BuscarTextoGabineteAsync`. Entrada DTO: `StorageProcessingSearchQueryDto`. Seguridad: JWT + IdUsuarioDa + permiso persistido vigente. Headers, flags y envelope: frontera común anterior. Respuesta: 200. Compatibilidad: endpoint nuevo aditivo; no modifica jobs existentes. Cobertura: E2E-11.

gabinete y query obligatorios; documentId, page, pageSize opcionales.

```http
GET /api/document-processing/storage/search?gabinete=FACTURA&query=DOCUARCHI&page=1&pageSize=25
Authorization: Bearer <sesión>
Accept: application/json

```

Data de respuesta success:

```json
{
  "diagnostics": [],
  "items": [
    {
      "gabinete": "FACTURA",
      "documentId": 700002,
      "availability": "ready",
      "contentVersion": "version-opaca",
      "profileVersion": "perfil-version-opaca",
      "extractorVersion": "extractor-version-opaca",
      "fragmentReference": "referencia-opaca-de-fragmento",
      "logicalFileId": "DIG00700002.pdf",
      "pageNumber": 1,
      "snippet": "DOCUARCHI documento de prueba."
    }
  ],
  "page": 1,
  "pageSize": 25,
  "total": 1
}
```

Construye candidatos completos dentro del presupuesto, autoriza y verifica antes de total/page; total cuenta fragmentos coincidentes, no documentos distintos. Diagnostics puede contener fallos de otros candidatos autorizados. Orden: documentId, ordinal de archivo, sequence/chunkId.

Respuesta sin datos o sin extracción (200; mismo envelope):

```json
{
  "diagnostics": [],
  "items": [],
  "page": 1,
  "pageSize": 25,
  "total": 0
}
```

Respuestas posibles: 400 query/presupuesto; 404 gabinete/documento no visible; 409 identidad inconsistente; 500 datos/configuración.

Ejemplo error 400 (envelope completo):

```json
{
  "success": false,
  "message": "La consulta supera el presupuesto permitido. Restringe el documento o reduce el alcance e inténtalo nuevamente.",
  "data": null,
  "meta": {
    "Total": 0,
    "Page": 0,
    "PageSize": 0,
    "Status": "error",
    "RequestId": "ejemplo-453",
    "ResponseVersion": null,
    "RetryAfterMs": null,
    "Metadata": {
      "Stage": "lookup",
      "Operation": "BuscarTextoGabinete",
      "TechnicalCode": "STORAGE_PROCESSING_QUERY_BUDGET",
      "TechnicalDetail": "Se excedió el presupuesto de documentos, fragmentos, bytes o cancelación cooperativa de consulta.",
      "SecondaryFailure": false
    }
  },
  "errors": [
    {
      "Code": "STORAGE_PROCESSING_QUERY_BUDGET",
      "UserMessage": "La consulta supera el presupuesto permitido. Restringe el documento o reduce el alcance e inténtalo nuevamente."
    }
  ]
}
```

## Disponibilidad y diagnósticos

| availability | Interpretación y acción del consumidor |
|---|---|
| excluded | Documento visible sin intención y política deshabilitada; no confundir con permiso denegado |
| pending | Intención ausente bajo política habilitada o archivos sin confirmar/resultados pendientes; consultar después |
| processing | Algún archivo en ejecución; conservar lectura del estado sin lanzar retry automático |
| ready | Todos los archivos inspeccionados listos; cero fragmentos solo es ready cuando longitud de texto conocida es0 |
| partial | Hay resultados disponibles y otros incompletos, o faltan fragmentos pese a longitud positiva/desconocida |
| failed | Extracción fallida; consulta HTTP válida200 puede incluir diagnóstico seguro; recuperación es administrativa |
| unsupported | Ningún archivo soportado en el conjunto inspeccionado |
| obsolete | Última versión/conjunto sustituido, cancelado o ausente; no entregar texto viejo |

availability resume el documento completo aun si fileId filtra los fragmentos solicitados. En search, un fallo autorizado puede producir total0 con diagnostics; no mostrarlo como “sin coincidencias” sin advertir disponibilidad. [Errores y soporte](08-Observabilidad.md).

## Catálogo público de errores de petición

Mensajes exactos del catálogo actual; no concatenar valores del cliente ni detalles técnicos crudos. Código funcional para decisiones de UI; UserMessage para presentación. HTTP401 de autenticación y404 de enrutamiento pueden llegar fuera del envelope local.

| HTTP | Código funcional | UserMessage |
|---|---|---|
| 500 | STORAGE_PROCESSING_REQUEST_FAILED | No fue posible completar la operación. Inténtalo nuevamente y, si persiste, comparte el identificador de solicitud. |
| 403 | STORAGE_PROCESSING_ADMIN_REQUIRED | No tienes permiso para administrar el procesamiento documental. |
| 400 | STORAGE_PROCESSING_CLAIMS_REQUIRED | No se pudo acreditar tu sesión. Vuelve a iniciar sesión. |
| 400 | STORAGE_PROCESSING_PAUSE_INVALID | Indica si deseas pausar el procesamiento y envía la revisión actual de la política. |
| 400 | STORAGE_PROCESSING_POLICY_INVALID | Revisa el modo, el perfil y los límites de la política. |
| 400 | STORAGE_PROCESSING_BASE_POLICY_INVALID | La política base no puede heredar de otro nivel. Selecciona habilitada o deshabilitada. |
| 400 | STORAGE_PROCESSING_PROFILE_INVALID | El perfil o motor seleccionado no está disponible o no admite esos límites. |
| 409 | STORAGE_PROCESSING_REVISION_CONFLICT | La configuración u operación cambió. Actualiza la información antes de intentarlo nuevamente. |
| 409 | STORAGE_PROCESSING_OPERATION_CONFLICT | La clave de repetición ya corresponde a una solicitud diferente. Usa una clave nueva para cambiar la operación. |
| 400 | STORAGE_PROCESSING_OPERATION_INVALID | Revisa el identificador, la revisión y los datos de la operación solicitada. |
| 404 | STORAGE_PROCESSING_OPERATION_NOT_FOUND | La operación no está disponible en tu ámbito actual. |
| 404 | STORAGE_PROCESSING_BACKFILL_NOT_FOUND | El recorrido solicitado no está disponible en tu ámbito actual. |
| 400 | STORAGE_PROCESSING_BACKFILL_INVALID | Revisa el gabinete y el tamaño de lote; debe estar entre 1 y 100. |
| 409 | STORAGE_PROCESSING_BACKFILL_CONFLICT | Ya existe una solicitud diferente con esa clave de repetición. |
| 409 | STORAGE_PROCESSING_RETRY_NOT_RECOVERABLE | Esta extracción no admite el reintento solicitado. Revisa su estado, versión y diagnóstico antes de continuar. |
| 404 | STORAGE_PROCESSING_INTENT_NOT_FOUND | La intención no está disponible en tu ámbito actual. |
| 400 | STORAGE_PROCESSING_INTENT_INVALID | El identificador de intención no es válido. |
| 404 | STORAGE_PROCESSING_DOCUMENT_NOT_VISIBLE | El documento o gabinete no está disponible para tu sesión. |
| 404 | STORAGE_PROCESSING_FILE_NOT_FOUND | El archivo solicitado no está disponible en la extracción autorizada. |
| 400 | STORAGE_PROCESSING_QUERY_INVALID | Revisa el gabinete, los filtros y la consulta; el texto debe tener entre 3 y 200 caracteres. |
| 400 | STORAGE_PROCESSING_PAGE_INVALID | Revisa la página y su tamaño; se permiten entre 1 y 100 elementos. |
| 400 | STORAGE_PROCESSING_QUERY_BUDGET | La consulta supera el presupuesto permitido. Restringe el documento o reduce el alcance e inténtalo nuevamente. |
| 500 | STORAGE_PROCESSING_SCOPE_MISSING | La base no tiene configurado el ámbito de procesamiento documental. Contacta al administrador con el identificador de solicitud. |
| 500 | STORAGE_PROCESSING_QUERY_CONFIGURATION_INVALID | La configuración de consulta no está disponible. Contacta al administrador con el identificador de solicitud. |
| 404 | STORAGE_PROCESSING_CABINET_UNRESOLVED | El gabinete no está disponible en tu ámbito actual. |
| 400 | STORAGE_PROCESSING_IDENTITY_INVALID | Revisa el gabinete y el identificador documental. |
| 409 | STORAGE_PROCESSING_IDENTITY_CONFLICT | La identidad o versión del recurso cambió. Actualiza la información y vuelve a intentarlo. |
| 409 | STORAGE_PROCESSING_PHYSICAL_CHANGED | El conjunto de archivos cambió. Actualiza la información antes de solicitar un reintento. |
| 409 | STORAGE_PROCESSING_PHYSICAL_INCOMPLETE | El conjunto de archivos aún no está confirmado. Espera su recuperación antes de reintentar. |
| 500 | STORAGE_PROCESSING_RECOVERY_PLAN_INVALID | La información de recuperación no está disponible. Contacta al administrador con el identificador de solicitud. |
| 500 | STORAGE_PROCESSING_AUTHORIZATION_FAILED | No fue posible comprobar el acceso documental. Inténtalo nuevamente. |
| 500 | STORAGE_PROCESSING_DATABASE_FAILED | No fue posible consultar o registrar la información. Inténtalo nuevamente. |
| 409 | STORAGE_PROCESSING_DUPLICATE | Otra operación registró la misma identidad. Actualiza la información antes de continuar. |

Los diagnósticos de extracción dentro de200 usan STORAGE_PROCESSING_ARTIFACT_MISSING, STORAGE_PROCESSING_PROCESSOR_JOB_MISSING, STORAGE_PROCESSING_DISPATCH_JOB_MISSING o STORAGE_PROCESSING_EXTRACTION_FAILED. Su technicalCode puede identificar timeout OCR/Office o motor/proveedor OCR no disponible si está acreditado; desconocido permanece null. No reutilizar estos códigos de availability como si fueran un rechazo de la solicitud HTTP.

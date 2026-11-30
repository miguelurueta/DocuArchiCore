# Consultar operación — integración técnica

SCRUM-453 · UC-02 · E2E-08. Documento individual de esta ruta. [Índice de las once integraciones](README.md).

**Endpoint:** `GET /api/document-processing/storage/operations/{operationId}`

## 1. Objetivo y alcance

Consultar estado y avance actuales de una operación pública retry/backfill aceptada. La entrega es backend; los ejemplos orientan al consumidor y no instalan una pantalla. Los valores de ejemplo son sintéticos e ilustrativos, no configuración de producción.

## 2. Precondiciones y dependencias

operationId opaco original recibido en202; usar statusUrl del servidor para el seguimiento. API publicada con esquema/DI de SCRUM-453, alias firmado configurado y almacenamiento/procesamiento previo SCRUM-450..452 según el flujo. El servidor resuelve base/scope; el cliente no los selecciona. Se permite consultar/administrar configuración con gates de extracción apagados; este endpoint no activa workers por sí solo.

## 3. Seguridad, headers y feature flags

Bearer JWT válido, permiso gd.manager.configuracion y actor administrativo UsuarioIdInt resuelto en servidor. Ese permiso no concede lectura del texto.

| Header | Petición | Respuesta/observación |
|---|---|---|
| Authorization | Bearer de la sesión existente, obligatorio |401 global puede llegar sin envelope local |
| Accept | application/json | Respuesta JSON de la superficie seleccionada |
| Content-Type | Sin body; no requerido | application/json en respuesta |
| X-Correlation-ID | Opcional; contexto común resuelve un valor seguro | Se devuelve y coincide con meta.RequestId; filtro limita a 1..120 caracteres A-Za-z0-9._:- |
| Location | No se envía como dato del comando | No se añade Location para esta lectura/actualización200 |

No enviar actor, alias, scope, SQL, tabla o ruta física. Query ajena al DTO y propiedades JSON desconocidas se rechazan. No guardar JWT ni contenido documental en logs/localStorage. Flags descritos en la sección 2 son de servidor, no campos de la petición.

## 4. Secuencia de integración

| Paso | Acción del consumidor | Resultado que alimenta el paso siguiente |
|---|---|---|
| Preparar | operationId opaco original recibido en202; usar statusUrl del servidor para el seguimiento. | Identidad/filtros/revisión acreditados según corresponda |
| Ejecutar | Enviar GET a la ruta de este documento | HTTP 200, envelope o rechazo controlado |
| Interpretar | Validar HTTP/success y leer data/diagnostics | En progreso: accepted/pending/running; pausa: paused; terminal: completed/failed/cancelled. failed requiere revisión administrativa; no lanzar resume automáticamente. |
| Continuar | operationId original, revision actual y contadores; checkpoint es informativo. Nunca enviar checkpoint como sustituto de expectedRevision. | [Siguiente contrato del flujo](09-POST-Reanudar-Operacion.md) |

Recibir202 → GET statusUrl con espera/backoff acotados → mostrar estado/contadores → detener polling al terminar o salir de vista → si paused/failed recuperable, proponer resume.

## 5. Entradas: path, query y body

No hay DTO de entrada ni query/body admitidos; solo el parámetro path indicado.

| Path | Tipo | Regla | Fuente para el consumidor |
|---|---|---|---|
| operationId | string de 32 caracteres hexadecimales minúsculo | Se acredita dentro del ámbito de sesión | operationId/statusUrl recibido en202 |

Body: no aplica. Codificar query con URLSearchParams o storageQuery. Defaults de paginación: page1/pageSize25 cuando existen; batchSize25 cuando existe. gabinete: patrón A-Za-z0-9_ y máximo80. IDs/revisiones long y límites ulong pueden superar precisión JS: validar Number.MAX_SAFE_INTEGER o usar parser sin pérdida, sin cambiar unilateralmente el tipo HTTP.

## 6. Validaciones y reglas de negocio

Retry proyecta estado de intención; backfill proyecta su estado persistido, incluido pending. El registro del comando no es la fuente del avance. Comandos resume privados no se exponen como nuevas operaciones públicas. DataAnnotations/binding no sustituyen permisos, CAS, validación de perfil ni comprobación física de servidor. Si esta ruta no recibe expectedRevision o idempotencyKey, no añadirlos arbitrariamente.

## 7. Request completo de ejemplo

```http
GET /api/document-processing/storage/operations/11111111111111111111111111111111
Authorization: Bearer <sesión>
Accept: application/json
```

Los valores del ejemplo se sustituyen por los del contexto actual. Revisión se obtiene del recurso leído; el ejemplo no autoriza usarla en otro nivel/gabinete.

## 8. Response completo de éxito

HTTP 200. Datos públicos con camelCase explícito; envelope conserva success/message/data/meta/errors y meta/error properties PascalCase. message=OK corresponde al éxito de esta petición.

```json
{
  "success": true,
  "message": "OK",
  "data": {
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

| Campo | Tipo/formato | Significado y uso |
|---|---|---|
| checkpoint | string? | Referencia opaca de avance; no es SQL ni ruta. |
| createdAt | System.DateTime | Fecha de creación UTC. |
| failedCount | long | Documentos con fallo registrado. |
| finishedAt | System.DateTime? | Fecha de finalización UTC cuando existe. |
| gabinete | string | Gabinete solicitado; el servidor debe acreditarlo dentro de la base autenticada. |
| kind | string | Tipo de operación administrativa. |
| operationId | string | Identificador público opaco de la operación. |
| processedCount | long | Documentos procesados por la operación. |
| revision | long | Revisión usada para concurrencia optimista. |
| skippedCount | long | Documentos omitidos conforme a política y vigencia. |
| status | string | Estado de intención del catálogo vigente. |
| updatedAt | System.DateTime? | Fecha de modificación UTC cuando existe. |

Los contadores de paginación de estas APIs están en data cuando el DTO los tiene. meta.Total/Page/PageSize conservan0 de compatibilidad y no son el total de esta consulta. No se entregan snapshots, leases ni rutas físicas.

## 9. Sin datos, asincronía y casos alternos

Recurso ausente/no visible devuelve404; no fabricar una respuesta success vacía.

Esta operación no sustituye el seguimiento de un job de extracción. No disparar retry desde una lectura para fabricar datos.

## 10. Errores y acciones del consumidor

| HTTP | Código funcional | Mensaje contractual | Acción |
|---|---|---|---|
|401|Sin envelope local garantizado|Autenticación global|Renovar sesión por mecanismo existente |
| 400 | STORAGE_PROCESSING_OPERATION_INVALID | Revisa el identificador, la revisión y los datos de la operación solicitada. | Corregir petición/configuración según el mensaje |
| 404 | STORAGE_PROCESSING_OPERATION_NOT_FOUND | La operación no está disponible en tu ámbito actual. | Limpiar selección sin revelar existencia ajena |
| 404 | STORAGE_PROCESSING_BACKFILL_NOT_FOUND | El recorrido solicitado no está disponible en tu ámbito actual. | Limpiar selección sin revelar existencia ajena |
| 404 | STORAGE_PROCESSING_INTENT_NOT_FOUND | La intención no está disponible en tu ámbito actual. | Limpiar selección sin revelar existencia ajena |
| 400 | STORAGE_PROCESSING_CLAIMS_REQUIRED | No se pudo acreditar tu sesión. Vuelve a iniciar sesión. | Corregir petición/configuración según el mensaje |
| 500 | STORAGE_PROCESSING_DATABASE_FAILED | No fue posible consultar o registrar la información. Inténtalo nuevamente. | Conservar requestId para soporte |
| 500 | STORAGE_PROCESSING_REQUEST_FAILED | No fue posible completar la operación. Inténtalo nuevamente y, si persiste, comparte el identificador de solicitud. | Conservar requestId para soporte |
| 403 | STORAGE_PROCESSING_ADMIN_REQUIRED | No tienes permiso para administrar el procesamiento documental. | Ocultar acciones; no reintentar |
| 500 | STORAGE_PROCESSING_SCOPE_MISSING | La base no tiene configurado el ámbito de procesamiento documental. Contacta al administrador con el identificador de solicitud. | Conservar requestId para soporte |
| 404 | STORAGE_PROCESSING_CABINET_UNRESOLVED | El gabinete no está disponible en tu ámbito actual. | Limpiar selección sin revelar existencia ajena |

Los códigos son del catálogo controlado de esta superficie; otras inconsistencias internas no reconocidas usan fallback500. Valores no enlazables al path pueden no seleccionar la ruta MVC y responder fuera del envelope. Decidir acción por Code; mostrar UserMessage, sin concatenar excepciones o datos del cliente.

Ejemplo completo de error de esta ruta:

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

TechnicalCode/TechnicalDetail son null si la causa no está acreditada. Con causa conocida se proyecta descripción fija y sanitizada; SecondaryFailure puede indicar fallo adicional de rollback. Network y correlación sirven también en Production; Console no es salida automática del producto.

## 11. Estado que debe conservar el consumidor

operationId original, revision actual y contadores; checkpoint es informativo. Nunca enviar checkpoint como sustituto de expectedRevision. No persistir texto/tokens ni interpretar referencias opacas como permiso. Limpiar datos al cambiar sesión/ámbito/gabinete. Si datos dependen de versiones, invalidar caché al cambiarlas.

## 12. Estados de UI y recuperación

En progreso: accepted/pending/running; pausa: paused; terminal: completed/failed/cancelled. failed requiere revisión administrativa; no lanzar resume automáticamente. Un error de red no prueba que un comando se haya rechazado; usar replay únicamente donde este contrato lo admite. Diferenciar error funcional, falta de permiso y fallo técnico con correlación.

## 13. Ejemplo de consumo TypeScript

Reutiliza los tipos/helper de [cliente-storage.ts](../Contratos/cliente-storage.ts); adaptar la ruta import al proyecto frontend. apiBase, bearerToken y abortController provienen de la configuración/sesión existente. Código de integración ilustrativo; no implica UI compilada ni una prueba ejecutada de consumidor.

```typescript
import { storageRequest, StorageProcessingOperationStatusDto } from "../Contratos/cliente-storage";

const response = await storageRequest<StorageProcessingOperationStatusDto>(
  apiBase, bearerToken, "/operations/11111111111111111111111111111111",
  "GET", undefined, abortController.signal
);
const data = response.data;
// En progreso: accepted/pending/running; pausa: paused; terminal: completed/failed/cancelled. failed requiere revisión administrativa; no lanzar resume automáticamente.
```

## 14. Compatibilidad y restricciones

Endpoint aditivo de SCRUM-453; no cambia contratos anteriores de jobs/almacenamiento. No enviar DTO de respuesta entero como request. Mantener separado permiso administrativo de permiso documental.  No modificar proxy/API URL/JWT para consumir esta ruta si el entorno existente ya está configurado. [Despliegue y recuperación](../Implementacion/Despliegue-Y-Recuperacion.md).

## 15. Trazabilidad y verificación

Controller: DocuArchi.Api, `Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingController.cs`, acción `ConsultarOperacionAsync`. Entrada: `No aplica`; salida: `StorageProcessingOperationStatusDto`. Firma exacta:

```text
ConsultarOperacionAsync(operationId: string, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationStatusDto>>>
```

Requisitos/caso: [UC-02](../02-Modelo-De-Requerimientos.md). Cobertura histórica individual: [E2E-08 y resultados](../Pruebas/Resultados-E2E.md), [matriz E2E](../Pruebas/Matriz-E2E.md), [evidencia runtime](../Evidencias/E2E/resultado.json), [evidencia focal](../Evidencias/backend-264.json). La ejecución histórica usa fixtures sintéticos aislados con proveedores reales; esta separación documental no vuelve a ejecutar HTTP/SQL/OCR ni pruebas UI. [Diccionario de todos los DTOs](../Contratos/Diccionario-De-Campos.md), [contrato general](../05-Contratos-Api.md), [guía del flujo completo](../06-Documento-Tecnico-Frontend.md).

## 16. Diagramas técnicos de este endpoint

[Conjunto propio de cuatro diagramas](Diagramas/08-GET-Operacion/README.md).

| Vista | Documento |
|---|---|
| Caso de uso | [Caso de uso](Diagramas/08-GET-Operacion/01-Casos-De-Uso.md) |
| Secuencia | [Secuencia](Diagramas/08-GET-Operacion/02-Secuencia.md) |
| Estados y decisiones | [Estados y decisiones](Diagramas/08-GET-Operacion/03-Estados.md) |
| Clases y contratos | [Clases y contratos](Diagramas/08-GET-Operacion/04-Clases.md) |

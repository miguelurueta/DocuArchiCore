# Listar intenciones — integración técnica

SCRUM-453 · UC-02 · E2E-04. Documento individual de esta ruta. [Índice de las once integraciones](README.md).

**Endpoint:** `GET /api/document-processing/storage/intents`

## 1. Objetivo y alcance

Mostrar una página de intenciones de extracción dentro de un gabinete administrativo acreditado. La entrega es backend; los ejemplos orientan al consumidor y no instalan una pantalla. Los valores de ejemplo son sintéticos e ilustrativos, no configuración de producción.

## 2. Precondiciones y dependencias

Gabinete canónico del ámbito de sesión; filtros opcionales y página positiva. API publicada con esquema/DI de SCRUM-453, alias firmado configurado y almacenamiento/procesamiento previo SCRUM-450..452 según el flujo. El servidor resuelve base/scope; el cliente no los selecciona. Se permite consultar/administrar configuración con gates de extracción apagados; este endpoint no activa workers por sí solo.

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
| Preparar | Gabinete canónico del ámbito de sesión; filtros opcionales y página positiva. | Identidad/filtros/revisión acreditados según corresponda |
| Ejecutar | Enviar GET a la ruta de este documento | HTTP 200, envelope o rechazo controlado |
| Interpretar | Validar HTTP/success y leer data/diagnostics | Loading de lista → filas o vacío. total positivo con items vacíos puede indicar página fuera de rango; volver a página1. |
| Continuar | gabinete, filtros y paginación; intentId de la selección. Leer revisión actual del detalle antes de recuperar. | [Siguiente contrato del flujo](05-GET-Intencion.md) |

Elegir gabinete/filtros → resetear page=1 → consultar → mostrar items/total → seleccionar intentId → leer detalle actual antes de retry.

## 5. Entradas: path, query y body

| Campo | Ubicación | Tipo | Requerido | Validación/atributos | Significado |
|---|---|---|---|---|---|
| documentId | Query | long? | No; ver valor por defecto/regla condicional | System.ComponentModel.DataAnnotations.RangeAttribute(typeof(long), "1", "9223372036854775807"); System.Text.Json.Serialization.JsonPropertyNameAttribute("documentId") | Documento opcional del gabinete autorizado. |
| gabinete | Query | string? | Sí, presencia explícita | System.ComponentModel.DataAnnotations.RegularExpressionAttribute("\\A[A-Za-z0-9_]{1,80}\\z"); System.ComponentModel.DataAnnotations.RequiredAttribute; System.ComponentModel.DataAnnotations.StringLengthAttribute(80); System.Text.Json.Serialization.JsonPropertyNameAttribute("gabinete") | Gabinete solicitado; el servidor debe acreditarlo dentro de la base autenticada. |
| page | Query | int | No; ver valor por defecto/regla condicional | System.ComponentModel.DataAnnotations.RangeAttribute(1, 2147483647); System.Text.Json.Serialization.JsonPropertyNameAttribute("page") | Página pública contada desde uno. |
| pageSize | Query | int | No; ver valor por defecto/regla condicional | System.ComponentModel.DataAnnotations.RangeAttribute(1, 100); System.Text.Json.Serialization.JsonPropertyNameAttribute("pageSize") | Cantidad máxima de elementos de la página. |
| status | Query | string? | No; ver valor por defecto/regla condicional | System.ComponentModel.DataAnnotations.RegularExpressionAttribute("\\A(waiting_physical_confirmation&#124;ready&#124;paused&#124;dispatched&#124;completed&#124;failed&#124;cancelled&#124;obsolete)\\z"); System.Text.Json.Serialization.JsonPropertyNameAttribute("status") | Estado de intención del catálogo vigente. |

Path params: no aplica.

Body: no aplica. Codificar query con URLSearchParams o storageQuery. Defaults de paginación: page1/pageSize25 cuando existen; batchSize25 cuando existe. gabinete: patrón A-Za-z0-9_ y máximo80. IDs/revisiones long y límites ulong pueden superar precisión JS: validar Number.MAX_SAFE_INTEGER o usar parser sin pérdida, sin cambiar unilateralmente el tipo HTTP.

## 6. Validaciones y reglas de negocio

status filtra estado de intención, no disponibilidad textual ni estado público de operación. Total y página usan el mismo filtro de scope/gabinete. Orden de intención: ID descendente; no exponer snapshot/lease/rutas. DataAnnotations/binding no sustituyen permisos, CAS, validación de perfil ni comprobación física de servidor. Si esta ruta no recibe expectedRevision o idempotencyKey, no añadirlos arbitrariamente.

## 7. Request completo de ejemplo

```http
GET /api/document-processing/storage/intents?gabinete=FACTURA&page=1&pageSize=25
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
| items | System.Collections.Generic.IReadOnlyList<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentSummaryDto> | Intenciones de la página. |
| items[].attempts | int | Intentos de despacho efectivamente registrados. |
| items[].contentVersion | string? | Versión del conjunto confirmado cuando se materializó. |
| items[].createdAt | System.DateTime | Fecha de creación UTC. |
| items[].documentId | long | Documento opcional del gabinete autorizado. |
| items[].extractorVersion | string | Versión del extractor. |
| items[].gabinete | string | Gabinete solicitado; el servidor debe acreditarlo dentro de la base autenticada. |
| items[].intentId | long | Identificador de intención del ámbito autenticado. |
| items[].lastErrorCode | string? | Código público controlado del último fallo, sin detalle crudo. |
| items[].profileVersion | string | Versión del perfil de extracción. |
| items[].revision | long | Revisión usada para concurrencia optimista. |
| items[].status | string | Estado de intención del catálogo vigente. |
| items[].updatedAt | System.DateTime? | Fecha de modificación UTC cuando existe. |
| page | int | Página pública contada desde uno. |
| pageSize | int | Cantidad máxima de elementos de la página. |
| total | long | Total exacto del filtro autorizado. |

Los contadores de paginación de estas APIs están en data cuando el DTO los tiene. meta.Total/Page/PageSize conservan0 de compatibilidad y no son el total de esta consulta. No se entregan snapshots, leases ni rutas físicas.

## 9. Sin datos, asincronía y casos alternos

Ejemplo sin datos o sin extracción (mismo HTTP 200):

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "items": [],
    "page": 1,
    "pageSize": 25,
    "total": 0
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

Esta operación no sustituye el seguimiento de un job de extracción. No disparar retry desde una lectura para fabricar datos.

## 10. Errores y acciones del consumidor

| HTTP | Código funcional | Mensaje contractual | Acción |
|---|---|---|---|
|401|Sin envelope local garantizado|Autenticación global|Renovar sesión por mecanismo existente |
| 400 | STORAGE_PROCESSING_QUERY_INVALID | Revisa el gabinete, los filtros y la consulta; el texto debe tener entre 3 y 200 caracteres. | Corregir petición/configuración según el mensaje |
| 400 | STORAGE_PROCESSING_PAGE_INVALID | Revisa la página y su tamaño; se permiten entre 1 y 100 elementos. | Corregir petición/configuración según el mensaje |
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

TechnicalCode/TechnicalDetail son null si la causa no está acreditada. Con causa conocida se proyecta descripción fija y sanitizada; SecondaryFailure puede indicar fallo adicional de rollback. Network y correlación sirven también en Production; Console no es salida automática del producto.

## 11. Estado que debe conservar el consumidor

gabinete, filtros y paginación; intentId de la selección. Leer revisión actual del detalle antes de recuperar. No persistir texto/tokens ni interpretar referencias opacas como permiso. Limpiar datos al cambiar sesión/ámbito/gabinete. Si datos dependen de versiones, invalidar caché al cambiarlas.

## 12. Estados de UI y recuperación

Loading de lista → filas o vacío. total positivo con items vacíos puede indicar página fuera de rango; volver a página1. Un error de red no prueba que un comando se haya rechazado; usar replay únicamente donde este contrato lo admite. Diferenciar error funcional, falta de permiso y fallo técnico con correlación.

## 13. Ejemplo de consumo TypeScript

Reutiliza los tipos/helper de [cliente-storage.ts](../Contratos/cliente-storage.ts); adaptar la ruta import al proyecto frontend. apiBase, bearerToken y abortController provienen de la configuración/sesión existente. Código de integración ilustrativo; no implica UI compilada ni una prueba ejecutada de consumidor.

```typescript
import { storageRequest, storageQuery, StorageProcessingIntentPageDto } from "../Contratos/cliente-storage";

const response = await storageRequest<StorageProcessingIntentPageDto>(
  apiBase, bearerToken, "/intents" + storageQuery({ gabinete: "FACTURA", page: 1, pageSize: 25 }),
  "GET", undefined, abortController.signal
);
const data = response.data;
// Loading de lista → filas o vacío. total positivo con items vacíos puede indicar página fuera de rango; volver a página1.
```

## 14. Compatibilidad y restricciones

Endpoint aditivo de SCRUM-453; no cambia contratos anteriores de jobs/almacenamiento. No enviar DTO de respuesta entero como request. Mantener separado permiso administrativo de permiso documental.  No modificar proxy/API URL/JWT para consumir esta ruta si el entorno existente ya está configurado. [Despliegue y recuperación](../Implementacion/Despliegue-Y-Recuperacion.md).

## 15. Trazabilidad y verificación

Controller: DocuArchi.Api, `Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingController.cs`, acción `ConsultarIntencionesAsync`. Entrada: `StorageProcessingIntentQueryDto`; salida: `StorageProcessingIntentPageDto`. Firma exacta:

```text
ConsultarIntencionesAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentQueryDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentPageDto>>>
```

Requisitos/caso: [UC-02](../02-Modelo-De-Requerimientos.md). Cobertura histórica individual: [E2E-04 y resultados](../Pruebas/Resultados-E2E.md), [matriz E2E](../Pruebas/Matriz-E2E.md), [evidencia runtime](../Evidencias/E2E/resultado.json), [evidencia focal](../Evidencias/backend-264.json). La ejecución histórica usa fixtures sintéticos aislados con proveedores reales; esta separación documental no vuelve a ejecutar HTTP/SQL/OCR ni pruebas UI. [Diccionario de todos los DTOs](../Contratos/Diccionario-De-Campos.md), [contrato general](../05-Contratos-Api.md), [guía del flujo completo](../06-Documento-Tecnico-Frontend.md).

## 16. Diagramas técnicos de este endpoint

[Conjunto propio de cuatro diagramas](Diagramas/04-GET-Intenciones/README.md).

| Vista | Documento |
|---|---|
| Caso de uso | [Caso de uso](Diagramas/04-GET-Intenciones/01-Casos-De-Uso.md) |
| Secuencia | [Secuencia](Diagramas/04-GET-Intenciones/02-Secuencia.md) |
| Estados y decisiones | [Estados y decisiones](Diagramas/04-GET-Intenciones/03-Estados.md) |
| Clases y contratos | [Clases y contratos](Diagramas/04-GET-Intenciones/04-Clases.md) |

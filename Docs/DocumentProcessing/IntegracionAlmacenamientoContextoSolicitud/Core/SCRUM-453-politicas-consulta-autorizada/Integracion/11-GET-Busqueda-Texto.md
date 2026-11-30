# Buscar texto en gabinete — integración técnica

SCRUM-453 · UC-04 · E2E-11. Documento individual de esta ruta. [Índice de las once integraciones](README.md).

**Endpoint:** `GET /api/document-processing/storage/search`

## 1. Objetivo y alcance

Buscar literalmente y devolver página/total de fragmentos coincidentes autorizados y físicamente vigentes. La entrega es backend; los ejemplos orientan al consumidor y no instalan una pantalla. Los valores de ejemplo son sintéticos e ilustrativos, no configuración de producción.

## 2. Precondiciones y dependencias

Gabinete permitido y query de3..200 caracteres, >=3 después de Trim; documento opcional para reducir alcance. API publicada con esquema/DI de SCRUM-453, alias firmado configurado y almacenamiento/procesamiento previo SCRUM-450..452 según el flujo. El servidor resuelve base/scope; el cliente no los selecciona. La lectura no depende de gates OCR para autorizar ni comprobar vigencia. Requiere permisos, metadatos, fuentes físicas y datos existentes. No activa extracción. Presupuestos por petición (Query): defaults200 documentos,10000 chunks,67108864 bytes de verificación y15s cooperativos; caps999 documentos/10000 chunks/120s, bytes>0. Exceso400 sin resultados parciales. No son medición productiva ni deadline SQL estricto.

## 3. Seguridad, headers y feature flags

Bearer JWT válido, claim IdUsuarioDa positivo y CONSULTA_IMAGEN persistido actual de gabinete/documento. Grupo prevalece sobre usuario, incluido deny; fallback usuario solo sin fila de grupo. Ambigüedad deniega. No es una ACL universal por documento de WF/RA/Solicitud.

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
| Preparar | Gabinete permitido y query de3..200 caracteres, >=3 después de Trim; documento opcional para reducir alcance. | Identidad/filtros/revisión acreditados según corresponda |
| Ejecutar | Enviar GET a la ruta de este documento | HTTP 200, envelope o rechazo controlado |
| Interpretar | Validar HTTP/success y leer data/diagnostics | Loading → coincidencias o vacío; total0 con diagnostics exige aviso de extracción.400 de presupuesto propone documentId/alcance menor. Cambio de gabinete/permiso limpia resultados anteriores. |
| Continuar | Filtros/página y versiones/fragmentReference de la selección. Total cuenta fragmentos, no documentos distintos. No convertir fragmentReference en fileId. | [Siguiente contrato del flujo](10-GET-Texto-Documento.md) |

Elegir gabinete/query → reiniciar page1 → consultar → evaluar diagnostics incluso si total0 → mostrar coincidencias/total → seleccionar documento → GET text con mismo gabinete/ID.

## 5. Entradas: path, query y body

| Campo | Ubicación | Tipo | Requerido | Validación/atributos | Significado |
|---|---|---|---|---|---|
| documentId | Query | long? | No; ver valor por defecto/regla condicional | System.ComponentModel.DataAnnotations.RangeAttribute(typeof(long), "1", "9223372036854775807"); System.Text.Json.Serialization.JsonPropertyNameAttribute("documentId") | Documento opcional que restringe la búsqueda. |
| gabinete | Query | string? | Sí, presencia explícita | System.ComponentModel.DataAnnotations.RegularExpressionAttribute("\\A[A-Za-z0-9_]{1,80}\\z"); System.ComponentModel.DataAnnotations.RequiredAttribute; System.ComponentModel.DataAnnotations.StringLengthAttribute(80); System.Text.Json.Serialization.JsonPropertyNameAttribute("gabinete") | Gabinete solicitado; el servidor debe acreditarlo dentro de la base autenticada. |
| page | Query | int | No; ver valor por defecto/regla condicional | System.ComponentModel.DataAnnotations.RangeAttribute(1, 2147483647); System.Text.Json.Serialization.JsonPropertyNameAttribute("page") | Página pública contada desde uno. |
| pageSize | Query | int | No; ver valor por defecto/regla condicional | System.ComponentModel.DataAnnotations.RangeAttribute(1, 100); System.Text.Json.Serialization.JsonPropertyNameAttribute("pageSize") | Cantidad máxima de elementos de la página. |
| query | Query | string? | Sí, presencia explícita | System.ComponentModel.DataAnnotations.RequiredAttribute; System.ComponentModel.DataAnnotations.StringLengthAttribute(200, MinimumLength = 3); System.Text.Json.Serialization.JsonPropertyNameAttribute("query") | Texto literal; se valida longitud tras quitar espacios exteriores. |

Path params: no aplica.

Body: no aplica. Codificar query con URLSearchParams o storageQuery. Defaults de paginación: page1/pageSize25 cuando existen; batchSize25 cuando existe. gabinete: patrón A-Za-z0-9_ y máximo80. IDs/revisiones long y límites ulong pueden superar precisión JS: validar Number.MAX_SAFE_INTEGER o usar parser sin pérdida, sin cambiar unilateralmente el tipo HTTP.

## 6. Validaciones y reglas de negocio

Reúne candidatos completos dentro del presupuesto, acredita permiso/conjunto y revalida antes de total/página. %, _ y ! son literales; el collation SQL instalado decide equivalencia. Snippet máximo320. Exceso de presupuesto devuelve400 completo, sin página parcial. DataAnnotations/binding no sustituyen permisos, CAS, validación de perfil ni comprobación física de servidor. Si esta ruta no recibe expectedRevision o idempotencyKey, no añadirlos arbitrariamente.

## 7. Request completo de ejemplo

```http
GET /api/document-processing/storage/search?gabinete=FACTURA&query=DOCUARCHI&page=1&pageSize=25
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
| diagnostics | System.Collections.Generic.IReadOnlyList<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextDiagnosticDto> | Diagnósticos de archivos autorizados y vigentes; no convierte una extracción fallida en ausencia de coincidencias. |
| diagnostics[].code | string | Código público controlado de disponibilidad. |
| diagnostics[].documentId | long | Documento opcional que restringe la búsqueda. |
| diagnostics[].logicalFileId | string | Nombre lógico validado, sin directorio físico. |
| diagnostics[].technicalCode | string? | Causa conocida del procesador; null cuando no está acreditada. |
| diagnostics[].technicalDetail | string? | Detalle controlado de la causa, disponible también en Production. |
| diagnostics[].userMessage | string | Mensaje funcional seguro. |
| items | System.Collections.Generic.IReadOnlyList<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingSearchItemDto> | Coincidencias autorizadas vigentes. |
| items[].availability | string | Disponibilidad real; no equivale al número de coincidencias. |
| items[].contentVersion | string | Versión del conjunto confirmado. |
| items[].documentId | long | Documento opcional que restringe la búsqueda. |
| items[].extractorVersion | string | Versión del extractor aplicado. |
| items[].fragmentReference | string | Referencia de fragmento de la extracción exacta. |
| items[].gabinete | string | Gabinete solicitado; el servidor debe acreditarlo dentro de la base autenticada. |
| items[].logicalFileId | string | Nombre lógico validado, sin directorio físico. |
| items[].pageNumber | int? | Página conocida; null cuando el formato no la provee. |
| items[].profileVersion | string | Versión del perfil aplicado. |
| items[].snippet | string | Extracto de hasta 320 caracteres, limitado por el servicio. |
| page | int | Página pública contada desde uno. |
| pageSize | int | Cantidad máxima de elementos de la página. |
| total | long | Total del conjunto autorizado antes de paginar. |

Los contadores de paginación de estas APIs están en data cuando el DTO los tiene. meta.Total/Page/PageSize conservan0 de compatibilidad y no son el total de esta consulta. No se entregan snapshots, leases ni rutas físicas.

## 9. Sin datos, asincronía y casos alternos

Ejemplo sin datos o sin extracción (mismo HTTP 200):

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "diagnostics": [],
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

availability se evalúa separada del estado HTTP: pending/excluded/processing/ready/partial/failed/unsupported/obsolete. diagnostics puede incluir STORAGE_PROCESSING_EXTRACTION_FAILED, ARTIFACT_MISSING, PROCESSOR_JOB_MISSING o DISPATCH_JOB_MISSING (todos con prefijo STORAGE_PROCESSING_). Se muestra userMessage del diagnóstico y solo causa técnica reconocida; causa desconocida=null. Un diagnóstico no cambia success de una consulta válida.

Esta operación no sustituye el seguimiento de un job de extracción. No disparar retry desde una lectura para fabricar datos.

## 10. Errores y acciones del consumidor

| HTTP | Código funcional | Mensaje contractual | Acción |
|---|---|---|---|
|401|Sin envelope local garantizado|Autenticación global|Renovar sesión por mecanismo existente |
| 400 | STORAGE_PROCESSING_QUERY_INVALID | Revisa el gabinete, los filtros y la consulta; el texto debe tener entre 3 y 200 caracteres. | Corregir petición/configuración según el mensaje |
| 400 | STORAGE_PROCESSING_PAGE_INVALID | Revisa la página y su tamaño; se permiten entre 1 y 100 elementos. | Corregir petición/configuración según el mensaje |
| 400 | STORAGE_PROCESSING_QUERY_BUDGET | La consulta supera el presupuesto permitido. Restringe el documento o reduce el alcance e inténtalo nuevamente. | Restringir alcance/documentId |
| 404 | STORAGE_PROCESSING_DOCUMENT_NOT_VISIBLE | El documento o gabinete no está disponible para tu sesión. | Limpiar selección sin revelar existencia ajena |
| 500 | STORAGE_PROCESSING_QUERY_CONFIGURATION_INVALID | La configuración de consulta no está disponible. Contacta al administrador con el identificador de solicitud. | Conservar requestId para soporte |
| 500 | STORAGE_PROCESSING_RECOVERY_PLAN_INVALID | La información de recuperación no está disponible. Contacta al administrador con el identificador de solicitud. | Conservar requestId para soporte |
| 400 | STORAGE_PROCESSING_CLAIMS_REQUIRED | No se pudo acreditar tu sesión. Vuelve a iniciar sesión. | Corregir petición/configuración según el mensaje |
| 500 | STORAGE_PROCESSING_DATABASE_FAILED | No fue posible consultar o registrar la información. Inténtalo nuevamente. | Conservar requestId para soporte |
| 500 | STORAGE_PROCESSING_REQUEST_FAILED | No fue posible completar la operación. Inténtalo nuevamente y, si persiste, comparte el identificador de solicitud. | Conservar requestId para soporte |

Los códigos son del catálogo controlado de esta superficie; otras inconsistencias internas no reconocidas usan fallback500. Valores no enlazables al path pueden no seleccionar la ruta MVC y responder fuera del envelope. Decidir acción por Code; mostrar UserMessage, sin concatenar excepciones o datos del cliente.

Ejemplo completo de error de esta ruta:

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

TechnicalCode/TechnicalDetail son null si la causa no está acreditada. Con causa conocida se proyecta descripción fija y sanitizada; SecondaryFailure puede indicar fallo adicional de rollback. Network y correlación sirven también en Production; Console no es salida automática del producto.

## 11. Estado que debe conservar el consumidor

Filtros/página y versiones/fragmentReference de la selección. Total cuenta fragmentos, no documentos distintos. No convertir fragmentReference en fileId. No persistir texto/tokens ni interpretar referencias opacas como permiso. Limpiar datos al cambiar sesión/ámbito/gabinete. Si datos dependen de versiones, invalidar caché al cambiarlas.

## 12. Estados de UI y recuperación

Loading → coincidencias o vacío; total0 con diagnostics exige aviso de extracción.400 de presupuesto propone documentId/alcance menor. Cambio de gabinete/permiso limpia resultados anteriores. Un error de red no prueba que un comando se haya rechazado; usar replay únicamente donde este contrato lo admite. Diferenciar error funcional, falta de permiso y fallo técnico con correlación.

## 13. Ejemplo de consumo TypeScript

Reutiliza los tipos/helper de [cliente-storage.ts](../Contratos/cliente-storage.ts); adaptar la ruta import al proyecto frontend. apiBase, bearerToken y abortController provienen de la configuración/sesión existente. Código de integración ilustrativo; no implica UI compilada ni una prueba ejecutada de consumidor.

```typescript
import { storageRequest, storageQuery, StorageProcessingSearchPageDto } from "../Contratos/cliente-storage";

const response = await storageRequest<StorageProcessingSearchPageDto>(
  apiBase, bearerToken, "/search" + storageQuery({ gabinete: "FACTURA", query: "DOCUARCHI", page: 1, pageSize: 25 }),
  "GET", undefined, abortController.signal
);
const data = response.data;
// Loading → coincidencias o vacío; total0 con diagnostics exige aviso de extracción.400 de presupuesto propone documentId/alcance menor. Cambio de gabinete/permiso limpia resultados anteriores.
```

## 14. Compatibilidad y restricciones

Endpoint aditivo de SCRUM-453; no cambia contratos anteriores de jobs/almacenamiento. No enviar DTO de respuesta entero como request. Mantener separado permiso administrativo de permiso documental. ACL fina de cada origen debe componerse antes de conteos/página; esta API no la concede. No modificar proxy/API URL/JWT para consumir esta ruta si el entorno existente ya está configurado. [Despliegue y recuperación](../Implementacion/Despliegue-Y-Recuperacion.md).

## 15. Trazabilidad y verificación

Controller: DocuArchi.Api, `Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingController.cs`, acción `BuscarTextoGabineteAsync`. Entrada: `StorageProcessingSearchQueryDto`; salida: `StorageProcessingSearchPageDto`. Firma exacta:

```text
BuscarTextoGabineteAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingSearchQueryDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingSearchPageDto>>>
```

Requisitos/caso: [UC-04](../02-Modelo-De-Requerimientos.md). Cobertura histórica individual: [E2E-11 y resultados](../Pruebas/Resultados-E2E.md), [matriz E2E](../Pruebas/Matriz-E2E.md), [evidencia runtime](../Evidencias/E2E/resultado.json), [evidencia focal](../Evidencias/http-final-34.json). La ejecución histórica usa fixtures sintéticos aislados con proveedores reales; esta separación documental no vuelve a ejecutar HTTP/SQL/OCR ni pruebas UI. [Diccionario de todos los DTOs](../Contratos/Diccionario-De-Campos.md), [contrato general](../05-Contratos-Api.md), [guía del flujo completo](../06-Documento-Tecnico-Frontend.md).

## 16. Diagramas técnicos de este endpoint

[Conjunto propio de cuatro diagramas](Diagramas/11-GET-Busqueda-Texto/README.md).

| Vista | Documento |
|---|---|
| Caso de uso | [Caso de uso](Diagramas/11-GET-Busqueda-Texto/01-Casos-De-Uso.md) |
| Secuencia | [Secuencia](Diagramas/11-GET-Busqueda-Texto/02-Secuencia.md) |
| Estados y decisiones | [Estados y decisiones](Diagramas/11-GET-Busqueda-Texto/03-Estados.md) |
| Clases y contratos | [Clases y contratos](Diagramas/11-GET-Busqueda-Texto/04-Clases.md) |

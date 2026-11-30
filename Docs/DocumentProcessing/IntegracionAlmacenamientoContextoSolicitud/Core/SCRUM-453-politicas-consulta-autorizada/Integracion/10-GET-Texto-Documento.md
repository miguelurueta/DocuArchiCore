# Consultar texto del documento — integración técnica

SCRUM-453 · UC-03 · E2E-10. Documento individual de esta ruta. [Índice de las once integraciones](README.md).

**Endpoint:** `GET /api/document-processing/storage/documents/{documentId}/text`

## 1. Objetivo y alcance

Leer fragmentos de la versión física vigente de un documento con permiso actual, sin solicitar extracción. La entrega es backend; los ejemplos orientan al consumidor y no instalan una pantalla. Los valores de ejemplo son sintéticos e ilustrativos, no configuración de producción.

## 2. Precondiciones y dependencias

Contexto documental con gabinete/documentId, IdUsuarioDa positivo y permiso persistido vigente. Si no se conoce un fileId numérico acreditado de manifiesto, omitirlo. API publicada con esquema/DI de SCRUM-453, alias firmado configurado y almacenamiento/procesamiento previo SCRUM-450..452 según el flujo. El servidor resuelve base/scope; el cliente no los selecciona. La lectura no depende de gates OCR para autorizar ni comprobar vigencia. Requiere permisos, metadatos, fuentes físicas y datos existentes. No activa extracción. Presupuestos por petición (Query): defaults200 documentos,10000 chunks,67108864 bytes de verificación y15s cooperativos; caps999 documentos/10000 chunks/120s, bytes>0. Exceso400 sin resultados parciales. No son medición productiva ni deadline SQL estricto.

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
| Preparar | Contexto documental con gabinete/documentId, IdUsuarioDa positivo y permiso persistido vigente. Si no se conoce un fileId numérico acreditado de manifiesto, omitirlo. | Identidad/filtros/revisión acreditados según corresponda |
| Ejecutar | Enviar GET a la ruta de este documento | HTTP 200, envelope o rechazo controlado |
| Interpretar | Validar HTTP/success y leer data/diagnostics | ready muestra texto; partial muestra fragmentos y aviso; pending/processing permite espera; failed muestra diagnóstico; unsupported/excluded explica ausencia; obsolete elimina texto previo.200 con failed no es error de transporte. |
| Continuar | Gabinete/documentId, versiones y referenceKey junto a fragmentos en memoria. No usar logicalFileId/referenceKey como fileId ni como URL de descarga. | [Siguiente contrato del flujo](11-GET-Busqueda-Texto.md) |

Abrir documento autorizado → consultar texto → evaluar availability y diagnostics → renderizar fragmentos permitidos → cambiar página si corresponde → refrescar de forma acotada mientras pending/processing.

## 5. Entradas: path, query y body

| Campo | Ubicación | Tipo | Requerido | Validación/atributos | Significado |
|---|---|---|---|---|---|
| fileId | Query | long? | No; ver valor por defecto/regla condicional | System.ComponentModel.DataAnnotations.RangeAttribute(typeof(long), "1", "9223372036854775807"); System.Text.Json.Serialization.JsonPropertyNameAttribute("fileId") | Archivo lógico del manifiesto opcional; no es una ruta. |
| gabinete | Query | string? | Sí, presencia explícita | System.ComponentModel.DataAnnotations.RegularExpressionAttribute("\\A[A-Za-z0-9_]{1,80}\\z"); System.ComponentModel.DataAnnotations.RequiredAttribute; System.ComponentModel.DataAnnotations.StringLengthAttribute(80); System.Text.Json.Serialization.JsonPropertyNameAttribute("gabinete") | Gabinete solicitado; el servidor debe acreditarlo dentro de la base autenticada. |
| page | Query | int | No; ver valor por defecto/regla condicional | System.ComponentModel.DataAnnotations.RangeAttribute(1, 2147483647); System.Text.Json.Serialization.JsonPropertyNameAttribute("page") | Página pública contada desde uno. |
| pageSize | Query | int | No; ver valor por defecto/regla condicional | System.ComponentModel.DataAnnotations.RangeAttribute(1, 100); System.Text.Json.Serialization.JsonPropertyNameAttribute("pageSize") | Cantidad máxima de elementos de la página. |

| Path | Tipo | Regla | Fuente para el consumidor |
|---|---|---|---|
| documentId | long positivo | Se acredita dentro del ámbito de sesión | Contexto documental autorizado |

Body: no aplica. Codificar query con URLSearchParams o storageQuery. Defaults de paginación: page1/pageSize25 cuando existen; batchSize25 cuando existe. gabinete: patrón A-Za-z0-9_ y máximo80. IDs/revisiones long y límites ulong pueden superar precisión JS: validar Number.MAX_SAFE_INTEGER o usar parser sin pérdida, sin cambiar unilateralmente el tipo HTTP.

## 6. Validaciones y reglas de negocio

Autoriza y verifica última intención/manifiesto/conjunto, inspecciona sin publicar enlaces y revalida al entregar. OCR apagado no impide leer texto vigente. GET no crea jobs/copias ni marca obsolete. fileId filtra fragmentos pero availability resume el documento; no hay total de fragmentos en esta respuesta. DataAnnotations/binding no sustituyen permisos, CAS, validación de perfil ni comprobación física de servidor. Si esta ruta no recibe expectedRevision o idempotencyKey, no añadirlos arbitrariamente.

## 7. Request completo de ejemplo

```http
GET /api/document-processing/storage/documents/700002/text?gabinete=FACTURA&page=1&pageSize=25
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
| availability | string | Disponibilidad real; no equivale al número de coincidencias. |
| contentVersion | string? | Versión del conjunto confirmado. |
| diagnostics | System.Collections.Generic.IReadOnlyList<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextDiagnosticDto> | Diagnósticos de archivos autorizados y vigentes; no convierte una extracción fallida en ausencia de coincidencias. |
| diagnostics[].code | string | Código público controlado de disponibilidad. |
| diagnostics[].documentId | long | Documento opcional que restringe la búsqueda. |
| diagnostics[].logicalFileId | string | Nombre lógico validado, sin directorio físico. |
| diagnostics[].technicalCode | string? | Causa conocida del procesador; null cuando no está acreditada. |
| diagnostics[].technicalDetail | string? | Detalle controlado de la causa, disponible también en Production. |
| diagnostics[].userMessage | string | Mensaje funcional seguro. |
| documentId | long | Documento opcional que restringe la búsqueda. |
| extractorVersion | string? | Versión del extractor aplicado. |
| fragments | System.Collections.Generic.IReadOnlyList<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextFragmentDto> | Fragmentos seguros de la página cuando están disponibles. |
| fragments[].logicalFileId | string | Nombre lógico validado, sin directorio físico. |
| fragments[].pageNumber | int? | Página conocida; null cuando el formato no la provee. |
| fragments[].referenceKey | string | Referencia opaca de evidencia exacta. |
| fragments[].sequence | int | Secuencia del fragmento dentro del archivo. |
| fragments[].text | string | Contenido del fragmento autorizado. |
| gabinete | string | Gabinete solicitado; el servidor debe acreditarlo dentro de la base autenticada. |
| page | int | Página pública contada desde uno. |
| pageSize | int | Cantidad máxima de elementos de la página. |
| profileVersion | string? | Versión del perfil aplicado. |

Los contadores de paginación de estas APIs están en data cuando el DTO los tiene. meta.Total/Page/PageSize conservan0 de compatibilidad y no son el total de esta consulta. No se entregan snapshots, leases ni rutas físicas.

## 9. Sin datos, asincronía y casos alternos

Ejemplo sin datos o sin extracción (mismo HTTP 200):

```json
{
  "success": true,
  "message": "OK",
  "data": {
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
| 400 | STORAGE_PROCESSING_QUERY_BUDGET | La consulta supera el presupuesto permitido. Restringe el documento o reduce el alcance e inténtalo nuevamente. | Restringir alcance/documentId |
| 404 | STORAGE_PROCESSING_DOCUMENT_NOT_VISIBLE | El documento o gabinete no está disponible para tu sesión. | Limpiar selección sin revelar existencia ajena |
| 404 | STORAGE_PROCESSING_FILE_NOT_FOUND | El archivo solicitado no está disponible en la extracción autorizada. | Limpiar selección sin revelar existencia ajena |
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

TechnicalCode/TechnicalDetail son null si la causa no está acreditada. Con causa conocida se proyecta descripción fija y sanitizada; SecondaryFailure puede indicar fallo adicional de rollback. Network y correlación sirven también en Production; Console no es salida automática del producto.

## 11. Estado que debe conservar el consumidor

Gabinete/documentId, versiones y referenceKey junto a fragmentos en memoria. No usar logicalFileId/referenceKey como fileId ni como URL de descarga. No persistir texto/tokens ni interpretar referencias opacas como permiso. Limpiar datos al cambiar sesión/ámbito/gabinete. Si datos dependen de versiones, invalidar caché al cambiarlas.

## 12. Estados de UI y recuperación

ready muestra texto; partial muestra fragmentos y aviso; pending/processing permite espera; failed muestra diagnóstico; unsupported/excluded explica ausencia; obsolete elimina texto previo.200 con failed no es error de transporte. Un error de red no prueba que un comando se haya rechazado; usar replay únicamente donde este contrato lo admite. Diferenciar error funcional, falta de permiso y fallo técnico con correlación.

## 13. Ejemplo de consumo TypeScript

Reutiliza los tipos/helper de [cliente-storage.ts](../Contratos/cliente-storage.ts); adaptar la ruta import al proyecto frontend. apiBase, bearerToken y abortController provienen de la configuración/sesión existente. Código de integración ilustrativo; no implica UI compilada ni una prueba ejecutada de consumidor.

```typescript
import { storageRequest, storageQuery, StorageProcessingDocumentTextDto } from "../Contratos/cliente-storage";

const response = await storageRequest<StorageProcessingDocumentTextDto>(
  apiBase, bearerToken, "/documents/700002/text" + storageQuery({ gabinete: "FACTURA", page: 1, pageSize: 25 }),
  "GET", undefined, abortController.signal
);
const data = response.data;
// ready muestra texto; partial muestra fragmentos y aviso; pending/processing permite espera; failed muestra diagnóstico; unsupported/excluded explica ausencia; obsolete elimina texto previo.200 con failed no es error de transporte.
```

## 14. Compatibilidad y restricciones

Endpoint aditivo de SCRUM-453; no cambia contratos anteriores de jobs/almacenamiento. No enviar DTO de respuesta entero como request. Mantener separado permiso administrativo de permiso documental. ACL fina de cada origen debe componerse antes de conteos/página; esta API no la concede. No modificar proxy/API URL/JWT para consumir esta ruta si el entorno existente ya está configurado. [Despliegue y recuperación](../Implementacion/Despliegue-Y-Recuperacion.md).

## 15. Trazabilidad y verificación

Controller: DocuArchi.Api, `Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingController.cs`, acción `ConsultarTextoDocumentoAsync`. Entrada: `StorageProcessingTextQueryDto`; salida: `StorageProcessingDocumentTextDto`. Firma exacta:

```text
ConsultarTextoDocumentoAsync(documentId: long, request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingDocumentTextDto>>>
```

Requisitos/caso: [UC-03](../02-Modelo-De-Requerimientos.md). Cobertura histórica individual: [E2E-10 y resultados](../Pruebas/Resultados-E2E.md), [matriz E2E](../Pruebas/Matriz-E2E.md), [evidencia runtime](../Evidencias/E2E/resultado.json), [evidencia focal](../Evidencias/http-final-34.json). La ejecución histórica usa fixtures sintéticos aislados con proveedores reales; esta separación documental no vuelve a ejecutar HTTP/SQL/OCR ni pruebas UI. [Diccionario de todos los DTOs](../Contratos/Diccionario-De-Campos.md), [contrato general](../05-Contratos-Api.md), [guía del flujo completo](../06-Documento-Tecnico-Frontend.md).

## 16. Diagramas técnicos de este endpoint

[Conjunto propio de cuatro diagramas](Diagramas/10-GET-Texto-Documento/README.md).

| Vista | Documento |
|---|---|
| Caso de uso | [Caso de uso](Diagramas/10-GET-Texto-Documento/01-Casos-De-Uso.md) |
| Secuencia | [Secuencia](Diagramas/10-GET-Texto-Documento/02-Secuencia.md) |
| Estados y decisiones | [Estados y decisiones](Diagramas/10-GET-Texto-Documento/03-Estados.md) |
| Clases y contratos | [Clases y contratos](Diagramas/10-GET-Texto-Documento/04-Clases.md) |

# Consultar política — integración técnica

SCRUM-453 · UC-01 · E2E-01. Documento individual de esta ruta. [Índice de las once integraciones](README.md).

**Endpoint:** `GET /api/document-processing/storage/policy`

## 1. Objetivo y alcance

Leer configuración del nivel base o gabinete y obtener la revisión que se utilizará para guardar política o pausa. La entrega es backend; los ejemplos orientan al consumidor y no instalan una pantalla. Los valores de ejemplo son sintéticos e ilustrativos, no configuración de producción.

## 2. Precondiciones y dependencias

Gabinete conocido si se consulta un override; sin gabinete se consulta el nivel base. API publicada con esquema/DI de SCRUM-453, alias firmado configurado y almacenamiento/procesamiento previo SCRUM-450..452 según el flujo. El servidor resuelve base/scope; el cliente no los selecciona. Se permite consultar/administrar configuración con gates de extracción apagados; este endpoint no activa workers por sí solo.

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
| Preparar | Gabinete conocido si se consulta un override; sin gabinete se consulta el nivel base. | Identidad/filtros/revisión acreditados según corresponda |
| Ejecutar | Enviar GET a la ruta de este documento | HTTP 200, envelope o rechazo controlado |
| Interpretar | Validar HTTP/success y leer data/diagnostics | Loading inicial → formulario con valores configurados y efectivos. Un nivel aún ausente es configuración válida por defecto, no una lista vacía. |
| Continuar | revision junto al nivel consultado; baseRevision/cabinetRevision para mostrar de dónde proviene la política. No intercambiar revisiones entre base y gabinete. | [Siguiente contrato del flujo](02-PUT-Politica.md) |

Cargar formulario → consultar este endpoint → mostrar mode y valores efectivos → conservar revision del mismo nivel → enviar PUT policy o PUT pause.

## 5. Entradas: path, query y body

| Campo | Ubicación | Tipo | Requerido | Validación/atributos | Significado |
|---|---|---|---|---|---|
| gabinete | Query | string? | No; ver valor por defecto/regla condicional | System.ComponentModel.DataAnnotations.RegularExpressionAttribute("\\A[A-Za-z0-9_]{1,80}\\z"); System.ComponentModel.DataAnnotations.StringLengthAttribute(80); System.Text.Json.Serialization.JsonPropertyNameAttribute("gabinete") | Gabinete solicitado; el servidor debe acreditarlo dentro de la base autenticada. |

Path params: no aplica.

Body: no aplica. Codificar query con URLSearchParams o storageQuery. Defaults de paginación: page1/pageSize25 cuando existen; batchSize25 cuando existe. gabinete: patrón A-Za-z0-9_ y máximo80. IDs/revisiones long y límites ulong pueden superar precisión JS: validar Number.MAX_SAFE_INTEGER o usar parser sin pérdida, sin cambiar unilateralmente el tipo HTTP.

## 6. Validaciones y reglas de negocio

Mode es el valor configurado; effectiveEnabled/effectivePaused son resultados de herencia. Sin fila previa la revisión es0. Un perfil efectivo roto puede impedir esta consulta; PUT pause permanece disponible con la revisión acreditada por el operador. DataAnnotations/binding no sustituyen permisos, CAS, validación de perfil ni comprobación física de servidor. Si esta ruta no recibe expectedRevision o idempotencyKey, no añadirlos arbitrariamente.

## 7. Request completo de ejemplo

```http
GET /api/document-processing/storage/policy?gabinete=FACTURA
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

| Campo | Tipo/formato | Significado y uso |
|---|---|---|
| baseRevision | long | Revisión de política base considerada. |
| cabinetRevision | long | Revisión de override considerada. |
| effectiveEnabled | bool | Habilitación efectiva de procesamiento. |
| effectivePaused | bool | Pausa operativa efectiva. |
| gabinete | string? | Gabinete solicitado; el servidor debe acreditarlo dentro de la base autenticada. |
| maxBytes | ulong? | Límite positivo de bytes, sujeto a los límites efectivos del perfil. |
| maxPages | int? | Límite positivo de páginas, sujeto al perfil efectivo. |
| mode | string | Modo base enabled/disabled, o override inherit/enabled/disabled. |
| profileKey | string? | Perfil configurado; su existencia y compatibilidad se comprueban en servidor. |
| revision | long | Revisión del nivel consultado. |

Los contadores de paginación de estas APIs están en data cuando el DTO los tiene. meta.Total/Page/PageSize conservan0 de compatibilidad y no son el total de esta consulta. No se entregan snapshots, leases ni rutas físicas.

## 9. Sin datos, asincronía y casos alternos

Si no existe política persistida, respuesta200 con revisión0: modo disabled base o inherit gabinete, valores efectivos según nivel. No asumir que ausencia de fila sea404.

Esta operación no sustituye el seguimiento de un job de extracción. No disparar retry desde una lectura para fabricar datos.

## 10. Errores y acciones del consumidor

| HTTP | Código funcional | Mensaje contractual | Acción |
|---|---|---|---|
|401|Sin envelope local garantizado|Autenticación global|Renovar sesión por mecanismo existente |
| 400 | STORAGE_PROCESSING_POLICY_INVALID | Revisa el modo, el perfil y los límites de la política. | Corregir petición/configuración según el mensaje |
| 500 | STORAGE_PROCESSING_QUERY_CONFIGURATION_INVALID | La configuración de consulta no está disponible. Contacta al administrador con el identificador de solicitud. | Conservar requestId para soporte |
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

TechnicalCode/TechnicalDetail son null si la causa no está acreditada. Con causa conocida se proyecta descripción fija y sanitizada; SecondaryFailure puede indicar fallo adicional de rollback. Network y correlación sirven también en Production; Console no es salida automática del producto.

## 11. Estado que debe conservar el consumidor

revision junto al nivel consultado; baseRevision/cabinetRevision para mostrar de dónde proviene la política. No intercambiar revisiones entre base y gabinete. No persistir texto/tokens ni interpretar referencias opacas como permiso. Limpiar datos al cambiar sesión/ámbito/gabinete. Si datos dependen de versiones, invalidar caché al cambiarlas.

## 12. Estados de UI y recuperación

Loading inicial → formulario con valores configurados y efectivos. Un nivel aún ausente es configuración válida por defecto, no una lista vacía. Un error de red no prueba que un comando se haya rechazado; usar replay únicamente donde este contrato lo admite. Diferenciar error funcional, falta de permiso y fallo técnico con correlación.

## 13. Ejemplo de consumo TypeScript

Reutiliza los tipos/helper de [cliente-storage.ts](../Contratos/cliente-storage.ts); adaptar la ruta import al proyecto frontend. apiBase, bearerToken y abortController provienen de la configuración/sesión existente. Código de integración ilustrativo; no implica UI compilada ni una prueba ejecutada de consumidor.

```typescript
import { storageRequest, storageQuery, StorageProcessingPolicyDto } from "../Contratos/cliente-storage";

const response = await storageRequest<StorageProcessingPolicyDto>(
  apiBase, bearerToken, "/policy" + storageQuery({ gabinete: "FACTURA" }),
  "GET", undefined, abortController.signal
);
const data = response.data;
// Loading inicial → formulario con valores configurados y efectivos. Un nivel aún ausente es configuración válida por defecto, no una lista vacía.
```

## 14. Compatibilidad y restricciones

Endpoint aditivo de SCRUM-453; no cambia contratos anteriores de jobs/almacenamiento. No enviar DTO de respuesta entero como request. Mantener separado permiso administrativo de permiso documental.  No modificar proxy/API URL/JWT para consumir esta ruta si el entorno existente ya está configurado. [Despliegue y recuperación](../Implementacion/Despliegue-Y-Recuperacion.md).

## 15. Trazabilidad y verificación

Controller: DocuArchi.Api, `Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingController.cs`, acción `ConsultarPoliticaAsync`. Entrada: `StorageProcessingPolicyQueryDto`; salida: `StorageProcessingPolicyDto`. Firma exacta:

```text
ConsultarPoliticaAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicyQueryDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicyDto>>>
```

Requisitos/caso: [UC-01](../02-Modelo-De-Requerimientos.md). Cobertura histórica individual: [E2E-01 y resultados](../Pruebas/Resultados-E2E.md), [matriz E2E](../Pruebas/Matriz-E2E.md), [evidencia runtime](../Evidencias/E2E/resultado.json), [evidencia focal](../Evidencias/backend-264.json). La ejecución histórica usa fixtures sintéticos aislados con proveedores reales; esta separación documental no vuelve a ejecutar HTTP/SQL/OCR ni pruebas UI. [Diccionario de todos los DTOs](../Contratos/Diccionario-De-Campos.md), [contrato general](../05-Contratos-Api.md), [guía del flujo completo](../06-Documento-Tecnico-Frontend.md).

## 16. Diagramas técnicos de este endpoint

[Conjunto propio de cuatro diagramas](Diagramas/01-GET-Politica/README.md).

| Vista | Documento |
|---|---|
| Caso de uso | [Caso de uso](Diagramas/01-GET-Politica/01-Casos-De-Uso.md) |
| Secuencia | [Secuencia](Diagramas/01-GET-Politica/02-Secuencia.md) |
| Estados y decisiones | [Estados y decisiones](Diagramas/01-GET-Politica/03-Estados.md) |
| Clases y contratos | [Clases y contratos](Diagramas/01-GET-Politica/04-Clases.md) |

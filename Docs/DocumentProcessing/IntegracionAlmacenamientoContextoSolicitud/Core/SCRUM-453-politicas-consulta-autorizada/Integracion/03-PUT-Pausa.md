# Actualizar pausa operativa — integración técnica

SCRUM-453 · UC-01 · E2E-03. Documento individual de esta ruta. [Índice de las once integraciones](README.md).

**Endpoint:** `PUT /api/document-processing/storage/pause`

## 1. Objetivo y alcance

Pausar o despausar nuevas ejecuciones conservando modo, perfil y límites de la política. La entrega es backend; los ejemplos orientan al consumidor y no instalan una pantalla. Los valores de ejemplo son sintéticos e ilustrativos, no configuración de producción.

## 2. Precondiciones y dependencias

Disponer de la revisión actual del nivel. Si no existe fila, usar0. La revisión se comparte con las escrituras de política de ese nivel. API publicada con esquema/DI de SCRUM-453, alias firmado configurado y almacenamiento/procesamiento previo SCRUM-450..452 según el flujo. El servidor resuelve base/scope; el cliente no los selecciona. Se permite consultar/administrar configuración con gates de extracción apagados; este endpoint no activa workers por sí solo.

## 3. Seguridad, headers y feature flags

Bearer JWT válido, permiso gd.manager.configuracion y actor administrativo UsuarioIdInt resuelto en servidor. Ese permiso no concede lectura del texto.

| Header | Petición | Respuesta/observación |
|---|---|---|
| Authorization | Bearer de la sesión existente, obligatorio |401 global puede llegar sin envelope local |
| Accept | application/json | Respuesta JSON de la superficie seleccionada |
| Content-Type | application/json obligatorio para el body JSON | application/json en respuesta |
| X-Correlation-ID | Opcional; contexto común resuelve un valor seguro | Se devuelve y coincide con meta.RequestId; filtro limita a 1..120 caracteres A-Za-z0-9._:- |
| Location | No se envía como dato del comando | No se añade Location para esta lectura/actualización200 |

No enviar actor, alias, scope, SQL, tabla o ruta física. Query ajena al DTO y propiedades JSON desconocidas se rechazan. No guardar JWT ni contenido documental en logs/localStorage. Flags descritos en la sección 2 son de servidor, no campos de la petición.

## 4. Secuencia de integración

| Paso | Acción del consumidor | Resultado que alimenta el paso siguiente |
|---|---|---|
| Preparar | Disponer de la revisión actual del nivel. Si no existe fila, usar0. La revisión se comparte con las escrituras de política de ese nivel. | Identidad/filtros/revisión acreditados según corresponda |
| Ejecutar | Enviar PUT a la ruta de este documento | HTTP 200, envelope o rechazo controlado |
| Interpretar | Validar HTTP/success y leer data/diagnostics | Loading por botón → banner de pausa efectiva. No mostrar “OCR terminado” por confirmar la pausa.409 exige releer la revisión. |
| Continuar | revision de respuesta y diferencia entre paused configurado y effectivePaused. La pausa base puede mantener efectivo=true aunque gabinete paused=false. | [Siguiente contrato del flujo](01-GET-Politica.md) |

Leer revisión → enviar paused explícito → mostrar paused/effectivePaused → conservar nueva revision. Al despausar, seguir progreso existente si corresponde.

## 5. Entradas: path, query y body

| Campo | Ubicación | Tipo | Requerido | Validación/atributos | Significado |
|---|---|---|---|---|---|
| expectedRevision | Body | long? | Sí, presencia explícita | System.ComponentModel.DataAnnotations.RangeAttribute(typeof(long), "0", "9223372036854775807"); System.ComponentModel.DataAnnotations.RequiredAttribute; System.Text.Json.Serialization.JsonPropertyNameAttribute("expectedRevision") | Revisión observada; cero permite crear una política todavía ausente. |
| gabinete | Body | string? | No; ver valor por defecto/regla condicional | System.ComponentModel.DataAnnotations.RegularExpressionAttribute("\\A[A-Za-z0-9_]{1,80}\\z"); System.ComponentModel.DataAnnotations.StringLengthAttribute(80); System.Text.Json.Serialization.JsonPropertyNameAttribute("gabinete") | Gabinete solicitado; el servidor debe acreditarlo dentro de la base autenticada. |
| paused | Body | bool? | Sí, presencia explícita | System.ComponentModel.DataAnnotations.RequiredAttribute; System.Text.Json.Serialization.JsonPropertyNameAttribute("paused") | Pausa explícita; false también debe enviarse como valor presente. |

Path params: no aplica.

Query: no admitida. El body solo incluye los campos de la tabla, sin propiedades de la respuesta. Defaults de paginación: page1/pageSize25 cuando existen; batchSize25 cuando existe. gabinete: patrón A-Za-z0-9_ y máximo80. IDs/revisiones long y límites ulong pueden superar precisión JS: validar Number.MAX_SAFE_INTEGER o usar parser sin pérdida, sin cambiar unilateralmente el tipo HTTP.

## 6. Validaciones y reglas de negocio

paused=false debe estar presente. No se exige validar perfil/motor para poder detener procesamiento; no activa un backfill masivo al despausar ni interrumpe por fuerza un proveedor ya iniciado. DataAnnotations/binding no sustituyen permisos, CAS, validación de perfil ni comprobación física de servidor. Si esta ruta no recibe expectedRevision o idempotencyKey, no añadirlos arbitrariamente.

## 7. Request completo de ejemplo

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

Los valores del ejemplo se sustituyen por los del contexto actual. Revisión se obtiene del recurso leído; el ejemplo no autoriza usarla en otro nivel/gabinete.

## 8. Response completo de éxito

HTTP 200. Datos públicos con camelCase explícito; envelope conserva success/message/data/meta/errors y meta/error properties PascalCase. message=OK corresponde al éxito de esta petición.

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "gabinete": "FACTURA",
    "paused": true,
    "effectivePaused": true,
    "revision": 4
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
| effectivePaused | bool | Pausa operativa efectiva. |
| gabinete | string? | Gabinete solicitado; el servidor debe acreditarlo dentro de la base autenticada. |
| paused | bool | Pausa explícita; false también debe enviarse como valor presente. |
| revision | long | Revisión del nivel consultado. |

Los contadores de paginación de estas APIs están en data cuando el DTO los tiene. meta.Total/Page/PageSize conservan0 de compatibilidad y no son el total de esta consulta. No se entregan snapshots, leases ni rutas físicas.

## 9. Sin datos, asincronía y casos alternos

Si no existe fila del nivel, expectedRevision=0 permite alta. Éxito devuelve los valores confirmados; no un objeto vacío.

Esta operación no sustituye el seguimiento de un job de extracción. No disparar retry desde una lectura para fabricar datos.

## 10. Errores y acciones del consumidor

| HTTP | Código funcional | Mensaje contractual | Acción |
|---|---|---|---|
|401|Sin envelope local garantizado|Autenticación global|Renovar sesión por mecanismo existente |
| 400 | STORAGE_PROCESSING_PAUSE_INVALID | Indica si deseas pausar el procesamiento y envía la revisión actual de la política. | Corregir petición/configuración según el mensaje |
| 400 | STORAGE_PROCESSING_POLICY_INVALID | Revisa el modo, el perfil y los límites de la política. | Corregir petición/configuración según el mensaje |
| 409 | STORAGE_PROCESSING_REVISION_CONFLICT | La configuración u operación cambió. Actualiza la información antes de intentarlo nuevamente. | Releer/revisar conflicto; no bucle automático |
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

TechnicalCode/TechnicalDetail son null si la causa no está acreditada. Con causa conocida se proyecta descripción fija y sanitizada; SecondaryFailure puede indicar fallo adicional de rollback. Network y correlación sirven también en Production; Console no es salida automática del producto.

## 11. Estado que debe conservar el consumidor

revision de respuesta y diferencia entre paused configurado y effectivePaused. La pausa base puede mantener efectivo=true aunque gabinete paused=false. No persistir texto/tokens ni interpretar referencias opacas como permiso. Limpiar datos al cambiar sesión/ámbito/gabinete. Si datos dependen de versiones, invalidar caché al cambiarlas.

## 12. Estados de UI y recuperación

Loading por botón → banner de pausa efectiva. No mostrar “OCR terminado” por confirmar la pausa.409 exige releer la revisión. Un error de red no prueba que un comando se haya rechazado; usar replay únicamente donde este contrato lo admite. Diferenciar error funcional, falta de permiso y fallo técnico con correlación.

## 13. Ejemplo de consumo TypeScript

Reutiliza los tipos/helper de [cliente-storage.ts](../Contratos/cliente-storage.ts); adaptar la ruta import al proyecto frontend. apiBase, bearerToken y abortController provienen de la configuración/sesión existente. Código de integración ilustrativo; no implica UI compilada ni una prueba ejecutada de consumidor.

```typescript
import { storageRequest, UpdateStorageProcessingPauseRequestDto, StorageProcessingPauseDto } from "../Contratos/cliente-storage";

// Construir una vez por acción; conservar este objeto si se repite tras fallo de red.
const body: UpdateStorageProcessingPauseRequestDto = {
  "gabinete": "FACTURA",
  "paused": true,
  "expectedRevision": 3
};
const response = await storageRequest<StorageProcessingPauseDto>(
  apiBase, bearerToken, "/pause",
  "PUT", body, abortController.signal
);
const data = response.data;
// Loading por botón → banner de pausa efectiva. No mostrar “OCR terminado” por confirmar la pausa.409 exige releer la revisión.
```

## 14. Compatibilidad y restricciones

Endpoint aditivo de SCRUM-453; no cambia contratos anteriores de jobs/almacenamiento. No enviar DTO de respuesta entero como request. Mantener separado permiso administrativo de permiso documental.  No modificar proxy/API URL/JWT para consumir esta ruta si el entorno existente ya está configurado. [Despliegue y recuperación](../Implementacion/Despliegue-Y-Recuperacion.md).

## 15. Trazabilidad y verificación

Controller: DocuArchi.Api, `Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingController.cs`, acción `ActualizarPausaAsync`. Entrada: `UpdateStorageProcessingPauseRequestDto`; salida: `StorageProcessingPauseDto`. Firma exacta:

```text
ActualizarPausaAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.UpdateStorageProcessingPauseRequestDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPauseDto>>>
```

Requisitos/caso: [UC-01](../02-Modelo-De-Requerimientos.md). Cobertura histórica individual: [E2E-03 y resultados](../Pruebas/Resultados-E2E.md), [matriz E2E](../Pruebas/Matriz-E2E.md), [evidencia runtime](../Evidencias/E2E/resultado.json), [evidencia focal](../Evidencias/backend-264.json). La ejecución histórica usa fixtures sintéticos aislados con proveedores reales; esta separación documental no vuelve a ejecutar HTTP/SQL/OCR ni pruebas UI. [Diccionario de todos los DTOs](../Contratos/Diccionario-De-Campos.md), [contrato general](../05-Contratos-Api.md), [guía del flujo completo](../06-Documento-Tecnico-Frontend.md).

## 16. Diagramas técnicos de este endpoint

[Conjunto propio de cuatro diagramas](Diagramas/03-PUT-Pausa/README.md).

| Vista | Documento |
|---|---|
| Caso de uso | [Caso de uso](Diagramas/03-PUT-Pausa/01-Casos-De-Uso.md) |
| Secuencia | [Secuencia](Diagramas/03-PUT-Pausa/02-Secuencia.md) |
| Estados y decisiones | [Estados y decisiones](Diagramas/03-PUT-Pausa/03-Estados.md) |
| Clases y contratos | [Clases y contratos](Diagramas/03-PUT-Pausa/04-Clases.md) |

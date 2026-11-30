# Actualizar política — integración técnica

SCRUM-453 · UC-01 · E2E-02. Documento individual de esta ruta. [Índice de las once integraciones](README.md).

**Endpoint:** `PUT /api/document-processing/storage/policy`

## 1. Objetivo y alcance

Guardar mode, perfil y límites de un nivel con concurrencia optimista y auditoría atómica. La entrega es backend; los ejemplos orientan al consumidor y no instalan una pantalla. Los valores de ejemplo son sintéticos e ilustrativos, no configuración de producción.

## 2. Precondiciones y dependencias

Consultar GET policy del mismo nivel y disponer de perfil/motor válidos si el resultado habilita procesamiento. API publicada con esquema/DI de SCRUM-453, alias firmado configurado y almacenamiento/procesamiento previo SCRUM-450..452 según el flujo. El servidor resuelve base/scope; el cliente no los selecciona. Se permite consultar/administrar configuración con gates de extracción apagados; este endpoint no activa workers por sí solo.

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
| Preparar | Consultar GET policy del mismo nivel y disponer de perfil/motor válidos si el resultado habilita procesamiento. | Identidad/filtros/revisión acreditados según corresponda |
| Ejecutar | Enviar PUT a la ruta de este documento | HTTP 200, envelope o rechazo controlado |
| Interpretar | Validar HTTP/success y leer data/diagnostics | Saving por acción; éxito actualiza revisión/valores efectivos.400 permite corregir campos;409 detiene reenvío automático y pide refrescar la vista. |
| Continuar | revision confirmada para la siguiente escritura. El formulario no debe incrementar revisión localmente ni reenviar toda la respuesta como body. | [Siguiente contrato del flujo](01-GET-Politica.md) |

Leer política → editar → validar formulario → enviar expectedRevision → reemplazar revisión local por la confirmada. Con409 releer y revisar diferencias antes de otra acción.

## 5. Entradas: path, query y body

| Campo | Ubicación | Tipo | Requerido | Validación/atributos | Significado |
|---|---|---|---|---|---|
| expectedRevision | Body | long? | Sí, presencia explícita | System.ComponentModel.DataAnnotations.RangeAttribute(typeof(long), "0", "9223372036854775807"); System.ComponentModel.DataAnnotations.RequiredAttribute; System.Text.Json.Serialization.JsonPropertyNameAttribute("expectedRevision") | Revisión observada; cero permite crear una política todavía ausente. |
| gabinete | Body | string? | No; ver valor por defecto/regla condicional | System.ComponentModel.DataAnnotations.RegularExpressionAttribute("\\A[A-Za-z0-9_]{1,80}\\z"); System.ComponentModel.DataAnnotations.StringLengthAttribute(80); System.Text.Json.Serialization.JsonPropertyNameAttribute("gabinete") | Gabinete solicitado; el servidor debe acreditarlo dentro de la base autenticada. |
| maxBytes | Body | ulong? | No; ver valor por defecto/regla condicional | System.ComponentModel.DataAnnotations.RangeAttribute(typeof(ulong), "1", "18446744073709551615"); System.Text.Json.Serialization.JsonPropertyNameAttribute("maxBytes") | Límite positivo de bytes, sujeto a los límites efectivos del perfil. |
| maxPages | Body | int? | No; ver valor por defecto/regla condicional | System.ComponentModel.DataAnnotations.RangeAttribute(1, 2147483647); System.Text.Json.Serialization.JsonPropertyNameAttribute("maxPages") | Límite positivo de páginas, sujeto al perfil efectivo. |
| mode | Body | string? | Sí, presencia explícita | System.ComponentModel.DataAnnotations.RegularExpressionAttribute("\\A(enabled&#124;disabled&#124;inherit)\\z"); System.ComponentModel.DataAnnotations.RequiredAttribute; System.Text.Json.Serialization.JsonPropertyNameAttribute("mode") | Modo base enabled/disabled, o override inherit/enabled/disabled. |
| profileKey | Body | string? | No; ver valor por defecto/regla condicional | System.ComponentModel.DataAnnotations.RegularExpressionAttribute("\\A\\S(?:.{0,78}\\S)?\\z"); System.ComponentModel.DataAnnotations.StringLengthAttribute(80); System.Text.Json.Serialization.JsonPropertyNameAttribute("profileKey") | Perfil configurado; su existencia y compatibilidad se comprueban en servidor. |

Path params: no aplica.

Query: no admitida. El body solo incluye los campos de la tabla, sin propiedades de la respuesta. Defaults de paginación: page1/pageSize25 cuando existen; batchSize25 cuando existe. gabinete: patrón A-Za-z0-9_ y máximo80. IDs/revisiones long y límites ulong pueden superar precisión JS: validar Number.MAX_SAFE_INTEGER o usar parser sin pérdida, sin cambiar unilateralmente el tipo HTTP.

## 6. Validaciones y reglas de negocio

No es PATCH: mode y expectedRevision son obligatorios; profileKey/maxBytes/maxPages omitidos quedan null en la política deseada y la resolución aplica la herencia correspondiente. Solo paused se conserva de la configuración actual. inherit está prohibido en base. Se valida perfil/motor y límites antes de guardar; CAS/auditoría deciden de nuevo dentro de la persistencia. DataAnnotations/binding no sustituyen permisos, CAS, validación de perfil ni comprobación física de servidor. Si esta ruta no recibe expectedRevision o idempotencyKey, no añadirlos arbitrariamente.

## 7. Request completo de ejemplo

```http
PUT /api/document-processing/storage/policy
Authorization: Bearer <sesión>
Accept: application/json
Content-Type: application/json

{
  "gabinete": "FACTURA",
  "mode": "inherit",
  "profileKey": null,
  "maxBytes": null,
  "maxPages": null,
  "expectedRevision": 2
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
    "mode": "inherit",
    "effectiveEnabled": true,
    "effectivePaused": false,
    "profileKey": "perfil_configurado",
    "revision": 3,
    "baseRevision": 1,
    "cabinetRevision": 3,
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

Si no existe fila del nivel, expectedRevision=0 permite alta. Éxito devuelve los valores confirmados; no un objeto vacío.

Esta operación no sustituye el seguimiento de un job de extracción. No disparar retry desde una lectura para fabricar datos.

## 10. Errores y acciones del consumidor

| HTTP | Código funcional | Mensaje contractual | Acción |
|---|---|---|---|
|401|Sin envelope local garantizado|Autenticación global|Renovar sesión por mecanismo existente |
| 400 | STORAGE_PROCESSING_POLICY_INVALID | Revisa el modo, el perfil y los límites de la política. | Corregir petición/configuración según el mensaje |
| 400 | STORAGE_PROCESSING_BASE_POLICY_INVALID | La política base no puede heredar de otro nivel. Selecciona habilitada o deshabilitada. | Corregir petición/configuración según el mensaje |
| 400 | STORAGE_PROCESSING_PROFILE_INVALID | El perfil o motor seleccionado no está disponible o no admite esos límites. | Corregir petición/configuración según el mensaje |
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

TechnicalCode/TechnicalDetail son null si la causa no está acreditada. Con causa conocida se proyecta descripción fija y sanitizada; SecondaryFailure puede indicar fallo adicional de rollback. Network y correlación sirven también en Production; Console no es salida automática del producto.

## 11. Estado que debe conservar el consumidor

revision confirmada para la siguiente escritura. El formulario no debe incrementar revisión localmente ni reenviar toda la respuesta como body. No persistir texto/tokens ni interpretar referencias opacas como permiso. Limpiar datos al cambiar sesión/ámbito/gabinete. Si datos dependen de versiones, invalidar caché al cambiarlas.

## 12. Estados de UI y recuperación

Saving por acción; éxito actualiza revisión/valores efectivos.400 permite corregir campos;409 detiene reenvío automático y pide refrescar la vista. Un error de red no prueba que un comando se haya rechazado; usar replay únicamente donde este contrato lo admite. Diferenciar error funcional, falta de permiso y fallo técnico con correlación.

## 13. Ejemplo de consumo TypeScript

Reutiliza los tipos/helper de [cliente-storage.ts](../Contratos/cliente-storage.ts); adaptar la ruta import al proyecto frontend. apiBase, bearerToken y abortController provienen de la configuración/sesión existente. Código de integración ilustrativo; no implica UI compilada ni una prueba ejecutada de consumidor.

```typescript
import { storageRequest, UpdateStorageProcessingPolicyRequestDto, StorageProcessingPolicyDto } from "../Contratos/cliente-storage";

// Construir una vez por acción; conservar este objeto si se repite tras fallo de red.
const body: UpdateStorageProcessingPolicyRequestDto = {
  "gabinete": "FACTURA",
  "mode": "inherit",
  "profileKey": null,
  "maxBytes": null,
  "maxPages": null,
  "expectedRevision": 2
};
const response = await storageRequest<StorageProcessingPolicyDto>(
  apiBase, bearerToken, "/policy",
  "PUT", body, abortController.signal
);
const data = response.data;
// Saving por acción; éxito actualiza revisión/valores efectivos.400 permite corregir campos;409 detiene reenvío automático y pide refrescar la vista.
```

## 14. Compatibilidad y restricciones

Endpoint aditivo de SCRUM-453; no cambia contratos anteriores de jobs/almacenamiento. No enviar DTO de respuesta entero como request. Mantener separado permiso administrativo de permiso documental.  No modificar proxy/API URL/JWT para consumir esta ruta si el entorno existente ya está configurado. [Despliegue y recuperación](../Implementacion/Despliegue-Y-Recuperacion.md).

## 15. Trazabilidad y verificación

Controller: DocuArchi.Api, `Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingController.cs`, acción `ActualizarPoliticaAsync`. Entrada: `UpdateStorageProcessingPolicyRequestDto`; salida: `StorageProcessingPolicyDto`. Firma exacta:

```text
ActualizarPoliticaAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.UpdateStorageProcessingPolicyRequestDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicyDto>>>
```

Requisitos/caso: [UC-01](../02-Modelo-De-Requerimientos.md). Cobertura histórica individual: [E2E-02 y resultados](../Pruebas/Resultados-E2E.md), [matriz E2E](../Pruebas/Matriz-E2E.md), [evidencia runtime](../Evidencias/E2E/resultado.json), [evidencia focal](../Evidencias/backend-264.json). La ejecución histórica usa fixtures sintéticos aislados con proveedores reales; esta separación documental no vuelve a ejecutar HTTP/SQL/OCR ni pruebas UI. [Diccionario de todos los DTOs](../Contratos/Diccionario-De-Campos.md), [contrato general](../05-Contratos-Api.md), [guía del flujo completo](../06-Documento-Tecnico-Frontend.md).

## 16. Diagramas técnicos de este endpoint

[Conjunto propio de cuatro diagramas](Diagramas/02-PUT-Politica/README.md).

| Vista | Documento |
|---|---|
| Caso de uso | [Caso de uso](Diagramas/02-PUT-Politica/01-Casos-De-Uso.md) |
| Secuencia | [Secuencia](Diagramas/02-PUT-Politica/02-Secuencia.md) |
| Estados y decisiones | [Estados y decisiones](Diagramas/02-PUT-Politica/03-Estados.md) |
| Clases y contratos | [Clases y contratos](Diagramas/02-PUT-Politica/04-Clases.md) |

# Reanudar operación — integración técnica

SCRUM-453 · UC-02 · E2E-09. Documento individual de esta ruta. [Índice de las once integraciones](README.md).

**Endpoint:** `POST /api/document-processing/storage/operations/{operationId}/resume`

## 1. Objetivo y alcance

Aceptar reanudación recuperable manteniendo operación pública original y checkpoint. La entrega es backend; los ejemplos orientan al consumidor y no instalan una pantalla. Los valores de ejemplo son sintéticos e ilustrativos, no configuración de producción.

## 2. Precondiciones y dependencias

GET operation reciente con revisión actual; recurso paused/failed recuperable y sin lease activo incompatible. Generar una clave propia de esta reanudación. API publicada con esquema/DI de SCRUM-453, alias firmado configurado y almacenamiento/procesamiento previo SCRUM-450..452 según el flujo. El servidor resuelve base/scope; el cliente no los selecciona. La aceptación combina StorageIntegration.Enabled, Dispatch.Enabled y política/pausa. Puede quedar paused; habilitar los gates no significa que este POST haya terminado.

## 3. Seguridad, headers y feature flags

Bearer JWT válido, permiso gd.manager.configuracion y actor administrativo UsuarioIdInt resuelto en servidor. Ese permiso no concede lectura del texto.

| Header | Petición | Respuesta/observación |
|---|---|---|
| Authorization | Bearer de la sesión existente, obligatorio |401 global puede llegar sin envelope local |
| Accept | application/json | Respuesta JSON de la superficie seleccionada |
| Content-Type | application/json obligatorio para el body JSON | application/json en respuesta |
| X-Correlation-ID | Opcional; contexto común resuelve un valor seguro | Se devuelve y coincide con meta.RequestId; filtro limita a 1..120 caracteres A-Za-z0-9._:- |
| Location | No se envía como dato del comando | En202 coincide con data.statusUrl |

No enviar actor, alias, scope, SQL, tabla o ruta física. Query ajena al DTO y propiedades JSON desconocidas se rechazan. No guardar JWT ni contenido documental en logs/localStorage. Flags descritos en la sección 2 son de servidor, no campos de la petición.

## 4. Secuencia de integración

| Paso | Acción del consumidor | Resultado que alimenta el paso siguiente |
|---|---|---|
| Preparar | GET operation reciente con revisión actual; recurso paused/failed recuperable y sin lease activo incompatible. Generar una clave propia de esta reanudación. | Identidad/filtros/revisión acreditados según corresponda |
| Ejecutar | Enviar POST a la ruta de este documento | HTTP 202, envelope o rechazo controlado |
| Interpretar | Validar HTTP/success y leer data/diagnostics | Submitting → vuelve a seguimiento del recurso original.409 obliga a releer; no reiniciar recorrido desde cero ni fabricar nuevo operationId. |
| Continuar | operationId/statusUrl originales, clave/body de la reanudación y nueva revisión obtenida del siguiente GET operation. | [Siguiente contrato del flujo](08-GET-Operacion.md) |

Leer operación → revisar condición de pausa/fallo → enviar revisión/clave →202 con identidad original → seguir consultando mismo statusUrl. Con red incierta repetir body exacto.

## 5. Entradas: path, query y body

| Campo | Ubicación | Tipo | Requerido | Validación/atributos | Significado |
|---|---|---|---|---|---|
| expectedRevision | Body | long? | Sí, presencia explícita | System.ComponentModel.DataAnnotations.RangeAttribute(typeof(long), "1", "9223372036854775807"); System.ComponentModel.DataAnnotations.RequiredAttribute; System.Text.Json.Serialization.JsonPropertyNameAttribute("expectedRevision") | Revisión positiva observada de la intención u operación existente. |
| idempotencyKey | Body | string? | Sí, presencia explícita | System.ComponentModel.DataAnnotations.RequiredAttribute; System.ComponentModel.DataAnnotations.StringLengthAttribute(120, MinimumLength = 1); System.Text.Json.Serialization.JsonPropertyNameAttribute("idempotencyKey") | Clave de repetición administrativa; no concede autorización. |

| Path | Tipo | Regla | Fuente para el consumidor |
|---|---|---|---|
| operationId | string de 32 caracteres hexadecimales minúsculo | Se acredita dentro del ámbito de sesión | operationId/statusUrl recibido en202 |

Query: no admitida. El body solo incluye los campos de la tabla, sin propiedades de la respuesta. Defaults de paginación: page1/pageSize25 cuando existen; batchSize25 cuando existe. gabinete: patrón A-Za-z0-9_ y máximo80. IDs/revisiones long y límites ulong pueden superar precisión JS: validar Number.MAX_SAFE_INTEGER o usar parser sin pérdida, sin cambiar unilateralmente el tipo HTTP.

## 6. Validaciones y reglas de negocio

La revisión es del recurso subyacente expuesta por GET operation, no de la aceptación inicial. Resume crea comando interno privado, comparte transacción y conserva avance. Si gates/política siguen impedidos, puede responder paused sin ejecutar. DataAnnotations/binding no sustituyen permisos, CAS, validación de perfil ni comprobación física de servidor. Si esta ruta no recibe expectedRevision o idempotencyKey, no añadirlos arbitrariamente.

## 7. Request completo de ejemplo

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

Los valores del ejemplo se sustituyen por los del contexto actual. Revisión se obtiene del recurso leído; el ejemplo no autoriza usarla en otro nivel/gabinete. La clave ilustrada debe sustituirse por una clave nueva una vez por acción lógica; conservar clave y body exactos para replay.

## 8. Response completo de éxito

HTTP 202 con Location: /api/document-processing/storage/operations/11111111111111111111111111111111. Datos públicos con camelCase explícito; envelope conserva success/message/data/meta/errors y meta/error properties PascalCase. message=Accepted significa aceptación durable, no fin del procesamiento.

```json
{
  "success": true,
  "message": "Accepted",
  "data": {
    "operationId": "11111111111111111111111111111111",
    "status": "paused",
    "statusUrl": "/api/document-processing/storage/operations/11111111111111111111111111111111"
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
| operationId | string | Identificador público opaco de la operación. |
| status | string | Estado de intención del catálogo vigente. |
| statusUrl | string | Ruta relativa de consulta; coincide con Location. |

Los contadores de paginación de estas APIs están en data cuando el DTO los tiene. meta.Total/Page/PageSize conservan0 de compatibilidad y no son el total de esta consulta. No se entregan snapshots, leases ni rutas físicas.

## 9. Sin datos, asincronía y casos alternos

No hay aceptación vacía: siempre se devuelve operationId/status/statusUrl de la operación confirmada. paused no es una extracción terminada.

Detener la espera del navegador no cancela un comando durable aceptado. No existe endpoint de cancelación en453. Polling se hace con GET operation y backoff acotado, no repitiendo este POST.

## 10. Errores y acciones del consumidor

| HTTP | Código funcional | Mensaje contractual | Acción |
|---|---|---|---|
|401|Sin envelope local garantizado|Autenticación global|Renovar sesión por mecanismo existente |
| 400 | STORAGE_PROCESSING_OPERATION_INVALID | Revisa el identificador, la revisión y los datos de la operación solicitada. | Corregir petición/configuración según el mensaje |
| 404 | STORAGE_PROCESSING_OPERATION_NOT_FOUND | La operación no está disponible en tu ámbito actual. | Limpiar selección sin revelar existencia ajena |
| 404 | STORAGE_PROCESSING_BACKFILL_NOT_FOUND | El recorrido solicitado no está disponible en tu ámbito actual. | Limpiar selección sin revelar existencia ajena |
| 404 | STORAGE_PROCESSING_INTENT_NOT_FOUND | La intención no está disponible en tu ámbito actual. | Limpiar selección sin revelar existencia ajena |
| 409 | STORAGE_PROCESSING_REVISION_CONFLICT | La configuración u operación cambió. Actualiza la información antes de intentarlo nuevamente. | Releer/revisar conflicto; no bucle automático |
| 409 | STORAGE_PROCESSING_RETRY_NOT_RECOVERABLE | Esta extracción no admite el reintento solicitado. Revisa su estado, versión y diagnóstico antes de continuar. | Releer/revisar conflicto; no bucle automático |
| 409 | STORAGE_PROCESSING_OPERATION_CONFLICT | La clave de repetición ya corresponde a una solicitud diferente. Usa una clave nueva para cambiar la operación. | Releer/revisar conflicto; no bucle automático |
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

TechnicalCode/TechnicalDetail son null si la causa no está acreditada. Con causa conocida se proyecta descripción fija y sanitizada; SecondaryFailure puede indicar fallo adicional de rollback. Network y correlación sirven también en Production; Console no es salida automática del producto.

## 11. Estado que debe conservar el consumidor

operationId/statusUrl originales, clave/body de la reanudación y nueva revisión obtenida del siguiente GET operation. No persistir texto/tokens ni interpretar referencias opacas como permiso. Limpiar datos al cambiar sesión/ámbito/gabinete. Si datos dependen de versiones, invalidar caché al cambiarlas.

## 12. Estados de UI y recuperación

Submitting → vuelve a seguimiento del recurso original.409 obliga a releer; no reiniciar recorrido desde cero ni fabricar nuevo operationId. Un error de red no prueba que un comando se haya rechazado; usar replay únicamente donde este contrato lo admite. Diferenciar error funcional, falta de permiso y fallo técnico con correlación.

## 13. Ejemplo de consumo TypeScript

Reutiliza los tipos/helper de [cliente-storage.ts](../Contratos/cliente-storage.ts); adaptar la ruta import al proyecto frontend. apiBase, bearerToken y abortController provienen de la configuración/sesión existente. Código de integración ilustrativo; no implica UI compilada ni una prueba ejecutada de consumidor.

```typescript
import { storageRequest, ResumeStorageProcessingOperationRequestDto, StorageProcessingOperationAcceptedDto } from "../Contratos/cliente-storage";

// Construir una vez por acción; conservar este objeto si se repite tras fallo de red.
const body: ResumeStorageProcessingOperationRequestDto = {
  "expectedRevision": 2,
  "idempotencyKey": crypto.randomUUID()
};
const response = await storageRequest<StorageProcessingOperationAcceptedDto>(
  apiBase, bearerToken, "/operations/11111111111111111111111111111111/resume",
  "POST", body, abortController.signal
);
const data = response.data;
// Submitting → vuelve a seguimiento del recurso original.409 obliga a releer; no reiniciar recorrido desde cero ni fabricar nuevo operationId.
```

## 14. Compatibilidad y restricciones

Endpoint aditivo de SCRUM-453; no cambia contratos anteriores de jobs/almacenamiento. No enviar DTO de respuesta entero como request. Mantener separado permiso administrativo de permiso documental.  No modificar proxy/API URL/JWT para consumir esta ruta si el entorno existente ya está configurado. [Despliegue y recuperación](../Implementacion/Despliegue-Y-Recuperacion.md).

## 15. Trazabilidad y verificación

Controller: DocuArchi.Api, `Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingController.cs`, acción `ReanudarOperacionAsync`. Entrada: `ResumeStorageProcessingOperationRequestDto`; salida: `StorageProcessingOperationAcceptedDto`. Firma exacta:

```text
ReanudarOperacionAsync(operationId: string, request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.ResumeStorageProcessingOperationRequestDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto>>>
```

Requisitos/caso: [UC-02](../02-Modelo-De-Requerimientos.md). Cobertura histórica individual: [E2E-09 y resultados](../Pruebas/Resultados-E2E.md), [matriz E2E](../Pruebas/Matriz-E2E.md), [evidencia runtime](../Evidencias/E2E/resultado.json), [evidencia focal](../Evidencias/backend-264.json). La ejecución histórica usa fixtures sintéticos aislados con proveedores reales; esta separación documental no vuelve a ejecutar HTTP/SQL/OCR ni pruebas UI. [Diccionario de todos los DTOs](../Contratos/Diccionario-De-Campos.md), [contrato general](../05-Contratos-Api.md), [guía del flujo completo](../06-Documento-Tecnico-Frontend.md).

## 16. Diagramas técnicos de este endpoint

[Conjunto propio de cuatro diagramas](Diagramas/09-POST-Reanudar-Operacion/README.md).

| Vista | Documento |
|---|---|
| Caso de uso | [Caso de uso](Diagramas/09-POST-Reanudar-Operacion/01-Casos-De-Uso.md) |
| Secuencia | [Secuencia](Diagramas/09-POST-Reanudar-Operacion/02-Secuencia.md) |
| Estados y decisiones | [Estados y decisiones](Diagramas/09-POST-Reanudar-Operacion/03-Estados.md) |
| Clases y contratos | [Clases y contratos](Diagramas/09-POST-Reanudar-Operacion/04-Clases.md) |

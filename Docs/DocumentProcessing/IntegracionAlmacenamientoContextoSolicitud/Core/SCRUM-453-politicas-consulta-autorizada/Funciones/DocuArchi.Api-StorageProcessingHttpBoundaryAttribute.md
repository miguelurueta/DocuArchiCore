# StorageProcessingHttpBoundaryAttribute

Repo: **DocuArchi.Api**. Ruta: `Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingHttpBoundaryAttribute.cs`.

Frontera local de binding/errores/correlación antes del ModelState automático. No reemplaza autorización global ni fallos anteriores al action.

[Índice](README.md) · [Inventario completo](../04-Funciones.md) · [Contrato HTTP](../05-Contratos-Api.md)

## StorageProcessingHttpBoundaryAttribute..ctor

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingHttpBoundaryAttribute`. Acceso Public.

**Firma exacta:**

```text
.ctor(): No aplica
```

**Responsabilidad:** Ejecuta antes del filtro automático de ModelState de ApiController para conservar el envelope local.

**Validaciones y comportamiento:** Establece únicamente orden -3000 para preceder ModelState automático en esta superficie; no ejecuta IO ni modifica filtros globales.

**Parámetros:** No aplica..

**Retorno:** `No aplica`. No retorna un valor; compone dependencias o el registro con los parámetros declarados.

**Errores/excepciones:** La construcción compone dependencias; no promete acceso a datos ni aceptación HTTP. Fallos de uso se describen en los métodos.

**Dependencias:** Tipos/colaboradores indicados en parámetros y03; sin dependencias de constructor adicionales declaradas para este propietario. Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** Log seguro requestId/stage/operation/code/metaStatus/durationMs/usuarioId; X-Correlation-ID.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs) cubren la pieza a través de sus entradas; no se afirma cobertura individual de cada helper. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``DocuArchi.Api:Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingHttpBoundaryAttribute.cs:DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingHttpBoundaryAttribute.StorageProcessingHttpBoundaryAttribute.ctor()``; hash miembro `8fbef5eb7d1ed8dd9c4f5a87f3ff235f5c2c526015710837a2fa9bec1e9a2af4` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingHttpBoundaryAttribute.CrearRechazo

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingHttpBoundaryAttribute`. Acceso Private.

**Firma exacta:**

```text
CrearRechazo(code: string, requestId: string, stage: string, operation: string, error: System.Exception? = null): Microsoft.AspNetCore.Mvc.ObjectResult
```

**Responsabilidad:** Selecciona status y envelope desde el catálogo controlado sin publicar el texto de la excepción.

**Validaciones y comportamiento:** Construye ObjectResult con el mismo descriptor de status y envelope sanitizado; la excepción interna solo pasa a la factory controlada.

**Parámetros:** code: string, requestId: string, stage: string, operation: string, error: System.Exception? = null.

| Parámetro | Significado real |
|---|---|
| code | Código público del catálogo storage. |
| requestId | Correlación segura de la petición. |
| stage | Etapa HTTP conocida de consulta o comando. |
| operation | Nombre conocido del action. |
| error | Causa interna opcional que se proyecta mediante la factory existente. |

**Retorno:** `Microsoft.AspNetCore.Mvc.ObjectResult`. Respuesta de rechazo serializable también en Production.

**Errores/excepciones:** Los fallos de capas llamadas se propagan hacia la frontera correspondiente, con causa interna preservada. No serializar Exception.Message. Códigos posibles de la clase: STORAGE_PROCESSING_BASE_POLICY_INVALID, STORAGE_PROCESSING_POLICY_INVALID, STORAGE_PROCESSING_PAUSE_INVALID, STORAGE_PROCESSING_BACKFILL_INVALID, STORAGE_PROCESSING_OPERATION_INVALID, STORAGE_PROCESSING_QUERY_INVALID. Esta lista es por clase y no afirma que cada rama se emita desde este método.

**Dependencias:** Tipos/colaboradores indicados en parámetros y03; sin dependencias de constructor adicionales declaradas para este propietario. Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** Log seguro requestId/stage/operation/code/metaStatus/durationMs/usuarioId; X-Correlation-ID.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs) cubren la pieza a través de sus entradas; no se afirma cobertura individual de cada helper. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``DocuArchi.Api:Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingHttpBoundaryAttribute.cs:DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingHttpBoundaryAttribute.CrearRechazo`0(:string,:string,:string,:string,:Exception?)``; hash miembro `b3428427e0b211064e39742c00678ab266294c122e9779b29ca438f3fea72da4` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingHttpBoundaryAttribute.OnActionExecutionAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingHttpBoundaryAttribute`. Acceso Public.

**Firma exacta:**

```text
OnActionExecutionAsync(context: Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext, next: Microsoft.AspNetCore.Mvc.Filters.ActionExecutionDelegate): System.Threading.Tasks.Task
```

**Responsabilidad:** Valida la entrada y proyecta el fallo principal sin registrar ni serializar excepciones crudas.

**Validaciones y comportamiento:** Orden -3000 mantiene envelope ante binding inválido; maneja excepción principal del action y conserva cancelación del cliente. Log correlacionado omite excepción/cuerpo; falla secundaria de logger no reemplaza HTTP.

**Parámetros:** context: Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext, next: Microsoft.AspNetCore.Mvc.Filters.ActionExecutionDelegate.

| Parámetro | Significado real |
|---|---|
| context | Petición autenticada y estado de binding MVC. |
| next | Ejecución del único action solicitado. |

**Retorno:** `System.Threading.Tasks.Task`. Tarea con respuesta HTTP y log correlacionados; la cancelación del cliente conserva su semántica.

**Errores/excepciones:** Binding/query inválidos devuelven400 de catálogo por acción; excepciones del action se traducen con ResolverCodigoPublico. Cancelación del cliente conserva semántica; un logger que falla no reemplaza resultado principal.

**Dependencias:** Tipos/colaboradores indicados en parámetros y03; sin dependencias de constructor adicionales declaradas para este propietario. Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** Log seguro requestId/stage/operation/code/metaStatus/durationMs/usuarioId; X-Correlation-ID.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs) cubren la pieza a través de sus entradas; no se afirma cobertura individual de cada helper. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Microsoft.AspNetCore.Mvc.Filters.ActionFilterAttribute.OnActionExecutionAsync impone nombre y firma del override.

**Trazabilidad semántica histórica:** ``DocuArchi.Api:Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingHttpBoundaryAttribute.cs:DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingHttpBoundaryAttribute.OnActionExecutionAsync`0(:ActionExecutingContext,:ActionExecutionDelegate)``; hash miembro `7c7a8d46c24d8af58063ea686524a97db3fb13f5f197945ceb863c6ca06cc538` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingHttpBoundaryAttribute.ResolverCorrelacion

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingHttpBoundaryAttribute`. Acceso Private.

**Firma exacta:**

```text
ResolverCorrelacion(http: Microsoft.AspNetCore.Http.HttpContext): string
```

**Responsabilidad:** Reutiliza correlación y garantiza el límite de 120 caracteres del registro durable.

**Validaciones y comportamiento:** Reutiliza contexto compartido y valida el límite durable de120 caracteres; actualiza TraceIdentifier/header o genera un identificador seguro nuevo.

**Parámetros:** http: Microsoft.AspNetCore.Http.HttpContext.

| Parámetro | Significado real |
|---|---|
| http | Contexto de la petición. |

**Retorno:** `string`. Correlación segura compartida por respuesta, comando y log.

**Errores/excepciones:** Los fallos de capas llamadas se propagan hacia la frontera correspondiente, con causa interna preservada. No serializar Exception.Message. Códigos posibles de la clase: STORAGE_PROCESSING_BASE_POLICY_INVALID, STORAGE_PROCESSING_POLICY_INVALID, STORAGE_PROCESSING_PAUSE_INVALID, STORAGE_PROCESSING_BACKFILL_INVALID, STORAGE_PROCESSING_OPERATION_INVALID, STORAGE_PROCESSING_QUERY_INVALID. Esta lista es por clase y no afirma que cada rama se emita desde este método.

**Dependencias:** Tipos/colaboradores indicados en parámetros y03; sin dependencias de constructor adicionales declaradas para este propietario. Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** Log seguro requestId/stage/operation/code/metaStatus/durationMs/usuarioId; X-Correlation-ID.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs) cubren la pieza a través de sus entradas; no se afirma cobertura individual de cada helper. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``DocuArchi.Api:Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingHttpBoundaryAttribute.cs:DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingHttpBoundaryAttribute.ResolverCorrelacion`0(:HttpContext)``; hash miembro `baab0bab7e1bdfeeb5026e43d57b34bafa211f9b1afe89d330e4cc10bd83129b` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingHttpBoundaryAttribute.TieneConsultaPermitida

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingHttpBoundaryAttribute`. Acceso Private.

**Firma exacta:**

```text
TieneConsultaPermitida(context: Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext, action: Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor): bool
```

**Responsabilidad:** Rechaza claves query ajenas al DTO público en lugar de aceptar selectores privados ignorados.

**Validaciones y comportamiento:** Contrasta claves query contra propiedades públicas del DTO FromQuery de la ruta; solo devuelve bool y rechaza selectores ignorados de base/ruta/SQL.

**Parámetros:** context: Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext, action: Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor.

| Parámetro | Significado real |
|---|---|
| context | Contexto MVC ya enlazado. |
| action | Metadatos del action y sus parámetros públicos. |

**Retorno:** `bool`. True si todas las claves pertenecen al DTO FromQuery de la ruta.

**Errores/excepciones:** Los fallos de capas llamadas se propagan hacia la frontera correspondiente, con causa interna preservada. No serializar Exception.Message. Códigos posibles de la clase: STORAGE_PROCESSING_BASE_POLICY_INVALID, STORAGE_PROCESSING_POLICY_INVALID, STORAGE_PROCESSING_PAUSE_INVALID, STORAGE_PROCESSING_BACKFILL_INVALID, STORAGE_PROCESSING_OPERATION_INVALID, STORAGE_PROCESSING_QUERY_INVALID. Esta lista es por clase y no afirma que cada rama se emita desde este método.

**Dependencias:** Tipos/colaboradores indicados en parámetros y03; sin dependencias de constructor adicionales declaradas para este propietario. Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** Log seguro requestId/stage/operation/code/metaStatus/durationMs/usuarioId; X-Correlation-ID.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs) cubren la pieza a través de sus entradas; no se afirma cobertura individual de cada helper. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``DocuArchi.Api:Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingHttpBoundaryAttribute.cs:DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingHttpBoundaryAttribute.TieneConsultaPermitida`0(:ActionExecutingContext,:ControllerActionDescriptor)``; hash miembro `3fdedb4436a25ba9572874e0d0b92fe10c47375686e046e5337819fcc99de83a` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

# StorageProcessingController

Repo: **DocuArchi.Api**. Ruta: `Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingController.cs`.

HTTP: once acciones delegan seguridad y operación a los casos de uso; las proyecciones conservan AppResponses/Location.

[Índice](README.md) · [Inventario completo](../04-Funciones.md) · [Contrato HTTP](../05-Contratos-Api.md)

## StorageProcessingController..ctor

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingController`. Acceso Public.

**Firma exacta:**

```text
.ctor(administration: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrationService, queries: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextQueryService): No aplica
```

**Responsabilidad:** Expone administración durable y consulta autorizada del núcleo documental común.

**Validaciones y comportamiento:** Inyecta los dos casos de uso; las acciones delgadas delegan autorización/versión y solo proyectan envelope/Location. XML coincide con ambos parámetros.

**Parámetros:** administration: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrationService, queries: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextQueryService.

| Parámetro | Significado real |
|---|---|
| administration | Casos de uso administrativos con actor y ámbito de servidor. |
| queries | Consulta pura de texto autorizado y vigente. |

**Retorno:** `No aplica`. No retorna un valor; compone dependencias o el registro con los parámetros declarados.

**Errores/excepciones:** Propaga fallos del caso de uso al filtro local; HTTP/códigos por acción en05. No maneja directamente SQL ni extracción.

**Dependencias:** administration: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrationService, queries: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextQueryService Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs) cubren la pieza a través de sus entradas; no se afirma cobertura individual de cada helper. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``DocuArchi.Api:Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingController.cs:DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingController.primary(:IStorageProcessingAdministrationService,:IStorageProcessingTextQueryService)``; hash miembro `76ddd28b7e2147963be131c53c95480a7c45a724cff570dc32bf6e7d3c667fdd` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingController.ActualizarPausaAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingController`. Acceso Public.

**Firma exacta:**

```text
ActualizarPausaAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.UpdateStorageProcessingPauseRequestDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPauseDto>>>
```

**Responsabilidad:** Actualiza la pausa operativa conservando habilitación y perfil.

**Validaciones y comportamiento:** Action nuevo asíncrono en español con ruta explícita y contrato público; delega al caso de uso correspondiente, retorna envelope correlacionado y usa202/Location solo para aceptaciones durables. Auth y filtro locales se aplican por atributos de clase.

**Parámetros:** request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.UpdateStorageProcessingPauseRequestDto, token: System.Threading.CancellationToken.

| Parámetro | Significado real |
|---|---|
| request | Contrato público de entrada sin selectores privados de base o almacenamiento. |
| token | Cancelación de la petición. |

**Retorno:** `System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPauseDto>>>`. Respuesta 200 con envelope y correlación; los fallos usan el catálogo storage.

**Errores/excepciones:** Propaga fallos del caso de uso al filtro local; HTTP/códigos por acción en05. No maneja directamente SQL ni extracción.

**Dependencias:** administration: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrationService, queries: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextQueryService Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``DocuArchi.Api:Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingController.cs:DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingController.ActualizarPausaAsync`0(:UpdateStorageProcessingPauseRequestDto,:CancellationToken)``; hash miembro `b228f1c260606d8ef20c039be1fb30bfc135cd2fe3973cc4c828de4e5d3412ce` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingController.ActualizarPoliticaAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingController`. Acceso Public.

**Firma exacta:**

```text
ActualizarPoliticaAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.UpdateStorageProcessingPolicyRequestDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicyDto>>>
```

**Responsabilidad:** Actualiza política y auditoría con revisión optimista.

**Validaciones y comportamiento:** Action nuevo asíncrono en español con ruta explícita y contrato público; delega al caso de uso correspondiente, retorna envelope correlacionado y usa202/Location solo para aceptaciones durables. Auth y filtro locales se aplican por atributos de clase.

**Parámetros:** request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.UpdateStorageProcessingPolicyRequestDto, token: System.Threading.CancellationToken.

| Parámetro | Significado real |
|---|---|
| request | Contrato público de entrada sin selectores privados de base o almacenamiento. |
| token | Cancelación de la petición. |

**Retorno:** `System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicyDto>>>`. Respuesta 200 con envelope y correlación; los fallos usan el catálogo storage.

**Errores/excepciones:** Propaga fallos del caso de uso al filtro local; HTTP/códigos por acción en05. No maneja directamente SQL ni extracción.

**Dependencias:** administration: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrationService, queries: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextQueryService Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``DocuArchi.Api:Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingController.cs:DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingController.ActualizarPoliticaAsync`0(:UpdateStorageProcessingPolicyRequestDto,:CancellationToken)``; hash miembro `388ee97ebaffb6b9f277105c5109ad120a6f8716a01505c8cf5218b529c75dd3` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingController.BuscarTextoGabineteAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingController`. Acceso Public.

**Firma exacta:**

```text
BuscarTextoGabineteAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingSearchQueryDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingSearchPageDto>>>
```

**Responsabilidad:** Busca literalmente después de autorización y vigencia antes de contar y paginar.

**Validaciones y comportamiento:** Action nuevo asíncrono en español con ruta explícita y contrato público; delega al caso de uso correspondiente, retorna envelope correlacionado y usa202/Location solo para aceptaciones durables. Auth y filtro locales se aplican por atributos de clase.

**Parámetros:** request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingSearchQueryDto, token: System.Threading.CancellationToken.

| Parámetro | Significado real |
|---|---|
| request | Contrato público de entrada sin selectores privados de base o almacenamiento. |
| token | Cancelación de la petición. |

**Retorno:** `System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingSearchPageDto>>>`. Respuesta 200 con envelope y correlación; los fallos usan el catálogo storage.

**Errores/excepciones:** Propaga fallos del caso de uso al filtro local; HTTP/códigos por acción en05. No maneja directamente SQL ni extracción.

**Dependencias:** administration: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrationService, queries: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextQueryService Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingTextQueryServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingTextQueryServiceTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``DocuArchi.Api:Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingController.cs:DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingController.BuscarTextoGabineteAsync`0(:StorageProcessingSearchQueryDto,:CancellationToken)``; hash miembro `9d76480d1206a4139dee061662df462f0d599a278037f22255a92bcffb79649e` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingController.ConsultarIntencionAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingController`. Acceso Public.

**Firma exacta:**

```text
ConsultarIntencionAsync(intentId: long, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentSummaryDto>>>
```

**Responsabilidad:** Consulta una intención sin snapshots ni ubicaciones privadas.

**Validaciones y comportamiento:** Action nuevo asíncrono en español con ruta explícita y contrato público; delega al caso de uso correspondiente, retorna envelope correlacionado y usa202/Location solo para aceptaciones durables. Auth y filtro locales se aplican por atributos de clase.

**Parámetros:** intentId: long, token: System.Threading.CancellationToken.

| Parámetro | Significado real |
|---|---|
| intentId | Identificador positivo de intención en el ámbito autenticado. |
| token | Cancelación de la petición. |

**Retorno:** `System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentSummaryDto>>>`. Respuesta 200 con envelope y correlación; los fallos usan el catálogo storage.

**Errores/excepciones:** Propaga fallos del caso de uso al filtro local; HTTP/códigos por acción en05. No maneja directamente SQL ni extracción.

**Dependencias:** administration: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrationService, queries: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextQueryService Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs), [ StorageProcessingAdministrativeReadTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeReadTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``DocuArchi.Api:Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingController.cs:DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingController.ConsultarIntencionAsync`0(:long,:CancellationToken)``; hash miembro `450a5e59f7fca67a91842b22276b4539d003fcab6f3c2cd8c350ecf036b82e2d` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingController.ConsultarIntencionesAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingController`. Acceso Public.

**Firma exacta:**

```text
ConsultarIntencionesAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentQueryDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentPageDto>>>
```

**Responsabilidad:** Lista intenciones dentro del gabinete administrativo acreditado.

**Validaciones y comportamiento:** Action nuevo asíncrono en español con ruta explícita y contrato público; delega al caso de uso correspondiente, retorna envelope correlacionado y usa202/Location solo para aceptaciones durables. Auth y filtro locales se aplican por atributos de clase.

**Parámetros:** request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentQueryDto, token: System.Threading.CancellationToken.

| Parámetro | Significado real |
|---|---|
| request | Contrato público de entrada sin selectores privados de base o almacenamiento. |
| token | Cancelación de la petición. |

**Retorno:** `System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentPageDto>>>`. Respuesta 200 con envelope y correlación; los fallos usan el catálogo storage.

**Errores/excepciones:** Propaga fallos del caso de uso al filtro local; HTTP/códigos por acción en05. No maneja directamente SQL ni extracción.

**Dependencias:** administration: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrationService, queries: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextQueryService Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingAdministrativeReadTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeReadTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``DocuArchi.Api:Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingController.cs:DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingController.ConsultarIntencionesAsync`0(:StorageProcessingIntentQueryDto,:CancellationToken)``; hash miembro `bfbaba44ec36f8021b3c641cd848724584ef0b180fbadf3e38d8f2d5c49b49b0` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingController.ConsultarOperacionAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingController`. Acceso Public.

**Firma exacta:**

```text
ConsultarOperacionAsync(operationId: string, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationStatusDto>>>
```

**Responsabilidad:** Consulta el estado y contadores del recurso durable original.

**Validaciones y comportamiento:** Action nuevo asíncrono en español con ruta explícita y contrato público; delega al caso de uso correspondiente, retorna envelope correlacionado y usa202/Location solo para aceptaciones durables. Auth y filtro locales se aplican por atributos de clase.

**Parámetros:** operationId: string, token: System.Threading.CancellationToken.

| Parámetro | Significado real |
|---|---|
| operationId | Identificador público opaco de la operación original. |
| token | Cancelación de la petición. |

**Retorno:** `System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationStatusDto>>>`. Respuesta 200 con envelope y correlación; los fallos usan el catálogo storage.

**Errores/excepciones:** Propaga fallos del caso de uso al filtro local; HTTP/códigos por acción en05. No maneja directamente SQL ni extracción.

**Dependencias:** administration: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrationService, queries: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextQueryService Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``DocuArchi.Api:Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingController.cs:DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingController.ConsultarOperacionAsync`0(:string,:CancellationToken)``; hash miembro `cfc081e9182912337ebaac3be8b4a9c9ed08d848d356faeeea9288b93e1b0e7f` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingController.ConsultarPoliticaAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingController`. Acceso Public.

**Firma exacta:**

```text
ConsultarPoliticaAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicyQueryDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicyDto>>>
```

**Responsabilidad:** Consulta la política base o efectiva de un gabinete.

**Validaciones y comportamiento:** Action nuevo asíncrono en español con ruta explícita y contrato público; delega al caso de uso correspondiente, retorna envelope correlacionado y usa202/Location solo para aceptaciones durables. Auth y filtro locales se aplican por atributos de clase.

**Parámetros:** request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicyQueryDto, token: System.Threading.CancellationToken.

| Parámetro | Significado real |
|---|---|
| request | Contrato público de entrada sin selectores privados de base o almacenamiento. |
| token | Cancelación de la petición. |

**Retorno:** `System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicyDto>>>`. Respuesta 200 con envelope y correlación; los fallos usan el catálogo storage.

**Errores/excepciones:** Propaga fallos del caso de uso al filtro local; HTTP/códigos por acción en05. No maneja directamente SQL ni extracción.

**Dependencias:** administration: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrationService, queries: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextQueryService Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``DocuArchi.Api:Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingController.cs:DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingController.ConsultarPoliticaAsync`0(:StorageProcessingPolicyQueryDto,:CancellationToken)``; hash miembro `5d7ca73608a45f2c87bf8d80b59fc2222d8ddeb859afe719f7e194b8d428d338` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingController.ConsultarTextoDocumentoAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingController`. Acceso Public.

**Firma exacta:**

```text
ConsultarTextoDocumentoAsync(documentId: long, request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingDocumentTextDto>>>
```

**Responsabilidad:** Consulta texto vigente con permisos documentales actuales.

**Validaciones y comportamiento:** Action nuevo asíncrono en español con ruta explícita y contrato público; delega al caso de uso correspondiente, retorna envelope correlacionado y usa202/Location solo para aceptaciones durables. Auth y filtro locales se aplican por atributos de clase.

**Parámetros:** documentId: long, request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryDto, token: System.Threading.CancellationToken.

| Parámetro | Significado real |
|---|---|
| documentId | Documento del gabinete acreditado por permisos vigentes. |
| request | Contrato público de entrada sin selectores privados de base o almacenamiento. |
| token | Cancelación de la petición. |

**Retorno:** `System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingDocumentTextDto>>>`. Respuesta 200 con envelope y correlación; los fallos usan el catálogo storage.

**Errores/excepciones:** Propaga fallos del caso de uso al filtro local; HTTP/códigos por acción en05. No maneja directamente SQL ni extracción.

**Dependencias:** administration: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrationService, queries: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextQueryService Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingTextQueryServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingTextQueryServiceTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``DocuArchi.Api:Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingController.cs:DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingController.ConsultarTextoDocumentoAsync`0(:long,:StorageProcessingTextQueryDto,:CancellationToken)``; hash miembro `5630e583025da57ada5c156a94b36c50f0dedb5e06a8e1e143bdb21f28dcdd80` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingController.IniciarBackfillAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingController`. Acceso Public.

**Firma exacta:**

```text
IniciarBackfillAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StartStorageProcessingBackfillRequestDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto>>>
```

**Responsabilidad:** Acepta un backfill del gabinete con checkpoint persistido.

**Validaciones y comportamiento:** Action nuevo asíncrono en español con ruta explícita y contrato público; delega al caso de uso correspondiente, retorna envelope correlacionado y usa202/Location solo para aceptaciones durables. Auth y filtro locales se aplican por atributos de clase.

**Parámetros:** request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StartStorageProcessingBackfillRequestDto, token: System.Threading.CancellationToken.

| Parámetro | Significado real |
|---|---|
| request | Contrato público de entrada sin selectores privados de base o almacenamiento. |
| token | Cancelación de la petición. |

**Retorno:** `System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto>>>`. Aceptación 202 y Location de la operación durable.

**Errores/excepciones:** Propaga fallos del caso de uso al filtro local; HTTP/códigos por acción en05. No maneja directamente SQL ni extracción.

**Dependencias:** administration: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrationService, queries: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextQueryService Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``DocuArchi.Api:Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingController.cs:DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingController.IniciarBackfillAsync`0(:StartStorageProcessingBackfillRequestDto,:CancellationToken)``; hash miembro `e371d527acf8a8e45daaf70339dd90daaeee4fe9c51d5c804d17bd3557d34562` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingController.ProyectarRespuesta

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingController`. Acceso Private.

**Firma exacta:**

```text
ProyectarRespuesta<T>(data: T, message: string): MiApp.DTOs.DTOs.Utilidades.AppResponses<T>
```

**Responsabilidad:** Construye el envelope común de éxito sin alterar el contrato global del serializador.

**Validaciones y comportamiento:** Conserva envelope de éxito, mensaje OK/Accepted y correlación; añade primera causa segura de diagnostics para consulta textual sin convertir fallo asíncrono en fallo del GET.

**Parámetros:** data: T, message: string.

| Parámetro | Significado real |
|---|---|
| data | Resultado seguro del caso de uso. |
| message | Mensaje contractual OK o Accepted. |

**Retorno:** `MiApp.DTOs.DTOs.Utilidades.AppResponses<T>`. Envelope con el mismo requestId del comando y del log.

**Errores/excepciones:** Propaga fallos del caso de uso al filtro local; HTTP/códigos por acción en05. No maneja directamente SQL ni extracción.

**Dependencias:** administration: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrationService, queries: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextQueryService Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs) cubren la pieza a través de sus entradas; no se afirma cobertura individual de cada helper. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``DocuArchi.Api:Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingController.cs:DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingController.ProyectarRespuesta`1(:T,:string)``; hash miembro `d41a505b086874ccbd05bb8b17d84928c998ab97e776071bf921f055bb26f692` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingController.ReanudarOperacionAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingController`. Acceso Public.

**Firma exacta:**

```text
ReanudarOperacionAsync(operationId: string, request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.ResumeStorageProcessingOperationRequestDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto>>>
```

**Responsabilidad:** Acepta reanudación conservando identidad pública y checkpoint.

**Validaciones y comportamiento:** Action nuevo asíncrono en español con ruta explícita y contrato público; delega al caso de uso correspondiente, retorna envelope correlacionado y usa202/Location solo para aceptaciones durables. Auth y filtro locales se aplican por atributos de clase.

**Parámetros:** operationId: string, request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.ResumeStorageProcessingOperationRequestDto, token: System.Threading.CancellationToken.

| Parámetro | Significado real |
|---|---|
| operationId | Identificador público opaco de la operación original. |
| request | Contrato público de entrada sin selectores privados de base o almacenamiento. |
| token | Cancelación de la petición. |

**Retorno:** `System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto>>>`. Aceptación 202 y Location de la operación durable.

**Errores/excepciones:** Propaga fallos del caso de uso al filtro local; HTTP/códigos por acción en05. No maneja directamente SQL ni extracción.

**Dependencias:** administration: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrationService, queries: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextQueryService Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``DocuArchi.Api:Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingController.cs:DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingController.ReanudarOperacionAsync`0(:string,:ResumeStorageProcessingOperationRequestDto,:CancellationToken)``; hash miembro `c2eeca1345ea63769466ed6bfd6750054a7538eda7b096309eb5a8d39161795b` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingController.SolicitarReintentoIntencionAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingController`. Acceso Public.

**Firma exacta:**

```text
SolicitarReintentoIntencionAsync(intentId: long, request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.RetryStorageProcessingIntentRequestDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto>>>
```

**Responsabilidad:** Acepta reintento durable sin ejecutar OCR dentro de HTTP.

**Validaciones y comportamiento:** Action nuevo asíncrono en español con ruta explícita y contrato público; delega al caso de uso correspondiente, retorna envelope correlacionado y usa202/Location solo para aceptaciones durables. Auth y filtro locales se aplican por atributos de clase.

**Parámetros:** intentId: long, request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.RetryStorageProcessingIntentRequestDto, token: System.Threading.CancellationToken.

| Parámetro | Significado real |
|---|---|
| intentId | Identificador positivo de intención en el ámbito autenticado. |
| request | Contrato público de entrada sin selectores privados de base o almacenamiento. |
| token | Cancelación de la petición. |

**Retorno:** `System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto>>>`. Aceptación 202 y Location de la operación durable.

**Errores/excepciones:** Propaga fallos del caso de uso al filtro local; HTTP/códigos por acción en05. No maneja directamente SQL ni extracción.

**Dependencias:** administration: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrationService, queries: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextQueryService Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``DocuArchi.Api:Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingController.cs:DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingController.SolicitarReintentoIntencionAsync`0(:long,:RetryStorageProcessingIntentRequestDto,:CancellationToken)``; hash miembro `cfd0582dc0c400ce19be2d6bd94d2b2e7ecfd3d5ce0cc770f948b21f29c85623` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

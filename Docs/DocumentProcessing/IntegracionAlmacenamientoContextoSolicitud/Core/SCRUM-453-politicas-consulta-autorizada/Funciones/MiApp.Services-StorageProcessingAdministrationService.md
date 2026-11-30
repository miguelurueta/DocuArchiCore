# StorageProcessingAdministrationService

Repo: **MiApp.Services**. Ruta: `Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrationService.cs`.

Administración: autorización antes de scope/datos; política/pausa con CAS y comandos durables sin proveedor en HTTP.

[Índice](README.md) · [Inventario completo](../04-Funciones.md) · [Contrato HTTP](../05-Contratos-Api.md)

## IStorageProcessingAdministrationService.ActualizarPausaAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrationService`. Acceso Public.

**Firma exacta:**

```text
ActualizarPausaAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.UpdateStorageProcessingPauseRequestDto, requestId: string, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPauseDto>
```

**Responsabilidad:** Actualiza solo la pausa operativa sin exigir un motor válido para detener el procesamiento.

**Validaciones y comportamiento:** Cambia solo Paused con auditoría/revisión y conserva configuración anterior; no exige motor válido para detener procesamiento. Respuesta expresa pausa efectiva de base/override.

**Parámetros:** request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.UpdateStorageProcessingPauseRequestDto, requestId: string, token: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| request | Petición validada con los campos públicos del caso de uso. |
| requestId | Correlación de la petición original. |
| token | Cancelación de la operación. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPauseDto>`. Pausa configurada, pausa efectiva y revisión confirmada.

**Errores/excepciones:** ADMIN_REQUIRED(403), contrato inválido400 y REVISION_CONFLICT(409) del SaveAsync. No exige validar perfil/motor para permitir pausa; conserva errores de scope/DB.

**Dependencias:** Tipos/colaboradores indicados en parámetros y03; sin dependencias de constructor adicionales declaradas para este propietario. Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrationService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrationService.ActualizarPausaAsync`0(:UpdateStorageProcessingPauseRequestDto,:string,:CancellationToken)``; hash miembro `d70b09dca0e792a296150167975ff80d13bb8300ec20a2fd1aba6b34c5de4ee8` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## IStorageProcessingAdministrationService.ActualizarPoliticaAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrationService`. Acceso Public.

**Firma exacta:**

```text
ActualizarPoliticaAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.UpdateStorageProcessingPolicyRequestDto, requestId: string, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicyDto>
```

**Responsabilidad:** Valida perfil y límites antes de guardar política y auditoría mediante revisión optimista.

**Validaciones y comportamiento:** Valida presencia, revisión, herencia, perfil y límites antes de SaveAsync; guarda actor/correlación de servidor y no realiza lecturas que puedan convertir un commit exitoso en error posterior.

**Parámetros:** request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.UpdateStorageProcessingPolicyRequestDto, requestId: string, token: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| request | Petición validada con los campos públicos del caso de uso. |
| requestId | Correlación de la petición original. |
| token | Cancelación de la operación. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicyDto>`. Política persistida y efectiva; un conflicto no produce auditoría de éxito.

**Errores/excepciones:** POLICY_INVALID/BASE_POLICY_INVALID/PROFILE_INVALID(400); REVISION_CONFLICT(409) en precheck o SaveAsync sin auditoría ganadora; ADMIN_REQUIRED(403); errores de identidad/configuración/DB conforme05.

**Dependencias:** Tipos/colaboradores indicados en parámetros y03; sin dependencias de constructor adicionales declaradas para este propietario. Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrationService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrationService.ActualizarPoliticaAsync`0(:UpdateStorageProcessingPolicyRequestDto,:string,:CancellationToken)``; hash miembro `21f78c9012317783d2bea3e4d3ae33ba87f5f898d32aebe2f29a83eff6095233` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## IStorageProcessingAdministrationService.ConsultarIntencionAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrationService`. Acceso Public.

**Firma exacta:**

```text
ConsultarIntencionAsync(intentId: long, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentSummaryDto>
```

**Responsabilidad:** Consulta una intención visible en el ámbito administrativo.

**Validaciones y comportamiento:** Exige administrador y scope servidor, consulta intención visible, acredita gabinete y proyecta contrato seguro; ausencia produce 404 en lugar de retorno null.

**Parámetros:** intentId: long, token: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| intentId | Identificador positivo de intención. |
| token | Cancelación de la operación. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentSummaryDto>`. Detalle público seguro o rechazo si no es visible.

**Errores/excepciones:** INTENT_INVALID(400), INTENT_NOT_FOUND(404) en scope actual, ADMIN_REQUIRED(403), gabinete no acreditado404 y datos500.

**Dependencias:** Tipos/colaboradores indicados en parámetros y03; sin dependencias de constructor adicionales declaradas para este propietario. Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs), [ StorageProcessingAdministrativeReadTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeReadTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrationService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrationService.ConsultarIntencionAsync`0(:long,:CancellationToken)``; hash miembro `54af52cbaa8b6bcfb946ae193c9aea477995076fea2465b46494979dca693328` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## IStorageProcessingAdministrationService.ConsultarIntencionesAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrationService`. Acceso Public.

**Firma exacta:**

```text
ConsultarIntencionesAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentQueryDto, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentPageDto>
```

**Responsabilidad:** Consulta intenciones por gabinete con filtros y paginación acotada.

**Validaciones y comportamiento:** Exige administrador, valida filtros/página, acredita gabinete y proyecta página interna sin snapshots ni scope; no confunde esta administración con permiso de texto.

**Parámetros:** request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentQueryDto, token: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| request | Petición validada con los campos públicos del caso de uso. |
| token | Cancelación de la operación. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentPageDto>`. Página sin scopes, snapshots ni ubicaciones privadas.

**Errores/excepciones:** ADMIN_REQUIRED(403), QUERY_INVALID/PAGE_INVALID(400), gabinete404 o datos500. El retorno vacío es una página válida, no una excepción.

**Dependencias:** Tipos/colaboradores indicados en parámetros y03; sin dependencias de constructor adicionales declaradas para este propietario. Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingAdministrativeReadTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeReadTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrationService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrationService.ConsultarIntencionesAsync`0(:StorageProcessingIntentQueryDto,:CancellationToken)``; hash miembro `619eec75643b5bdfc1728c0f45df5c23b643569dce390d1e2230f5aa23245df4` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## IStorageProcessingAdministrationService.ConsultarOperacionAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrationService`. Acceso Public.

**Firma exacta:**

```text
ConsultarOperacionAsync(operationId: string, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationStatusDto>
```

**Responsabilidad:** Proyecta el estado actual del recurso durable sin exponer comandos internos de reanudación.

**Validaciones y comportamiento:** Lee el recurso original del ámbito, oculta comandos resume privados y proyecta revisión/contadores/fechas/checkpoint opaco. No publica payload canónico ni scope.

**Parámetros:** operationId: string, token: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| operationId | Identificador público opaco de la operación original. |
| token | Cancelación de la operación. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationStatusDto>`. Estado y contadores con checkpoint opaco del recurso original.

**Errores/excepciones:** OPERATION_INVALID(400), OPERATION_NOT_FOUND/BACKFILL_NOT_FOUND/INTENT_NOT_FOUND(404), ADMIN_REQUIRED(403). Comando privado resume devuelve404; no se expone como operación nueva.

**Dependencias:** Tipos/colaboradores indicados en parámetros y03; sin dependencias de constructor adicionales declaradas para este propietario. Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrationService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrationService.ConsultarOperacionAsync`0(:string,:CancellationToken)``; hash miembro `18be39b02a7a2a47af9f6d1f5e626bd8b691101195b768ee303b17ffd7d544e6` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## IStorageProcessingAdministrationService.ConsultarPoliticaAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrationService`. Acceso Public.

**Firma exacta:**

```text
ConsultarPoliticaAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicyQueryDto, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicyDto>
```

**Responsabilidad:** Consulta configuración y política efectiva en el ámbito administrativo acreditado.

**Validaciones y comportamiento:** Exige administrador, resuelve ámbito servidor y gabinete, consulta base/override y valida perfil/motor para proyectar política segura; configuración persistida inválida se distingue de entrada inválida.

**Parámetros:** request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicyQueryDto, token: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| request | Petición validada con los campos públicos del caso de uso. |
| token | Cancelación de la operación. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicyDto>`. Política segura con las revisiones base y de gabinete.

**Errores/excepciones:** ADMIN_REQUIRED(403) antes de datos; contrato inválido400; gabinete no acreditado404; perfil efectivo inválido se traduce a QUERY_CONFIGURATION_INVALID(500); causas DB se preservan.

**Dependencias:** Tipos/colaboradores indicados en parámetros y03; sin dependencias de constructor adicionales declaradas para este propietario. Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrationService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrationService.ConsultarPoliticaAsync`0(:StorageProcessingPolicyQueryDto,:CancellationToken)``; hash miembro `8e3126a4bcfeb137c757f07fdadbf7f8a17fc7b92f94745e67af26782872de66` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## IStorageProcessingAdministrationService.IniciarBackfillAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrationService`. Acceso Public.

**Firma exacta:**

```text
IniciarBackfillAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StartStorageProcessingBackfillRequestDto, requestId: string, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto>
```

**Responsabilidad:** Registra operación y backfill existentes de forma atómica bajo el actor del servidor.

**Validaciones y comportamiento:** Valida petición y actor del servidor, resuelve gabinete y llama alta atómica existente con gate efectivo; devuelve aceptación con referencia durable.

**Parámetros:** request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StartStorageProcessingBackfillRequestDto, requestId: string, token: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| request | Petición validada con los campos públicos del caso de uso. |
| requestId | Correlación de la petición original. |
| token | Cancelación de la operación. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto>`. Aceptación durable que conserva la pausa y no crea jobs en HTTP.

**Errores/excepciones:** BACKFILL_INVALID(400), ADMIN_REQUIRED(403), gabinete no resuelto404, OPERATION_CONFLICT(409) por payload distinto; falla de DB500 sin aceptar una operación a medias.

**Dependencias:** Tipos/colaboradores indicados en parámetros y03; sin dependencias de constructor adicionales declaradas para este propietario. Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrationService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrationService.IniciarBackfillAsync`0(:StartStorageProcessingBackfillRequestDto,:string,:CancellationToken)``; hash miembro `3e54cb1d8ead3f7ff0864b087f46022643479b2e096a183d2d415fa3a398c89c` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## IStorageProcessingAdministrationService.ReanudarOperacionAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrationService`. Acceso Public.

**Firma exacta:**

```text
ReanudarOperacionAsync(operationId: string, request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.ResumeStorageProcessingOperationRequestDto, requestId: string, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto>
```

**Responsabilidad:** Recupera replay o acepta la reanudación sin sustituir la identidad pública ni el checkpoint original.

**Validaciones y comportamiento:** Autoriza operación original, recupera replay antes de verificar versión y solicita transición atómica; Location e identidad corresponden al recurso original.

**Parámetros:** operationId: string, request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.ResumeStorageProcessingOperationRequestDto, requestId: string, token: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| operationId | Identificador público opaco de la operación original. |
| request | Petición validada con los campos públicos del caso de uso. |
| requestId | Correlación de la petición original. |
| token | Cancelación de la operación. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto>`. Aceptación enlazada a la operación original.

**Errores/excepciones:** OPERATION_INVALID(400), recurso404, ADMIN_REQUIRED(403), REVISION_CONFLICT/RETRY_NOT_RECOVERABLE/OPERATION_CONFLICT(409); lease/estado/payload se acreditan de nuevo dentro de la transacción.

**Dependencias:** Tipos/colaboradores indicados en parámetros y03; sin dependencias de constructor adicionales declaradas para este propietario. Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrationService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrationService.ReanudarOperacionAsync`0(:string,:ResumeStorageProcessingOperationRequestDto,:string,:CancellationToken)``; hash miembro `e1e3a19814541f733118d592ba8f432a789d398f18ab3d67c406d3621a2dd058` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## IStorageProcessingAdministrationService.SolicitarReintentoIntencionAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrationService`. Acceso Public.

**Firma exacta:**

```text
SolicitarReintentoIntencionAsync(intentId: long, request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.RetryStorageProcessingIntentRequestDto, requestId: string, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto>
```

**Responsabilidad:** Recupera replay equivalente o verifica la versión antes de aceptar un reintento durable.

**Validaciones y comportamiento:** Autoriza administración y consulta replay antes de verificar conjunto; un comando nuevo requiere versión pura vigente y registro/transición atómicos. No ejecuta OCR desde HTTP.

**Parámetros:** intentId: long, request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.RetryStorageProcessingIntentRequestDto, requestId: string, token: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| intentId | Identificador positivo de intención. |
| request | Petición validada con los campos públicos del caso de uso. |
| requestId | Correlación de la petición original. |
| token | Cancelación de la operación. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto>`. Identidad original en replay o nueva aceptación sin ejecución de OCR.

**Errores/excepciones:** OPERATION_INVALID(400), INTENT_NOT_FOUND(404), RETRY_NOT_RECOVERABLE/REVISION_CONFLICT/OPERATION_CONFLICT(409), ADMIN_REQUIRED(403); versión no acreditada rechaza antes de nuevo registro; replay equivalente puede responder sin nueva comprobación física.

**Dependencias:** Tipos/colaboradores indicados en parámetros y03; sin dependencias de constructor adicionales declaradas para este propietario. Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrationService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrationService.SolicitarReintentoIntencionAsync`0(:long,:RetryStorageProcessingIntentRequestDto,:string,:CancellationToken)``; hash miembro `7faa7c85fd0caf1a8acf4377dc4104e34853d3e3031eb28006bb98129a62a3c8` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingAdministrationService..ctor

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService`. Acceso Public.

**Firma exacta:**

```text
.ctor(currentUser: MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService, connections: MiApp.Repository.Repositorio.DataAccess.IDbConnectionFactory, settings: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOptions>, dispatchSettings: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingDispatchOptions>, identities: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIdentityResolver, policies: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyRepository, policyResolver: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyResolver, reads: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeReadRepository, operations: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeOperationRepository, backfills: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingBackfillRepository, versions: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextVersionService): No aplica
```

**Responsabilidad:** Coordina administración autenticada y comandos atómicos reutilizando el motor existente.

**Validaciones y comportamiento:** Inyecta sesión/conexiones/opciones, identidad, política, lecturas/comandos/backfill y versión pura; cada param XML corresponde a su dependencia y la construcción no ejecuta operaciones.

**Parámetros:** currentUser: MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService, connections: MiApp.Repository.Repositorio.DataAccess.IDbConnectionFactory, settings: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOptions>, dispatchSettings: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingDispatchOptions>, identities: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIdentityResolver, policies: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyRepository, policyResolver: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyResolver, reads: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeReadRepository, operations: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeOperationRepository, backfills: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingBackfillRepository, versions: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextVersionService.

| Parámetro | Significado real |
|---|---|
| currentUser | Sesión firmada y permiso administrativo. |
| connections | Catálogo de alias configurados. |
| settings | Ámbitos y gate de integración del servidor. |
| dispatchSettings | Gate de despacho del servidor. |
| identities | Resolvedor existente de gabinete canónico. |
| policies | Persistencia de política y auditoría optimista. |
| policyResolver | Resolvedor existente de herencia y límites. |
| reads | Lecturas de intención, perfil y motor del ámbito. |
| operations | Registro transaccional de comandos y replay. |
| backfills | Estado y checkpoint del backfill existente. |
| versions | Verificación pura del conjunto físico, independiente de flags. |

**Retorno:** `No aplica`. No retorna un valor; compone dependencias o el registro con los parámetros declarados.

**Errores/excepciones:** La construcción compone dependencias; no promete acceso a datos ni aceptación HTTP. Fallos de uso se describen en los métodos.

**Dependencias:** currentUser: MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService, connections: MiApp.Repository.Repositorio.DataAccess.IDbConnectionFactory, settings: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOptions>, dispatchSettings: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingDispatchOptions>, identities: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIdentityResolver, policies: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyRepository, policyResolver: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyResolver, reads: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeReadRepository, operations: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeOperationRepository, backfills: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingBackfillRepository, versions: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextVersionService Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs) cubren la pieza a través de sus entradas; no se afirma cobertura individual de cada helper. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrationService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService.primary(:ICurrentUserService,:IDbConnectionFactory,:IOptions<StorageProcessingOptions>,:IOptions<StorageProcessingDispatchOptions>,:IStorageProcessingIdentityResolver,:IStorageProcessingPolicyRepository,:IStorageProcessingPolicyResolver,:IStorageProcessingAdministrativeReadRepository,:IStorageProcessingAdministrativeOperationRepository,:IStorageProcessingBackfillRepository,:IStorageProcessingTextVersionService)``; hash miembro `afb2e390e6dff0b542da52aadf1bcfa8f1b737dca53c85ee17f0eda4f905ee0e` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingAdministrationService.AcreditarAdministrador

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService`. Acceso Private.

**Firma exacta:**

```text
AcreditarAdministrador(): int
```

**Responsabilidad:** Exige el permiso administrativo y obtiene el actor firmado de la sesión.

**Validaciones y comportamiento:** Exige gd.manager.configuracion antes de resolver datos y retorna UsuarioIdInt acreditado; no lo usa como identidad DA de lectura.

**Parámetros:** No aplica..

**Retorno:** `int`. Identificador de usuario administrativo; no es el usuario DA para leer documentos.

**Errores/excepciones:** ADMIN_REQUIRED si no tiene gd.manager.configuracion; ResolveUsuarioIdOrThrow conserva rechazo de sesión no acreditada. No consulta permisos DA.

**Dependencias:** currentUser: MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService, connections: MiApp.Repository.Repositorio.DataAccess.IDbConnectionFactory, settings: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOptions>, dispatchSettings: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingDispatchOptions>, identities: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIdentityResolver, policies: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyRepository, policyResolver: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyResolver, reads: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeReadRepository, operations: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeOperationRepository, backfills: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingBackfillRepository, versions: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextVersionService Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs) cubren la pieza a través de sus entradas; no se afirma cobertura individual de cada helper. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrationService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService.AcreditarAdministrador`0()``; hash miembro `5b303105522a6469817bb3b6ed57368adfe1e6aa5fb711ce57a315abceb992e4` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingAdministrationService.ActualizarPausaAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService`. Acceso Public.

**Firma exacta:**

```text
ActualizarPausaAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.UpdateStorageProcessingPauseRequestDto, requestId: string, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPauseDto>
```

**Responsabilidad:** Actualiza solo la pausa operativa sin exigir un motor válido para detener el procesamiento.

**Validaciones y comportamiento:** Cambia solo Paused con auditoría/revisión y conserva configuración anterior; no exige motor válido para detener procesamiento. Respuesta expresa pausa efectiva de base/override.

**Parámetros:** request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.UpdateStorageProcessingPauseRequestDto, requestId: string, token: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| request | Petición validada con los campos públicos del caso de uso. |
| requestId | Correlación de la petición original. |
| token | Cancelación de la operación. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPauseDto>`. Pausa configurada, pausa efectiva y revisión confirmada.

**Errores/excepciones:** ADMIN_REQUIRED(403), contrato inválido400 y REVISION_CONFLICT(409) del SaveAsync. No exige validar perfil/motor para permitir pausa; conserva errores de scope/DB.

**Dependencias:** currentUser: MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService, connections: MiApp.Repository.Repositorio.DataAccess.IDbConnectionFactory, settings: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOptions>, dispatchSettings: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingDispatchOptions>, identities: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIdentityResolver, policies: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyRepository, policyResolver: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyResolver, reads: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeReadRepository, operations: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeOperationRepository, backfills: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingBackfillRepository, versions: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextVersionService Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrationService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService.ActualizarPausaAsync`0(:UpdateStorageProcessingPauseRequestDto,:string,:CancellationToken)``; hash miembro `180f82fb036c3cf1503a6d7b4c46d27832c00c0e1e61deaf9764d5eb36dae048` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingAdministrationService.ActualizarPoliticaAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService`. Acceso Public.

**Firma exacta:**

```text
ActualizarPoliticaAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.UpdateStorageProcessingPolicyRequestDto, requestId: string, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicyDto>
```

**Responsabilidad:** Valida perfil y límites antes de guardar política y auditoría mediante revisión optimista.

**Validaciones y comportamiento:** Valida presencia, revisión, herencia, perfil y límites antes de SaveAsync; guarda actor/correlación de servidor y no realiza lecturas que puedan convertir un commit exitoso en error posterior.

**Parámetros:** request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.UpdateStorageProcessingPolicyRequestDto, requestId: string, token: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| request | Petición validada con los campos públicos del caso de uso. |
| requestId | Correlación de la petición original. |
| token | Cancelación de la operación. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicyDto>`. Política persistida y efectiva; un conflicto no produce auditoría de éxito.

**Errores/excepciones:** POLICY_INVALID/BASE_POLICY_INVALID/PROFILE_INVALID(400); REVISION_CONFLICT(409) en precheck o SaveAsync sin auditoría ganadora; ADMIN_REQUIRED(403); errores de identidad/configuración/DB conforme05.

**Dependencias:** currentUser: MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService, connections: MiApp.Repository.Repositorio.DataAccess.IDbConnectionFactory, settings: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOptions>, dispatchSettings: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingDispatchOptions>, identities: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIdentityResolver, policies: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyRepository, policyResolver: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyResolver, reads: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeReadRepository, operations: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeOperationRepository, backfills: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingBackfillRepository, versions: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextVersionService Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrationService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService.ActualizarPoliticaAsync`0(:UpdateStorageProcessingPolicyRequestDto,:string,:CancellationToken)``; hash miembro `a05490889a401263076ce601dd440472398c84869cbd330c0e711aa0b55f5ced` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingAdministrationService.ConsultarIntencionAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService`. Acceso Public.

**Firma exacta:**

```text
ConsultarIntencionAsync(intentId: long, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentSummaryDto>
```

**Responsabilidad:** Consulta una intención visible en el ámbito administrativo.

**Validaciones y comportamiento:** Exige administrador y scope servidor, consulta intención visible, acredita gabinete y proyecta contrato seguro; ausencia produce 404 en lugar de retorno null.

**Parámetros:** intentId: long, token: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| intentId | Identificador positivo de intención. |
| token | Cancelación de la operación. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentSummaryDto>`. Detalle público seguro o rechazo si no es visible.

**Errores/excepciones:** INTENT_INVALID(400), INTENT_NOT_FOUND(404) en scope actual, ADMIN_REQUIRED(403), gabinete no acreditado404 y datos500.

**Dependencias:** currentUser: MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService, connections: MiApp.Repository.Repositorio.DataAccess.IDbConnectionFactory, settings: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOptions>, dispatchSettings: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingDispatchOptions>, identities: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIdentityResolver, policies: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyRepository, policyResolver: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyResolver, reads: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeReadRepository, operations: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeOperationRepository, backfills: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingBackfillRepository, versions: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextVersionService Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs), [ StorageProcessingAdministrativeReadTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeReadTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrationService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService.ConsultarIntencionAsync`0(:long,:CancellationToken)``; hash miembro `80f8862c4c54e5144d0b902ac62d867a81f1022f124b4efc1d765a3575f67a8f` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingAdministrationService.ConsultarIntencionesAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService`. Acceso Public.

**Firma exacta:**

```text
ConsultarIntencionesAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentQueryDto, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentPageDto>
```

**Responsabilidad:** Consulta intenciones por gabinete con filtros y paginación acotada.

**Validaciones y comportamiento:** Exige administrador, valida filtros/página, acredita gabinete y proyecta página interna sin snapshots ni scope; no confunde esta administración con permiso de texto.

**Parámetros:** request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentQueryDto, token: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| request | Petición validada con los campos públicos del caso de uso. |
| token | Cancelación de la operación. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentPageDto>`. Página sin scopes, snapshots ni ubicaciones privadas.

**Errores/excepciones:** ADMIN_REQUIRED(403), QUERY_INVALID/PAGE_INVALID(400), gabinete404 o datos500. El retorno vacío es una página válida, no una excepción.

**Dependencias:** currentUser: MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService, connections: MiApp.Repository.Repositorio.DataAccess.IDbConnectionFactory, settings: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOptions>, dispatchSettings: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingDispatchOptions>, identities: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIdentityResolver, policies: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyRepository, policyResolver: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyResolver, reads: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeReadRepository, operations: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeOperationRepository, backfills: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingBackfillRepository, versions: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextVersionService Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingAdministrativeReadTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeReadTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrationService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService.ConsultarIntencionesAsync`0(:StorageProcessingIntentQueryDto,:CancellationToken)``; hash miembro `90ab9a5f217297a139b7b2848793d92a03eebeef827785665daa2b1362a892b2` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingAdministrationService.ConsultarOperacionAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService`. Acceso Public.

**Firma exacta:**

```text
ConsultarOperacionAsync(operationId: string, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationStatusDto>
```

**Responsabilidad:** Proyecta el estado actual del recurso durable sin exponer comandos internos de reanudación.

**Validaciones y comportamiento:** Lee el recurso original del ámbito, oculta comandos resume privados y proyecta revisión/contadores/fechas/checkpoint opaco. No publica payload canónico ni scope.

**Parámetros:** operationId: string, token: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| operationId | Identificador público opaco de la operación original. |
| token | Cancelación de la operación. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationStatusDto>`. Estado y contadores con checkpoint opaco del recurso original.

**Errores/excepciones:** OPERATION_INVALID(400), OPERATION_NOT_FOUND/BACKFILL_NOT_FOUND/INTENT_NOT_FOUND(404), ADMIN_REQUIRED(403). Comando privado resume devuelve404; no se expone como operación nueva.

**Dependencias:** currentUser: MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService, connections: MiApp.Repository.Repositorio.DataAccess.IDbConnectionFactory, settings: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOptions>, dispatchSettings: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingDispatchOptions>, identities: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIdentityResolver, policies: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyRepository, policyResolver: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyResolver, reads: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeReadRepository, operations: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeOperationRepository, backfills: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingBackfillRepository, versions: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextVersionService Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrationService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService.ConsultarOperacionAsync`0(:string,:CancellationToken)``; hash miembro `c4bc85c5a9ae60ee44ae20f65bd6d31af1252e7f1f89ebba0f693e16b35783b1` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingAdministrationService.ConsultarPoliticaAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService`. Acceso Public.

**Firma exacta:**

```text
ConsultarPoliticaAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicyQueryDto, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicyDto>
```

**Responsabilidad:** Consulta configuración y política efectiva en el ámbito administrativo acreditado.

**Validaciones y comportamiento:** Exige administrador, resuelve ámbito servidor y gabinete, consulta base/override y valida perfil/motor para proyectar política segura; configuración persistida inválida se distingue de entrada inválida.

**Parámetros:** request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicyQueryDto, token: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| request | Petición validada con los campos públicos del caso de uso. |
| token | Cancelación de la operación. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicyDto>`. Política segura con las revisiones base y de gabinete.

**Errores/excepciones:** ADMIN_REQUIRED(403) antes de datos; contrato inválido400; gabinete no acreditado404; perfil efectivo inválido se traduce a QUERY_CONFIGURATION_INVALID(500); causas DB se preservan.

**Dependencias:** currentUser: MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService, connections: MiApp.Repository.Repositorio.DataAccess.IDbConnectionFactory, settings: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOptions>, dispatchSettings: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingDispatchOptions>, identities: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIdentityResolver, policies: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyRepository, policyResolver: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyResolver, reads: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeReadRepository, operations: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeOperationRepository, backfills: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingBackfillRepository, versions: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextVersionService Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrationService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService.ConsultarPoliticaAsync`0(:StorageProcessingPolicyQueryDto,:CancellationToken)``; hash miembro `3c4341ee6be113829c7ee37ade8618003054a43ec3249fb6640ca4b929c905fe` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingAdministrationService.IniciarBackfillAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService`. Acceso Public.

**Firma exacta:**

```text
IniciarBackfillAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StartStorageProcessingBackfillRequestDto, requestId: string, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto>
```

**Responsabilidad:** Registra operación y backfill existentes de forma atómica bajo el actor del servidor.

**Validaciones y comportamiento:** Valida petición y actor del servidor, resuelve gabinete y llama alta atómica existente con gate efectivo; devuelve aceptación con referencia durable.

**Parámetros:** request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StartStorageProcessingBackfillRequestDto, requestId: string, token: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| request | Petición validada con los campos públicos del caso de uso. |
| requestId | Correlación de la petición original. |
| token | Cancelación de la operación. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto>`. Aceptación durable que conserva la pausa y no crea jobs en HTTP.

**Errores/excepciones:** BACKFILL_INVALID(400), ADMIN_REQUIRED(403), gabinete no resuelto404, OPERATION_CONFLICT(409) por payload distinto; falla de DB500 sin aceptar una operación a medias.

**Dependencias:** currentUser: MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService, connections: MiApp.Repository.Repositorio.DataAccess.IDbConnectionFactory, settings: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOptions>, dispatchSettings: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingDispatchOptions>, identities: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIdentityResolver, policies: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyRepository, policyResolver: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyResolver, reads: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeReadRepository, operations: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeOperationRepository, backfills: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingBackfillRepository, versions: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextVersionService Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrationService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService.IniciarBackfillAsync`0(:StartStorageProcessingBackfillRequestDto,:string,:CancellationToken)``; hash miembro `c3a8522eedff67cab9a6b04e26fab9f46bab0e2cdaa8223f54d488d3c46a27ea` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingAdministrationService.NormalizarFechaUtc

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService`. Acceso Private.

**Firma exacta:**

```text
NormalizarFechaUtc(value: System.DateTime): System.DateTime
```

**Responsabilidad:** Marca como UTC una fecha persistida con el reloj UTC del store, sin desplazar su valor.

**Validaciones y comportamiento:** Marca UTC en la fecha que el store persiste con UTC_TIMESTAMP sin desplazar el reloj; el retorno coincide con su descripción XML.

**Parámetros:** value: System.DateTime.

| Parámetro | Significado real |
|---|---|
| value | Fecha guardada con el reloj UTC del store. |

**Retorno:** `System.DateTime`. Fecha UTC o null cuando no se registró.

**Errores/excepciones:** Los fallos de capas llamadas se propagan hacia la frontera correspondiente, con causa interna preservada. No serializar Exception.Message. Códigos posibles de la clase: STORAGE_PROCESSING_POLICY_INVALID, STORAGE_PROCESSING_PROFILE_INVALID, STORAGE_PROCESSING_QUERY_CONFIGURATION_INVALID, STORAGE_PROCESSING_REVISION_CONFLICT, STORAGE_PROCESSING_QUERY_INVALID, STORAGE_PROCESSING_INTENT_NOT_FOUND, STORAGE_PROCESSING_OPERATION_INVALID, STORAGE_PROCESSING_RETRY_NOT_RECOVERABLE, STORAGE_PROCESSING_BACKFILL_INVALID, STORAGE_PROCESSING_OPERATION_NOT_FOUND, STORAGE_PROCESSING_BACKFILL_NOT_FOUND, STORAGE_PROCESSING_ADMIN_REQUIRED, STORAGE_PROCESSING_SCOPE_MISSING, STORAGE_PROCESSING_IDENTITY_CONFLICT. Esta lista es por clase y no afirma que cada rama se emita desde este método.

**Dependencias:** currentUser: MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService, connections: MiApp.Repository.Repositorio.DataAccess.IDbConnectionFactory, settings: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOptions>, dispatchSettings: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingDispatchOptions>, identities: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIdentityResolver, policies: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyRepository, policyResolver: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyResolver, reads: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeReadRepository, operations: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeOperationRepository, backfills: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingBackfillRepository, versions: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextVersionService Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs) cubren la pieza a través de sus entradas; no se afirma cobertura individual de cada helper. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrationService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService.NormalizarFechaUtc`0(:DateTime)``; hash miembro `d032aaf2182e16edbb72c93563a3cd3df12848f9ca8b9df38a76415b29e6e6d5` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingAdministrationService.NormalizarFechaUtcOpcional

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService`. Acceso Private.

**Firma exacta:**

```text
NormalizarFechaUtcOpcional(value: System.DateTime?): System.DateTime?
```

**Responsabilidad:** Marca como UTC una fecha persistida opcional sin desplazar su valor.

**Validaciones y comportamiento:** Conserva ausencia como null y delega etiquetado UTC únicamente cuando la fecha existe.

**Parámetros:** value: System.DateTime?.

| Parámetro | Significado real |
|---|---|
| value | Fecha guardada con el reloj UTC del store. |

**Retorno:** `System.DateTime?`. Fecha UTC o null cuando no se registró.

**Errores/excepciones:** Los fallos de capas llamadas se propagan hacia la frontera correspondiente, con causa interna preservada. No serializar Exception.Message. Códigos posibles de la clase: STORAGE_PROCESSING_POLICY_INVALID, STORAGE_PROCESSING_PROFILE_INVALID, STORAGE_PROCESSING_QUERY_CONFIGURATION_INVALID, STORAGE_PROCESSING_REVISION_CONFLICT, STORAGE_PROCESSING_QUERY_INVALID, STORAGE_PROCESSING_INTENT_NOT_FOUND, STORAGE_PROCESSING_OPERATION_INVALID, STORAGE_PROCESSING_RETRY_NOT_RECOVERABLE, STORAGE_PROCESSING_BACKFILL_INVALID, STORAGE_PROCESSING_OPERATION_NOT_FOUND, STORAGE_PROCESSING_BACKFILL_NOT_FOUND, STORAGE_PROCESSING_ADMIN_REQUIRED, STORAGE_PROCESSING_SCOPE_MISSING, STORAGE_PROCESSING_IDENTITY_CONFLICT. Esta lista es por clase y no afirma que cada rama se emita desde este método.

**Dependencias:** currentUser: MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService, connections: MiApp.Repository.Repositorio.DataAccess.IDbConnectionFactory, settings: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOptions>, dispatchSettings: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingDispatchOptions>, identities: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIdentityResolver, policies: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyRepository, policyResolver: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyResolver, reads: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeReadRepository, operations: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeOperationRepository, backfills: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingBackfillRepository, versions: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextVersionService Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs) cubren la pieza a través de sus entradas; no se afirma cobertura individual de cada helper. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrationService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService.NormalizarFechaUtcOpcional`0(:DateTime?)``; hash miembro `77e01bc7d43bdea54eabdcce512aec05a105a0d92b35d54dbce2cef8a7b843ce` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingAdministrationService.ProyectarAceptacion

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService`. Acceso Private.

**Firma exacta:**

```text
ProyectarAceptacion(id: string, status: string): MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto
```

**Responsabilidad:** Construye la referencia pública de una aceptación ya persistida.

**Validaciones y comportamiento:** Proyecta una aceptación que ya está persistida; no acepta trabajo nuevo. Construye statusUrl relativo del ID público original.

**Parámetros:** id: string, status: string.

| Parámetro | Significado real |
|---|---|
| id | Identidad pública de la operación confirmada. |
| status | Estado de aceptación persistido. |

**Retorno:** `MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto`. Identidad, estado y URL relativa coherentes.

**Errores/excepciones:** Los fallos de capas llamadas se propagan hacia la frontera correspondiente, con causa interna preservada. No serializar Exception.Message. Códigos posibles de la clase: STORAGE_PROCESSING_POLICY_INVALID, STORAGE_PROCESSING_PROFILE_INVALID, STORAGE_PROCESSING_QUERY_CONFIGURATION_INVALID, STORAGE_PROCESSING_REVISION_CONFLICT, STORAGE_PROCESSING_QUERY_INVALID, STORAGE_PROCESSING_INTENT_NOT_FOUND, STORAGE_PROCESSING_OPERATION_INVALID, STORAGE_PROCESSING_RETRY_NOT_RECOVERABLE, STORAGE_PROCESSING_BACKFILL_INVALID, STORAGE_PROCESSING_OPERATION_NOT_FOUND, STORAGE_PROCESSING_BACKFILL_NOT_FOUND, STORAGE_PROCESSING_ADMIN_REQUIRED, STORAGE_PROCESSING_SCOPE_MISSING, STORAGE_PROCESSING_IDENTITY_CONFLICT. Esta lista es por clase y no afirma que cada rama se emita desde este método.

**Dependencias:** currentUser: MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService, connections: MiApp.Repository.Repositorio.DataAccess.IDbConnectionFactory, settings: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOptions>, dispatchSettings: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingDispatchOptions>, identities: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIdentityResolver, policies: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyRepository, policyResolver: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyResolver, reads: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeReadRepository, operations: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeOperationRepository, backfills: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingBackfillRepository, versions: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextVersionService Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs) cubren la pieza a través de sus entradas; no se afirma cobertura individual de cada helper. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrationService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService.ProyectarAceptacion`0(:string,:string)``; hash miembro `9f478d35a13c060d646e7b1759ba957dd18bbd0ad209b6a223c6da97897a1b90` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingAdministrationService.ProyectarIntencion

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService`. Acceso Private.

**Firma exacta:**

```text
ProyectarIntencion(row: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntent): MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentSummaryDto
```

**Responsabilidad:** Proyecta el estado de intención y solo códigos de diagnóstico estructurados.

**Validaciones y comportamiento:** Proyecta campos públicos y acepta LastErrorCode únicamente estructurado; elimina snapshots/leases/rutas y marca fechas persistidas UTC.

**Parámetros:** row: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntent.

| Parámetro | Significado real |
|---|---|
| row | Intención persistida del ámbito acreditado. |

**Retorno:** `MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentSummaryDto`. Resumen público sin snapshots, leases ni rutas.

**Errores/excepciones:** Los fallos de capas llamadas se propagan hacia la frontera correspondiente, con causa interna preservada. No serializar Exception.Message. Códigos posibles de la clase: STORAGE_PROCESSING_POLICY_INVALID, STORAGE_PROCESSING_PROFILE_INVALID, STORAGE_PROCESSING_QUERY_CONFIGURATION_INVALID, STORAGE_PROCESSING_REVISION_CONFLICT, STORAGE_PROCESSING_QUERY_INVALID, STORAGE_PROCESSING_INTENT_NOT_FOUND, STORAGE_PROCESSING_OPERATION_INVALID, STORAGE_PROCESSING_RETRY_NOT_RECOVERABLE, STORAGE_PROCESSING_BACKFILL_INVALID, STORAGE_PROCESSING_OPERATION_NOT_FOUND, STORAGE_PROCESSING_BACKFILL_NOT_FOUND, STORAGE_PROCESSING_ADMIN_REQUIRED, STORAGE_PROCESSING_SCOPE_MISSING, STORAGE_PROCESSING_IDENTITY_CONFLICT. Esta lista es por clase y no afirma que cada rama se emita desde este método.

**Dependencias:** currentUser: MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService, connections: MiApp.Repository.Repositorio.DataAccess.IDbConnectionFactory, settings: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOptions>, dispatchSettings: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingDispatchOptions>, identities: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIdentityResolver, policies: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyRepository, policyResolver: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyResolver, reads: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeReadRepository, operations: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeOperationRepository, backfills: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingBackfillRepository, versions: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextVersionService Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs) cubren la pieza a través de sus entradas; no se afirma cobertura individual de cada helper. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrationService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService.ProyectarIntencion`0(:StorageProcessingIntent)``; hash miembro `5d950d53e5829b5b6631e0dd4de2fde262dc7395bcf4d78bed99455920ec4cf2` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingAdministrationService.ProyectarPolitica

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService`. Acceso Private.

**Firma exacta:**

```text
ProyectarPolitica(cabinet: string, basis: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicy?, cabinetPolicy: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicy?, effective: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingEffectivePolicy): MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicyDto
```

**Responsabilidad:** Proyecta configuración y valores efectivos sin identidad privada de base.

**Validaciones y comportamiento:** Devuelve modo del nivel, habilitación/pausa efectivas, perfil/límites y revisiones; no incluye identidad técnica de base.

**Parámetros:** cabinet: string, basis: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicy?, cabinetPolicy: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicy?, effective: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingEffectivePolicy.

| Parámetro | Significado real |
|---|---|
| cabinet | Gabinete solicitado o nivel base cuando está ausente. |
| basis | Política base del mismo ámbito. |
| cabinetPolicy | Override del gabinete o null. |
| effective | Política efectiva previamente validada. |

**Retorno:** `MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicyDto`. Contrato público de política y revisiones.

**Errores/excepciones:** Los fallos de capas llamadas se propagan hacia la frontera correspondiente, con causa interna preservada. No serializar Exception.Message. Códigos posibles de la clase: STORAGE_PROCESSING_POLICY_INVALID, STORAGE_PROCESSING_PROFILE_INVALID, STORAGE_PROCESSING_QUERY_CONFIGURATION_INVALID, STORAGE_PROCESSING_REVISION_CONFLICT, STORAGE_PROCESSING_QUERY_INVALID, STORAGE_PROCESSING_INTENT_NOT_FOUND, STORAGE_PROCESSING_OPERATION_INVALID, STORAGE_PROCESSING_RETRY_NOT_RECOVERABLE, STORAGE_PROCESSING_BACKFILL_INVALID, STORAGE_PROCESSING_OPERATION_NOT_FOUND, STORAGE_PROCESSING_BACKFILL_NOT_FOUND, STORAGE_PROCESSING_ADMIN_REQUIRED, STORAGE_PROCESSING_SCOPE_MISSING, STORAGE_PROCESSING_IDENTITY_CONFLICT. Esta lista es por clase y no afirma que cada rama se emita desde este método.

**Dependencias:** currentUser: MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService, connections: MiApp.Repository.Repositorio.DataAccess.IDbConnectionFactory, settings: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOptions>, dispatchSettings: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingDispatchOptions>, identities: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIdentityResolver, policies: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyRepository, policyResolver: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyResolver, reads: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeReadRepository, operations: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeOperationRepository, backfills: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingBackfillRepository, versions: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextVersionService Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs) cubren la pieza a través de sus entradas; no se afirma cobertura individual de cada helper. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrationService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService.ProyectarPolitica`0(:string,:StorageProcessingPolicy?,:StorageProcessingPolicy?,:StorageProcessingEffectivePolicy)``; hash miembro `67ec2570c5bbb2707e56f1bb86a62387dff4dec5d3fc1d9eca68ff73e3317c35` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingAdministrationService.ReanudarOperacionAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService`. Acceso Public.

**Firma exacta:**

```text
ReanudarOperacionAsync(operationId: string, request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.ResumeStorageProcessingOperationRequestDto, requestId: string, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto>
```

**Responsabilidad:** Recupera replay o acepta la reanudación sin sustituir la identidad pública ni el checkpoint original.

**Validaciones y comportamiento:** Autoriza operación original, recupera replay antes de verificar versión y solicita transición atómica; Location e identidad corresponden al recurso original.

**Parámetros:** operationId: string, request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.ResumeStorageProcessingOperationRequestDto, requestId: string, token: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| operationId | Identificador público opaco de la operación original. |
| request | Petición validada con los campos públicos del caso de uso. |
| requestId | Correlación de la petición original. |
| token | Cancelación de la operación. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto>`. Aceptación enlazada a la operación original.

**Errores/excepciones:** OPERATION_INVALID(400), recurso404, ADMIN_REQUIRED(403), REVISION_CONFLICT/RETRY_NOT_RECOVERABLE/OPERATION_CONFLICT(409); lease/estado/payload se acreditan de nuevo dentro de la transacción.

**Dependencias:** currentUser: MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService, connections: MiApp.Repository.Repositorio.DataAccess.IDbConnectionFactory, settings: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOptions>, dispatchSettings: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingDispatchOptions>, identities: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIdentityResolver, policies: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyRepository, policyResolver: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyResolver, reads: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeReadRepository, operations: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeOperationRepository, backfills: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingBackfillRepository, versions: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextVersionService Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrationService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService.ReanudarOperacionAsync`0(:string,:ResumeStorageProcessingOperationRequestDto,:string,:CancellationToken)``; hash miembro `37115df5deed8bf5d630c97b8d65156007d6c118c545ffca1c0408df121b9e7e` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingAdministrationService.ResolverAmbito

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService`. Acceso Private.

**Firma exacta:**

```text
ResolverAmbito(): MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope
```

**Responsabilidad:** Resuelve alias autenticado y ámbito exclusivamente desde configuración de servidor.

**Validaciones y comportamiento:** Comprueba alias de la sesión contra catálogo de conexiones y exige un único BaseScopes no vacío de servidor; no toma alias/scope del cliente.

**Parámetros:** No aplica..

**Retorno:** `MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope`. Base y ámbito únicos acreditados.

**Errores/excepciones:** SCOPE_MISSING si alias fuera de catálogo, entrada BaseScopes ausente/ambigua/vacía; normalización canónica puede rechazar valor inválido. No recibe selector del cliente.

**Dependencias:** currentUser: MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService, connections: MiApp.Repository.Repositorio.DataAccess.IDbConnectionFactory, settings: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOptions>, dispatchSettings: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingDispatchOptions>, identities: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIdentityResolver, policies: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyRepository, policyResolver: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyResolver, reads: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeReadRepository, operations: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeOperationRepository, backfills: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingBackfillRepository, versions: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextVersionService Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs) cubren la pieza a través de sus entradas; no se afirma cobertura individual de cada helper. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrationService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService.ResolverAmbito`0()``; hash miembro `24f8e77dbae079a8a5ee0d3d6faebcc38f0fef120286f8b6ef269f6cf5d83022` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingAdministrationService.ResolverGabineteAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService`. Acceso Private.

**Firma exacta:**

```text
ResolverGabineteAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, cabinet: string?, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<string>
```

**Responsabilidad:** Acredita un gabinete canónico en el ámbito o selecciona el nivel base.

**Validaciones y comportamiento:** Devuelve nivel base solo para gabinete ausente; el presente se resuelve mediante identidad existente y se contrasta scope antes de continuar.

**Parámetros:** scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, cabinet: string?, token: System.Threading.CancellationToken.

| Parámetro | Significado real |
|---|---|
| scope | Alias y ámbito acreditados por el servidor. |
| cabinet | Gabinete solicitado o nivel base cuando está ausente. |
| token | Cancelación de la operación. |

**Retorno:** `System.Threading.Tasks.Task<string>`. Gabinete resuelto o cadena vacía para política base.

**Errores/excepciones:** Devuelve cadena vacía para nivel base; el identity resolver puede rechazar gabinete; IDENTITY_CONFLICT si scope resuelto difiere. No convierte el gabinete en un permiso textual.

**Dependencias:** currentUser: MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService, connections: MiApp.Repository.Repositorio.DataAccess.IDbConnectionFactory, settings: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOptions>, dispatchSettings: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingDispatchOptions>, identities: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIdentityResolver, policies: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyRepository, policyResolver: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyResolver, reads: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeReadRepository, operations: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeOperationRepository, backfills: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingBackfillRepository, versions: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextVersionService Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs) cubren la pieza a través de sus entradas; no se afirma cobertura individual de cada helper. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrationService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService.ResolverGabineteAsync`0(:StorageProcessingScope,:string?,:CancellationToken)``; hash miembro `740ff2a47b8b37b93c2a1fb0939480e7b1b6d0f578fbf5689f84eb4a5a99110d` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingAdministrationService.ResolverPoliticaAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService`. Acceso Private.

**Firma exacta:**

```text
ResolverPoliticaAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, basis: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicy?, cabinet: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicy?, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingEffectivePolicy>
```

**Responsabilidad:** Reutiliza el resolvedor existente con perfil y motor configurados en la misma base.

**Validaciones y comportamiento:** Obtiene perfil y motor de la misma base cuando la política está habilitada y reutiliza el resolvedor de herencia/límites; no guarda ni activa procesamiento.

**Parámetros:** scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, basis: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicy?, cabinet: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicy?, token: System.Threading.CancellationToken.

| Parámetro | Significado real |
|---|---|
| scope | Alias y ámbito acreditados por el servidor. |
| basis | Política base del mismo ámbito. |
| cabinet | Override persistido del gabinete o null. |
| token | Cancelación de la operación. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingEffectivePolicy>`. Política efectiva validada, sin modificar configuración.

**Errores/excepciones:** El resolver previo valida perfil/motor/política y puede devolver PROFILE_INVALID; no guarda nada. Los fallos de reads conservan causa DB.

**Dependencias:** currentUser: MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService, connections: MiApp.Repository.Repositorio.DataAccess.IDbConnectionFactory, settings: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOptions>, dispatchSettings: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingDispatchOptions>, identities: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIdentityResolver, policies: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyRepository, policyResolver: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyResolver, reads: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeReadRepository, operations: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeOperationRepository, backfills: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingBackfillRepository, versions: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextVersionService Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs) cubren la pieza a través de sus entradas; no se afirma cobertura individual de cada helper. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrationService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService.ResolverPoliticaAsync`0(:StorageProcessingScope,:StorageProcessingPolicy?,:StorageProcessingPolicy?,:CancellationToken)``; hash miembro `d6e6fe30afe5537e65ce70ea3f39ea9d25ad1f817feb26b0f16911ce7bc44b4b` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingAdministrationService.SolicitarReintentoIntencionAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService`. Acceso Public.

**Firma exacta:**

```text
SolicitarReintentoIntencionAsync(intentId: long, request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.RetryStorageProcessingIntentRequestDto, requestId: string, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto>
```

**Responsabilidad:** Recupera replay equivalente o verifica la versión antes de aceptar un reintento durable.

**Validaciones y comportamiento:** Autoriza administración y consulta replay antes de verificar conjunto; un comando nuevo requiere versión pura vigente y registro/transición atómicos. No ejecuta OCR desde HTTP.

**Parámetros:** intentId: long, request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.RetryStorageProcessingIntentRequestDto, requestId: string, token: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| intentId | Identificador positivo de intención. |
| request | Petición validada con los campos públicos del caso de uso. |
| requestId | Correlación de la petición original. |
| token | Cancelación de la operación. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto>`. Identidad original en replay o nueva aceptación sin ejecución de OCR.

**Errores/excepciones:** OPERATION_INVALID(400), INTENT_NOT_FOUND(404), RETRY_NOT_RECOVERABLE/REVISION_CONFLICT/OPERATION_CONFLICT(409), ADMIN_REQUIRED(403); versión no acreditada rechaza antes de nuevo registro; replay equivalente puede responder sin nueva comprobación física.

**Dependencias:** currentUser: MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService, connections: MiApp.Repository.Repositorio.DataAccess.IDbConnectionFactory, settings: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOptions>, dispatchSettings: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingDispatchOptions>, identities: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIdentityResolver, policies: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyRepository, policyResolver: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyResolver, reads: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeReadRepository, operations: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeOperationRepository, backfills: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingBackfillRepository, versions: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextVersionService Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrationService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService.SolicitarReintentoIntencionAsync`0(:long,:RetryStorageProcessingIntentRequestDto,:string,:CancellationToken)``; hash miembro `bd88235a253fef61b9fe2660946210356fa1401106fd1d84f06c994779caf4c9` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingAdministrationService.ValidarSolicitud

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService`. Acceso Private.

**Firma exacta:**

```text
ValidarSolicitud(request: object, code: string): void
```

**Responsabilidad:** Valida los atributos del contrato también cuando se invoca fuera de MVC.

**Validaciones y comportamiento:** Ejecuta DataAnnotations también fuera de MVC y devuelve rechazo funcional controlado; no incluye valores crudos del cliente en mensajes.

**Parámetros:** request: object, code: string.

| Parámetro | Significado real |
|---|---|
| request | Petición validada con los campos públicos del caso de uso. |
| code | Código público controlado para petición inválida. |

**Retorno:** `void`. Valida los atributos del contrato también cuando se invoca fuera de MVC.

**Errores/excepciones:** Si request es null o TryValidateObject falla, lanza StorageProcessingException con el código controlado del llamador. No incorpora valores de entrada al mensaje.

**Dependencias:** currentUser: MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService, connections: MiApp.Repository.Repositorio.DataAccess.IDbConnectionFactory, settings: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOptions>, dispatchSettings: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingDispatchOptions>, identities: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIdentityResolver, policies: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyRepository, policyResolver: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyResolver, reads: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeReadRepository, operations: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeOperationRepository, backfills: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingBackfillRepository, versions: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextVersionService Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs) cubren la pieza a través de sus entradas; no se afirma cobertura individual de cada helper. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrationService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService.ValidarSolicitud`0(:object,:string)``; hash miembro `658cac70c53b6f626322fc7e0a90547423dadcad1d70497e426e044a424255b8` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

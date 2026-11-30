# StorageProcessingAdministrativeOperationRepository

Repo: **MiApp.Repository**. Ruta: `Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrativeOperationRepository.cs`.

Persistencia atómica de comando y transición; replay compara identidad y payload completos; índices únicos arbitran carreras.

[Índice](README.md) · [Inventario completo](../04-Funciones.md) · [Contrato HTTP](../05-Contratos-Api.md)

## IStorageProcessingAdministrativeOperationRepository.ConsultarComandoAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeOperationRepository`. Acceso Public.

**Firma exacta:**

```text
ConsultarComandoAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, operationId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation?>
```

**Responsabilidad:** Consulta una operación opaca dentro del ámbito resuelto por el servidor.

**Validaciones y comportamiento:** Lee identificador hexadecimal opaco dentro del scope del servidor; no ejecuta trabajo ni expone el registro a HTTP. Parámetros, null por ausencia y causa de datos coinciden con XML.

**Parámetros:** scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, operationId: string, cancellationToken: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| scope | Alias y ámbito acreditados por la aplicación. |
| operationId | Identificador público hexadecimal de 32 caracteres. |
| cancellationToken | Cancelación de la lectura. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation?>`. Comando persistido o null cuando no es visible en el ámbito.

**Errores/excepciones:** OPERATION_INVALID si operationId no es hexadecimal minúsculo32; ausencia devuelve null; fallos del Store conservan causa DB.

**Dependencias:** Tipos/colaboradores indicados en parámetros y03; sin dependencias de constructor adicionales declaradas para este propietario. Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs), [ StorageProcessingAdministrativeOperationRepositoryTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeOperationRepositoryTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrativeOperationRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeOperationRepository.ConsultarComandoAsync`0(:StorageProcessingScope,:string,:CancellationToken)``; hash miembro `7d623267535a64cee0bf8a3110c916314fadbe67445953bdc1da093476a6a15b` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## IStorageProcessingAdministrativeOperationRepository.ConsultarComandoEquivalenteAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeOperationRepository`. Acceso Public.

**Firma exacta:**

```text
ConsultarComandoEquivalenteAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, cabinet: string, kind: string, targetId: long?, expectedRevision: long, idempotencyKey: string, canonicalPayload: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation?>
```

**Responsabilidad:** Consulta un replay equivalente antes de verificar una versión física que pudo cambiar después de la aceptación original.

**Validaciones y comportamiento:** Deriva la misma identidad y payload canónicos del registro; consulta replay con comparación completa antes de una comprobación física potencialmente posterior a la aceptación. No muta ni sustituye autorización.

**Parámetros:** scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, cabinet: string, kind: string, targetId: long?, expectedRevision: long, idempotencyKey: string, canonicalPayload: string, cancellationToken: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| scope | Ámbito acreditado del servidor. |
| cabinet | Gabinete canónico autorizado. |
| kind | Tipo de comando retry, backfill o resume. |
| targetId | Objetivo original del comando, null solo en backfill. |
| expectedRevision | Revisión incluida en el payload original. |
| idempotencyKey | Clave de repetición del cliente. |
| canonicalPayload | Payload funcional canónico a comparar. |
| cancellationToken | Cancelación de la consulta. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation?>`. Comando equivalente o null; payload distinto produce conflicto sin mutación.

**Errores/excepciones:** Valida identidad/campos del comando; OPERATION_CONFLICT para representación distinta; null si no existe. Es lectura previa al físico y no sustituye la verificación transaccional del registro.

**Dependencias:** Tipos/colaboradores indicados en parámetros y03; sin dependencias de constructor adicionales declaradas para este propietario. Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs), [ StorageProcessingAdministrativeOperationRepositoryTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeOperationRepositoryTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrativeOperationRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeOperationRepository.ConsultarComandoEquivalenteAsync`0(:StorageProcessingScope,:string,:string,:long?,:long,:string,:string,:CancellationToken)``; hash miembro `8636657313f8d20643e4999c7db5611cc82e374e5a2e932ce5a34ba3a6afdf77` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## IStorageProcessingAdministrativeOperationRepository.RegistrarBackfillAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeOperationRepository`. Acceso Public.

**Firma exacta:**

```text
RegistrarBackfillAsync(identity: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, idempotencyKey: string, batchSize: int, dispatchEnabled: bool, actorId: int, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation>
```

**Responsabilidad:** Confirma el registro administrativo y el backfill existente en un único commit/rollback sin ejecutar trabajo.

**Validaciones y comportamiento:** Registra comando y backfill existente en la misma sesión transaccional; enlaza su ID y conserva replay, gate y pausa. No crea un worker ni invoca extracción.

**Parámetros:** identity: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, idempotencyKey: string, batchSize: int, dispatchEnabled: bool, actorId: int, requestId: string, cancellationToken: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| identity | Identidad acreditada del gabinete, sin significado de permiso de lectura. |
| idempotencyKey | Clave administrativa del cliente. |
| batchSize | Tamaño de lote del backfill. |
| dispatchEnabled | Gate de despacho del servidor. |
| actorId | Actor administrativo acreditado. |
| requestId | Correlación original. |
| cancellationToken | Cancelación de la transacción. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation>`. Comando vinculado al checkpoint durable existente o replay equivalente.

**Errores/excepciones:** BACKFILL_INVALID para lote fuera1..100; conflicto canónico409 y causas del alta enlistada. El gate/política no rechazado puede producir comando y recorrido paused.

**Dependencias:** Tipos/colaboradores indicados en parámetros y03; sin dependencias de constructor adicionales declaradas para este propietario. Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrativeBackfillTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeBackfillTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrativeOperationRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeOperationRepository.RegistrarBackfillAsync`0(:StorageProcessingIdentity,:string,:int,:bool,:int,:string,:CancellationToken)``; hash miembro `4167fd2ec9b3501799ab63a57ac0d9c8bc80e9795e03ec638668e38535e77aa4` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## IStorageProcessingAdministrativeOperationRepository.RegistrarComandoAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeOperationRepository`. Acceso Public.

**Firma exacta:**

```text
RegistrarComandoAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, cabinet: string, kind: string, targetId: long?, expectedRevision: long, idempotencyKey: string, canonicalPayload: string, actorId: int, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation>
```

**Responsabilidad:** Registra un comando o recupera su replay equivalente sin modificar actor, revisión ni correlación originales.

**Validaciones y comportamiento:** Registra identidad/payload canónico y devuelve replay equivalente preservando actor y requestId originales. Es persistencia interna; no sustituye los casos atómicos ni una autorización administrativa.

**Parámetros:** scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, cabinet: string, kind: string, targetId: long?, expectedRevision: long, idempotencyKey: string, canonicalPayload: string, actorId: int, requestId: string, cancellationToken: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| scope | Base y ámbito acreditados. |
| cabinet | Gabinete canónico previamente autorizado. |
| kind | retry, backfill o resume. |
| targetId | Objetivo positivo para retry/resume; null para alta de backfill. |
| expectedRevision | Revisión del objetivo; cero para alta de backfill. |
| idempotencyKey | Clave del cliente acotada al ámbito, gabinete, tipo y objetivo. |
| canonicalPayload | Representación canónica de los campos funcionales validados por el servicio. |
| actorId | Actor administrativo resuelto en servidor. |
| requestId | Correlación del comando original. |
| cancellationToken | Cancelación de la transacción. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation>`. Comando nuevo o el original si el payload coincide; conflicto controlado si la clave cambia de significado.

**Errores/excepciones:** Contrato de la implementación: ausencia/null o bool se conserva según retorno; códigos controlados y propagación de causa según05/08 y persistencia.

**Dependencias:** Tipos/colaboradores indicados en parámetros y03; sin dependencias de constructor adicionales declaradas para este propietario. Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrativeOperationRepositoryTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeOperationRepositoryTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrativeOperationRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeOperationRepository.RegistrarComandoAsync`0(:StorageProcessingScope,:string,:string,:long?,:long,:string,:string,:int,:string,:CancellationToken)``; hash miembro `f733a51a13f6710a288cda2824f59f63c5d305c9203c3bcffee7e6cc5daab537` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## IStorageProcessingAdministrativeOperationRepository.RegistrarReanudacionAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeOperationRepository`. Acceso Public.

**Firma exacta:**

```text
RegistrarReanudacionAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, original: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation, expectedRevision: long, idempotencyKey: string, verifiedContentVersion: string?, dispatchEnabled: bool, actorId: int, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation>
```

**Responsabilidad:** Registra reanudación idempotente y cambia el recurso original en la misma transacción, conservando su identidad pública.

**Validaciones y comportamiento:** Acredita operación original en la transacción y reanuda backfill o intención con CAS/lease y gate actuales; la identidad pública sigue siendo la original y el comando resume es privado.

**Parámetros:** scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, original: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation, expectedRevision: long, idempotencyKey: string, verifiedContentVersion: string?, dispatchEnabled: bool, actorId: int, requestId: string, cancellationToken: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| scope | Base y ámbito del servidor. |
| original | Operación original previamente acreditada. |
| expectedRevision | Revisión del backfill o intención subyacente. |
| idempotencyKey | Clave de reanudación acotada a la operación original. |
| verifiedContentVersion | Versión física comprobada para reanudación de retry; null en backfill. |
| dispatchEnabled | Gate de despacho del servidor. |
| actorId | Actor administrativo acreditado. |
| requestId | Correlación de la reanudación. |
| cancellationToken | Cancelación de la transacción. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation>`. Comando de reanudación privado; la frontera devuelve la identidad pública de la operación original.

**Errores/excepciones:** Reacredita original en scope y kind; recurso404, revisión/lease/estado409, payload409 o causa DB. Resume de retry conserva validaciones de versión; backfill requiere paused/failed y no reinicia checkpoint.

**Dependencias:** Tipos/colaboradores indicados en parámetros y03; sin dependencias de constructor adicionales declaradas para este propietario. Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrativeBackfillTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeBackfillTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrativeOperationRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeOperationRepository.RegistrarReanudacionAsync`0(:StorageProcessingScope,:StorageProcessingAdministrativeOperation,:long,:string,:string?,:bool,:int,:string,:CancellationToken)``; hash miembro `568e10c535bf08a9ad1d52bbe268ea9e28dae8b96dda2afda81a74dac6d7a9b2` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## IStorageProcessingAdministrativeOperationRepository.RegistrarReintentoAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeOperationRepository`. Acceso Public.

**Firma exacta:**

```text
RegistrarReintentoAsync(identity: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, intentId: long, expectedRevision: long, idempotencyKey: string, verifiedContentVersion: string, dispatchEnabled: bool, actorId: int, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation>
```

**Responsabilidad:** Confirma comando y transición de reintento en una transacción, sin encolar ni ejecutar OCR dentro de HTTP.

**Validaciones y comportamiento:** Comparte commit/rollback de comando y preparación de intención; la versión física la acredita previamente el servicio. Replay evita repetir transición; no crea ni cambia estados de jobs desde HTTP.

**Parámetros:** identity: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, intentId: long, expectedRevision: long, idempotencyKey: string, verifiedContentVersion: string, dispatchEnabled: bool, actorId: int, requestId: string, cancellationToken: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| identity | Identidad de documento autorizada y resuelta en servidor. |
| intentId | Intención fallida que se solicita recuperar. |
| expectedRevision | Revisión observada por el administrador. |
| idempotencyKey | Clave del comando que se conserva en replay. |
| verifiedContentVersion | Versión del conjunto que el servicio acaba de verificar sin escrituras. |
| dispatchEnabled | Gate de despacho del servidor; no proviene del cliente. |
| actorId | Actor administrativo acreditado. |
| requestId | Correlación de aceptación. |
| cancellationToken | Cancelación de la transacción. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation>`. Operación original en replay o nueva aceptación atómica; conflicto ante estado, versión, revisión o lease incompatible.

**Errores/excepciones:** Valida versión requerida y delega al registro atómico/PrepararReintentoAsync: OPERATION_INVALID/OPERATION_CONFLICT, revisión/estado/lease409 y DB500. No lanza el proveedor OCR desde esta función.

**Dependencias:** Tipos/colaboradores indicados en parámetros y03; sin dependencias de constructor adicionales declaradas para este propietario. Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs), [ StorageProcessingAdministrativeBackfillTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeBackfillTests.cs), [ StorageProcessingAdministrativeRetryTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeRetryTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrativeOperationRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeOperationRepository.RegistrarReintentoAsync`0(:StorageProcessingIdentity,:long,:long,:string,:string,:bool,:int,:string,:CancellationToken)``; hash miembro `8c61c6a1291ac42bd95c08c9571e15c6c6582c23b398c4d95384f046518070a7` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingAdministrativeOperationRepository..ctor

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperationRepository`. Acceso Public.

**Firma exacta:**

```text
.ctor(store: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore, backfillRepository: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingBackfillRepository? = null): No aplica
```

**Responsabilidad:** Usa el store transaccional existente y una clave única durable; no es un worker ni una cola paralela.

**Validaciones y comportamiento:** Inyecta store y backfill opcional compatible con consumidores existentes; el fallback crea el mismo repositorio enlistado sin iniciar trabajo ni otra cola.

**Parámetros:** store: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore, backfillRepository: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingBackfillRepository? = null.

| Parámetro | Significado real |
|---|---|
| store | Persistencia Dapper del módulo, responsable de commit, rollback y causas diagnósticas. |
| backfillRepository | Repositorio existente para compartir el alta y checkpoint; opcional para consumidores internos anteriores. |

**Retorno:** `No aplica`. No retorna un valor; compone dependencias o el registro con los parámetros declarados.

**Errores/excepciones:** La construcción compone dependencias; no promete acceso a datos ni aceptación HTTP. Fallos de uso se describen en los métodos.

**Dependencias:** store: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore, backfillRepository: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingBackfillRepository? = null Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrativeBackfillTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeBackfillTests.cs), [ StorageProcessingAdministrativeOperationRepositoryTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeOperationRepositoryTests.cs), [ StorageProcessingAdministrativeRetryTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeRetryTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrativeOperationRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperationRepository.primary(:StorageProcessingStore,:IStorageProcessingBackfillRepository?)``; hash miembro `459be6393fab962d82877340cb48006763b03fe84ee5b8f8235d5b009fe2a3de` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingAdministrativeOperationRepository.ConsultarComandoAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperationRepository`. Acceso Public.

**Firma exacta:**

```text
ConsultarComandoAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, operationId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation?>
```

**Responsabilidad:** Consulta una operación opaca dentro del ámbito resuelto por el servidor.

**Validaciones y comportamiento:** Lee identificador hexadecimal opaco dentro del scope del servidor; no ejecuta trabajo ni expone el registro a HTTP. Parámetros, null por ausencia y causa de datos coinciden con XML.

**Parámetros:** scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, operationId: string, cancellationToken: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| scope | Ámbito autenticado. |
| operationId | Identificador hexadecimal opaco. |
| cancellationToken | Cancelación de la lectura. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation?>`. Registro visible o null; los fallos de datos conservan el diagnóstico del store.

**Errores/excepciones:** OPERATION_INVALID si operationId no es hexadecimal minúsculo32; ausencia devuelve null; fallos del Store conservan causa DB.

**Dependencias:** store: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore, backfillRepository: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingBackfillRepository? = null Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs), [ StorageProcessingAdministrativeOperationRepositoryTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeOperationRepositoryTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrativeOperationRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperationRepository.ConsultarComandoAsync`0(:StorageProcessingScope,:string,:CancellationToken)``; hash miembro `d0c23b6186e8a71c9840ee734854147853f9e49c8c0e298c4be366adb6df4f4e` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingAdministrativeOperationRepository.ConsultarComandoEquivalenteAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperationRepository`. Acceso Public.

**Firma exacta:**

```text
ConsultarComandoEquivalenteAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, cabinet: string, kind: string, targetId: long?, expectedRevision: long, idempotencyKey: string, canonicalPayload: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation?>
```

**Responsabilidad:** Consulta un replay equivalente antes de verificar una versión física que pudo cambiar después de la aceptación original.

**Validaciones y comportamiento:** Deriva la misma identidad y payload canónicos del registro; consulta replay con comparación completa antes de una comprobación física potencialmente posterior a la aceptación. No muta ni sustituye autorización.

**Parámetros:** scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, cabinet: string, kind: string, targetId: long?, expectedRevision: long, idempotencyKey: string, canonicalPayload: string, cancellationToken: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| scope | Ámbito acreditado del servidor. |
| cabinet | Gabinete canónico autorizado. |
| kind | Tipo de comando retry, backfill o resume. |
| targetId | Objetivo original del comando, null solo en backfill. |
| expectedRevision | Revisión incluida en el payload original. |
| idempotencyKey | Clave de repetición del cliente. |
| canonicalPayload | Payload funcional canónico a comparar. |
| cancellationToken | Cancelación de la consulta. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation?>`. Comando equivalente o null; payload distinto produce conflicto sin mutación.

**Errores/excepciones:** Valida identidad/campos del comando; OPERATION_CONFLICT para representación distinta; null si no existe. Es lectura previa al físico y no sustituye la verificación transaccional del registro.

**Dependencias:** store: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore, backfillRepository: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingBackfillRepository? = null Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs), [ StorageProcessingAdministrativeOperationRepositoryTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeOperationRepositoryTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrativeOperationRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperationRepository.ConsultarComandoEquivalenteAsync`0(:StorageProcessingScope,:string,:string,:long?,:long,:string,:string,:CancellationToken)``; hash miembro `ede27d35ffd044c839a8a848129d70623dcbc4dbdaca949676a5dd440a9f77b3` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingAdministrativeOperationRepository.ConsultarDespachoPermitidoAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperationRepository`. Acceso Private.

**Firma exacta:**

```text
ConsultarDespachoPermitidoAsync(session: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore.Session, cabinet: string, dispatchEnabled: bool): System.Threading.Tasks.Task<bool>
```

**Responsabilidad:** Consulta habilitación y pausa actuales dentro de la transacción administrativa.

**Validaciones y comportamiento:** Consulta política base y override dentro de la transacción y combina habilitación/pausa con gate de servidor; no afirma permiso documental.

**Parámetros:** session: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore.Session, cabinet: string, dispatchEnabled: bool.

| Parámetro | Significado real |
|---|---|
| session | Sesión del ámbito acreditado. |
| cabinet | Gabinete canónico. |
| dispatchEnabled | Gate de despacho del servidor. |

**Retorno:** `System.Threading.Tasks.Task<bool>`. True solo si gate y política efectiva permiten despachar; no evalúa permiso documental.

**Errores/excepciones:** Los fallos de capas llamadas se propagan hacia la frontera correspondiente, con causa interna preservada. No serializar Exception.Message. Códigos posibles de la clase: STORAGE_PROCESSING_OPERATION_INVALID, STORAGE_PROCESSING_OPERATION_CONFLICT, STORAGE_PROCESSING_INTENT_NOT_FOUND, STORAGE_PROCESSING_REVISION_CONFLICT, STORAGE_PROCESSING_RETRY_NOT_RECOVERABLE, STORAGE_PROCESSING_JOB_IDENTITY_MISMATCH, STORAGE_PROCESSING_PROCESSOR_JOB_MISSING, STORAGE_PROCESSING_DISPATCH_FAILED, STORAGE_PROCESSING_BACKFILL_INVALID, STORAGE_PROCESSING_OPERATION_NOT_FOUND, STORAGE_PROCESSING_IDENTITY_CONFLICT, STORAGE_PROCESSING_BACKFILL_NOT_FOUND. Esta lista es por clase y no afirma que cada rama se emita desde este método.

**Dependencias:** store: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore, backfillRepository: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingBackfillRepository? = null Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs), [ StorageProcessingAdministrativeBackfillTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeBackfillTests.cs), [ StorageProcessingAdministrativeOperationRepositoryTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeOperationRepositoryTests.cs), [ StorageProcessingAdministrativeRetryTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeRetryTests.cs) cubren la pieza a través de sus entradas; no se afirma cobertura individual de cada helper. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrativeOperationRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperationRepository.ConsultarDespachoPermitidoAsync`0(:StorageProcessingStore.Session,:string,:bool)``; hash miembro `194cb09e242855ebd6a1260d7cbab6e70471fa5e4e83bd418f557e30958244ba` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingAdministrativeOperationRepository.ConsultarReplayAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperationRepository`. Acceso Private.

**Firma exacta:**

```text
ConsultarReplayAsync(session: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore.Session, key: string, cabinet: string, payload: string): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation?>
```

**Responsabilidad:** Compara representación completa y gabinete para no confundir una colisión o un payload diferente con replay.

**Validaciones y comportamiento:** Compara digest, gabinete y representación canónica completa; diferencia produce conflicto y ausencia devuelve null. XML no atribuye autorización al replay.

**Parámetros:** session: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore.Session, key: string, cabinet: string, payload: string.

| Parámetro | Significado real |
|---|---|
| session | Transacción del ámbito actual. |
| key | Digest de identidad administrativa. |
| cabinet | Gabinete canónico esperado. |
| payload | Representación canónica funcional esperada. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation?>`. Registro equivalente o null si no existe; diferencia genera conflicto.

**Errores/excepciones:** OPERATION_CONFLICT cuando cabinet o CanonicalRequest difieren; null cuando no hay registro. La transacción llama con scope acreditado y bloqueo; replay no autoriza por sí mismo.

**Dependencias:** store: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore, backfillRepository: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingBackfillRepository? = null Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs), [ StorageProcessingAdministrativeBackfillTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeBackfillTests.cs), [ StorageProcessingAdministrativeOperationRepositoryTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeOperationRepositoryTests.cs), [ StorageProcessingAdministrativeRetryTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeRetryTests.cs) cubren la pieza a través de sus entradas; no se afirma cobertura individual de cada helper. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrativeOperationRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperationRepository.ConsultarReplayAsync`0(:StorageProcessingStore.Session,:string,:string,:string)``; hash miembro `75e1c4b2082bc3dc5c56506b61a2e344095c1bb7e3ed07adc051428629703f9b` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingAdministrativeOperationRepository.PrepararReintentoAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperationRepository`. Acceso Private.

**Firma exacta:**

```text
PrepararReintentoAsync(session: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore.Session, command: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation, identity: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, intentId: long, expectedRevision: long, verifiedContentVersion: string, dispatchEnabled: bool): System.Threading.Tasks.Task
```

**Responsabilidad:** Revalida y marca recuperación manual para el dispatcher existente sin modificar ni crear jobs en HTTP.

**Validaciones y comportamiento:** Comprueba política, revisión, lease, última intención, versión/documento y fallos recuperables; marca retry_requested para el dispatcher y actualiza intención junto al comando, sin encolar OCR.

**Parámetros:** session: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore.Session, command: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation, identity: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, intentId: long, expectedRevision: long, verifiedContentVersion: string, dispatchEnabled: bool.

| Parámetro | Significado real |
|---|---|
| session | Transacción compartida con el registro del comando. |
| command | Comando nuevo cuyo estado de aceptación refleja la pausa efectiva. |
| identity | Identidad documental acreditada. |
| intentId | Intención fallida objetivo. |
| expectedRevision | Revisión esperada por el administrador. |
| verifiedContentVersion | Versión física comprobada por el servicio antes de la transacción. |
| dispatchEnabled | Gate de despacho del servidor. |

**Retorno:** `System.Threading.Tasks.Task`. Tarea que confirma la preparación o lanza un conflicto que revierte también el comando.

**Errores/excepciones:** RETRY_NOT_RECOVERABLE para versión/estado/lease/fallo hijo no recuperable; REVISION_CONFLICT para CAS fallido; JOB_IDENTITY_MISMATCH/PROCESSOR_JOB_MISSING para inconsistencias. Hijos queued/processing/retry_pending bloquean; no reescribe sus estados en HTTP.

**Dependencias:** store: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore, backfillRepository: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingBackfillRepository? = null Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs), [ StorageProcessingAdministrativeBackfillTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeBackfillTests.cs), [ StorageProcessingAdministrativeOperationRepositoryTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeOperationRepositoryTests.cs), [ StorageProcessingAdministrativeRetryTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeRetryTests.cs) cubren la pieza a través de sus entradas; no se afirma cobertura individual de cada helper. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrativeOperationRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperationRepository.PrepararReintentoAsync`0(:StorageProcessingStore.Session,:StorageProcessingAdministrativeOperation,:StorageProcessingIdentity,:long,:long,:string,:bool)``; hash miembro `e629b88c526fe516f0e8b0d94cb86edb649fa597b20ff0080bf9e0230f58e971` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingAdministrativeOperationRepository.RegistrarBackfillAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperationRepository`. Acceso Public.

**Firma exacta:**

```text
RegistrarBackfillAsync(identity: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, idempotencyKey: string, batchSize: int, dispatchEnabled: bool, actorId: int, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation>
```

**Responsabilidad:** Confirma el registro administrativo y el backfill existente en un único commit/rollback sin ejecutar trabajo.

**Validaciones y comportamiento:** Registra comando y backfill existente en la misma sesión transaccional; enlaza su ID y conserva replay, gate y pausa. No crea un worker ni invoca extracción.

**Parámetros:** identity: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, idempotencyKey: string, batchSize: int, dispatchEnabled: bool, actorId: int, requestId: string, cancellationToken: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| identity | Identidad acreditada del gabinete, sin significado de permiso de lectura. |
| idempotencyKey | Clave administrativa del cliente. |
| batchSize | Tamaño de lote del backfill. |
| dispatchEnabled | Gate de despacho del servidor. |
| actorId | Actor administrativo acreditado. |
| requestId | Correlación original. |
| cancellationToken | Cancelación de la transacción. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation>`. Comando vinculado al checkpoint durable existente o replay equivalente.

**Errores/excepciones:** BACKFILL_INVALID para lote fuera1..100; conflicto canónico409 y causas del alta enlistada. El gate/política no rechazado puede producir comando y recorrido paused.

**Dependencias:** store: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore, backfillRepository: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingBackfillRepository? = null Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrativeBackfillTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeBackfillTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrativeOperationRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperationRepository.RegistrarBackfillAsync`0(:StorageProcessingIdentity,:string,:int,:bool,:int,:string,:CancellationToken)``; hash miembro `12edb66763e12db069f40940593c462f6830efe429bfedfc1c314844cf8f744d` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingAdministrativeOperationRepository.RegistrarComandoAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperationRepository`. Acceso Public.

**Firma exacta:**

```text
RegistrarComandoAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, cabinet: string, kind: string, targetId: long?, expectedRevision: long, idempotencyKey: string, canonicalPayload: string, actorId: int, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation>
```

**Responsabilidad:** Registra un comando o recupera su replay equivalente sin modificar actor, revisión ni correlación originales.

**Validaciones y comportamiento:** Registra identidad/payload canónico y devuelve replay equivalente preservando actor y requestId originales. Es persistencia interna; no sustituye los casos atómicos ni una autorización administrativa.

**Parámetros:** scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, cabinet: string, kind: string, targetId: long?, expectedRevision: long, idempotencyKey: string, canonicalPayload: string, actorId: int, requestId: string, cancellationToken: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| scope | Base y ámbito resueltos por el servidor. |
| cabinet | Gabinete canónico acreditado. |
| kind | Tipo permitido de comando administrativo. |
| targetId | Objetivo del comando; null solo para nuevo backfill. |
| expectedRevision | Revisión esperada incluida en la comparación del payload. |
| idempotencyKey | Clave de repetición, sin significado de autorización. |
| canonicalPayload | Payload funcional canónico sin secretos ni ubicación física. |
| actorId | Actor administrativo acreditado. |
| requestId | Correlación que se conserva en el comando nuevo. |
| cancellationToken | Cancelación del registro. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation>`. Registro único o replay equivalente; payload distinto produce conflicto conservando la causa.

**Errores/excepciones:** Los fallos de capas llamadas se propagan hacia la frontera correspondiente, con causa interna preservada. No serializar Exception.Message. Códigos posibles de la clase: STORAGE_PROCESSING_OPERATION_INVALID, STORAGE_PROCESSING_OPERATION_CONFLICT, STORAGE_PROCESSING_INTENT_NOT_FOUND, STORAGE_PROCESSING_REVISION_CONFLICT, STORAGE_PROCESSING_RETRY_NOT_RECOVERABLE, STORAGE_PROCESSING_JOB_IDENTITY_MISMATCH, STORAGE_PROCESSING_PROCESSOR_JOB_MISSING, STORAGE_PROCESSING_DISPATCH_FAILED, STORAGE_PROCESSING_BACKFILL_INVALID, STORAGE_PROCESSING_OPERATION_NOT_FOUND, STORAGE_PROCESSING_IDENTITY_CONFLICT, STORAGE_PROCESSING_BACKFILL_NOT_FOUND. Esta lista es por clase y no afirma que cada rama se emita desde este método.

**Dependencias:** store: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore, backfillRepository: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingBackfillRepository? = null Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrativeOperationRepositoryTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeOperationRepositoryTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrativeOperationRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperationRepository.RegistrarComandoAsync`0(:StorageProcessingScope,:string,:string,:long?,:long,:string,:string,:int,:string,:CancellationToken)``; hash miembro `69a956faad257645763848cfbc6e652060f5267a302403c78be61498c30875e0` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingAdministrativeOperationRepository.RegistrarConTransicionAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperationRepository`. Acceso Private.

**Firma exacta:**

```text
RegistrarConTransicionAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, cabinet: string, kind: string, targetId: long?, expectedRevision: long, idempotencyKey: string, canonicalPayload: string, actorId: int, requestId: string, transition: System.Func<MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore.Session, MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation, System.Threading.Tasks.Task>?, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation>
```

**Responsabilidad:** Comparte registro idempotente y mutación interna; el replay se resuelve antes de volver a ejecutar la transición.

**Validaciones y comportamiento:** Factoriza identidad idempotente y transición interna opcional dentro de la misma transacción; compara payload antes del replay y maneja carrera por clave única sin borrar la causa.

**Parámetros:** scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, cabinet: string, kind: string, targetId: long?, expectedRevision: long, idempotencyKey: string, canonicalPayload: string, actorId: int, requestId: string, transition: System.Func<MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore.Session, MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation, System.Threading.Tasks.Task>?, cancellationToken: System.Threading.CancellationToken.

| Parámetro | Significado real |
|---|---|
| scope | Ámbito del servidor. |
| cabinet | Gabinete canónico acreditado. |
| kind | Tipo de comando. |
| targetId | Objetivo según tipo. |
| expectedRevision | Revisión esperada del objetivo. |
| idempotencyKey | Clave de replay. |
| canonicalPayload | Payload canónico funcional. |
| actorId | Actor administrativo. |
| requestId | Correlación original. |
| transition | Mutación interna opcional que comparte commit y rollback con el comando. |
| cancellationToken | Cancelación de la transacción. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation>`. Registro nuevo confirmado junto a la mutación o replay original sin mutación.

**Errores/excepciones:** OPERATION_INVALID si cabinet/actor/kind/target/revisión no son válidos; OPERATION_CONFLICT si replay difiere. Carrera DuplicateKey hace rollback y nueva consulta equivalente; si no aparece registro equivalente, conflicto. Un fallo de transición no deja comando aceptado por separado.

**Dependencias:** store: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore, backfillRepository: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingBackfillRepository? = null Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs), [ StorageProcessingAdministrativeBackfillTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeBackfillTests.cs), [ StorageProcessingAdministrativeOperationRepositoryTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeOperationRepositoryTests.cs), [ StorageProcessingAdministrativeRetryTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeRetryTests.cs) cubren la pieza a través de sus entradas; no se afirma cobertura individual de cada helper. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrativeOperationRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperationRepository.RegistrarConTransicionAsync`0(:StorageProcessingScope,:string,:string,:long?,:long,:string,:string,:int,:string,:Func<StorageProcessingStore.Session, StorageProcessingAdministrativeOperation, Task>?,:CancellationToken)``; hash miembro `56027316372fe3b931e5755fdc33753c18ed0300852e6e6b679d0e1ab7940e5d` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingAdministrativeOperationRepository.RegistrarReanudacionAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperationRepository`. Acceso Public.

**Firma exacta:**

```text
RegistrarReanudacionAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, original: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation, expectedRevision: long, idempotencyKey: string, verifiedContentVersion: string?, dispatchEnabled: bool, actorId: int, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation>
```

**Responsabilidad:** Registra reanudación idempotente y cambia el recurso original en la misma transacción, conservando su identidad pública.

**Validaciones y comportamiento:** Acredita operación original en la transacción y reanuda backfill o intención con CAS/lease y gate actuales; la identidad pública sigue siendo la original y el comando resume es privado.

**Parámetros:** scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, original: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation, expectedRevision: long, idempotencyKey: string, verifiedContentVersion: string?, dispatchEnabled: bool, actorId: int, requestId: string, cancellationToken: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| scope | Base y ámbito del servidor. |
| original | Operación original previamente acreditada. |
| expectedRevision | Revisión del backfill o intención subyacente. |
| idempotencyKey | Clave de reanudación acotada a la operación original. |
| verifiedContentVersion | Versión física comprobada para reanudación de retry; null en backfill. |
| dispatchEnabled | Gate de despacho del servidor. |
| actorId | Actor administrativo acreditado. |
| requestId | Correlación de la reanudación. |
| cancellationToken | Cancelación de la transacción. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation>`. Comando de reanudación privado; la frontera devuelve la identidad pública de la operación original.

**Errores/excepciones:** Reacredita original en scope y kind; recurso404, revisión/lease/estado409, payload409 o causa DB. Resume de retry conserva validaciones de versión; backfill requiere paused/failed y no reinicia checkpoint.

**Dependencias:** store: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore, backfillRepository: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingBackfillRepository? = null Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrativeBackfillTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeBackfillTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrativeOperationRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperationRepository.RegistrarReanudacionAsync`0(:StorageProcessingScope,:StorageProcessingAdministrativeOperation,:long,:string,:string?,:bool,:int,:string,:CancellationToken)``; hash miembro `baf6a12b2dd68085c57094a01a62171e1341f5a0d27ab5ac04a83b5483f317b0` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingAdministrativeOperationRepository.RegistrarReintentoAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperationRepository`. Acceso Public.

**Firma exacta:**

```text
RegistrarReintentoAsync(identity: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, intentId: long, expectedRevision: long, idempotencyKey: string, verifiedContentVersion: string, dispatchEnabled: bool, actorId: int, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation>
```

**Responsabilidad:** Confirma comando y transición de reintento en una transacción, sin encolar ni ejecutar OCR dentro de HTTP.

**Validaciones y comportamiento:** Comparte commit/rollback de comando y preparación de intención; la versión física la acredita previamente el servicio. Replay evita repetir transición; no crea ni cambia estados de jobs desde HTTP.

**Parámetros:** identity: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, intentId: long, expectedRevision: long, idempotencyKey: string, verifiedContentVersion: string, dispatchEnabled: bool, actorId: int, requestId: string, cancellationToken: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| identity | Identidad de documento autorizada y resuelta en servidor. |
| intentId | Intención fallida que se solicita recuperar. |
| expectedRevision | Revisión observada por el administrador. |
| idempotencyKey | Clave del comando que se conserva en replay. |
| verifiedContentVersion | Versión del conjunto que el servicio acaba de verificar sin escrituras. |
| dispatchEnabled | Gate de despacho del servidor; no proviene del cliente. |
| actorId | Actor administrativo acreditado. |
| requestId | Correlación de aceptación. |
| cancellationToken | Cancelación de la transacción. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation>`. Operación original en replay o nueva aceptación atómica; conflicto ante estado, versión, revisión o lease incompatible.

**Errores/excepciones:** Valida versión requerida y delega al registro atómico/PrepararReintentoAsync: OPERATION_INVALID/OPERATION_CONFLICT, revisión/estado/lease409 y DB500. No lanza el proveedor OCR desde esta función.

**Dependencias:** store: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore, backfillRepository: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingBackfillRepository? = null Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs), [ StorageProcessingAdministrativeBackfillTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeBackfillTests.cs), [ StorageProcessingAdministrativeRetryTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeRetryTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrativeOperationRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperationRepository.RegistrarReintentoAsync`0(:StorageProcessingIdentity,:long,:long,:string,:string,:bool,:int,:string,:CancellationToken)``; hash miembro `196d4cbe47945602a371ecdf6e89cd3cf1be813fc2776dd4557cf8909a541e42` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

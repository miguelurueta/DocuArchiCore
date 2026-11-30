# StorageProcessingBackfillRepository

Repo: **MiApp.Repository**. Ruta: `Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingBackfillRepository.cs`.

Alta/reanudación enlistadas; conserva checkpoint y contadores de recorrido anterior.

[Índice](README.md) · [Inventario completo](../04-Funciones.md) · [Contrato HTTP](../05-Contratos-Api.md)

## IStorageProcessingBackfillRepository.ReanudarBackfillEnTransaccionAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingBackfillRepository`. Acceso Public.

**Firma exacta:**

```text
ReanudarBackfillEnTransaccionAsync(session: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore.Session, cabinet: string, id: long, revision: long, actorId: int, requestId: string, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingBackfill>
```

**Responsabilidad:** Reanuda desde el checkpoint existente dentro del commit/rollback de la sesión del comando.

**Validaciones y comportamiento:** Reanuda con revisión esperada, preserva LastDocumentId y contadores, y comparte commit/rollback del comando administrativo; no ejecuta trabajo.

**Parámetros:** session: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore.Session, cabinet: string, id: long, revision: long, actorId: int, requestId: string, token: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| session | Transacción prestada por el repositorio coordinador. |
| cabinet | Gabinete canónico. |
| id | Backfill objetivo. |
| revision | Revisión esperada del backfill. |
| actorId | Actor administrativo. |
| requestId | Correlación de reanudación. |
| token | Cancelación de la transacción. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingBackfill>`. Backfill reanudado o conflicto controlado sin reiniciar su avance.

**Errores/excepciones:** Contrato de la implementación: ausencia/null o bool se conserva según retorno; códigos controlados y propagación de causa según05/08 y persistencia.

**Dependencias:** Tipos/colaboradores indicados en parámetros y03; sin dependencias de constructor adicionales declaradas para este propietario. Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationMigrationTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationMigrationTests.cs), [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs), [ StorageProcessingDispatchRepositoryTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingDispatchRepositoryTests.cs), [ StorageProcessingDispatchServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingDispatchServiceTests.cs) cubren la pieza a través de sus entradas; no se afirma cobertura individual de cada helper. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingBackfillRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingBackfillRepository.ReanudarBackfillEnTransaccionAsync`0(:StorageProcessingStore.Session,:string,:long,:long,:int,:string,:CancellationToken)``; hash miembro `9abed9ff61009dc4cc398736657d66badd9ac56175b002629b7af9f3346b55bd` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## IStorageProcessingBackfillRepository.RegistrarBackfillEnTransaccionAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingBackfillRepository`. Acceso Public.

**Firma exacta:**

```text
RegistrarBackfillEnTransaccionAsync(session: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore.Session, cabinet: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, idempotencyKey: string, batchSize: int, actorId: int, requestId: string, token: System.Threading.CancellationToken = default, initiallyPaused: bool = false): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingBackfill>
```

**Responsabilidad:** Registra el backfill dentro de la transacción del comando sin crear otra conexión, cola ni checkpoint.

**Validaciones y comportamiento:** Comparte la sesión del llamador para alta de backfill y checkpoint inicial; no confirma ni dispone recursos ajenos. El default de interfaz rechaza explícitamente implementaciones no adaptadas.

**Parámetros:** session: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore.Session, cabinet: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, idempotencyKey: string, batchSize: int, actorId: int, requestId: string, token: System.Threading.CancellationToken = default, initiallyPaused: bool = false.

| Parámetro | Significado real |
|---|---|
| session | Transacción prestada por el repositorio coordinador del comando. |
| cabinet | Identidad acreditada del gabinete. |
| idempotencyKey | Clave canónica de repetición del backfill. |
| batchSize | Tamaño de lote entre uno y cien. |
| actorId | Actor administrativo del servidor. |
| requestId | Correlación original. |
| token | Cancelación de la transacción. |
| initiallyPaused | Pausa inicial acorde a la política vigente. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingBackfill>`. Registro durable equivalente o nuevo, sujeto al commit/rollback del propietario de la sesión.

**Errores/excepciones:** Contrato de la implementación: ausencia/null o bool se conserva según retorno; códigos controlados y propagación de causa según05/08 y persistencia.

**Dependencias:** Tipos/colaboradores indicados en parámetros y03; sin dependencias de constructor adicionales declaradas para este propietario. Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationMigrationTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationMigrationTests.cs), [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs), [ StorageProcessingDispatchRepositoryTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingDispatchRepositoryTests.cs), [ StorageProcessingDispatchServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingDispatchServiceTests.cs) cubren la pieza a través de sus entradas; no se afirma cobertura individual de cada helper. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingBackfillRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingBackfillRepository.RegistrarBackfillEnTransaccionAsync`0(:StorageProcessingStore.Session,:StorageProcessingIdentity,:string,:int,:int,:string,:CancellationToken,:bool)``; hash miembro `13890d5be6b827a15a983b7f9548aa263538c3288dd9bc9acd187c2275cebe4a` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## IStorageProcessingBackfillRepository.ResumeAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingBackfillRepository`. Acceso Public.

**Firma exacta:**

```text
ResumeAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, cabinet: string, id: long, revision: long, actorId: int, requestId: string, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingBackfill>
```

**Responsabilidad:** Conserva la reanudación histórica y su checkpoint mediante el núcleo transaccional compartido.

**Validaciones y comportamiento:** Conserva entrada pública y replay compatible de la reanudación anterior; delega el cambio de checkpoint al método enlistado sin abrir otra conexión.

**Parámetros:** scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, cabinet: string, id: long, revision: long, actorId: int, requestId: string, token: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| scope | Base y ámbito del servidor. |
| cabinet | Gabinete canónico. |
| id | Backfill objetivo. |
| revision | Revisión esperada del backfill. |
| actorId | Actor administrativo. |
| requestId | Correlación de reanudación. |
| token | Cancelación de la transacción. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingBackfill>`. Registro existente reanudado o conflicto; conserva ResumeAsync por compatibilidad.

**Errores/excepciones:** Contrato de la implementación: ausencia/null o bool se conserva según retorno; códigos controlados y propagación de causa según05/08 y persistencia.

**Dependencias:** Tipos/colaboradores indicados en parámetros y03; sin dependencias de constructor adicionales declaradas para este propietario. Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationMigrationTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationMigrationTests.cs), [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs), [ StorageProcessingDispatchRepositoryTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingDispatchRepositoryTests.cs), [ StorageProcessingDispatchServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingDispatchServiceTests.cs) cubren la pieza a través de sus entradas; no se afirma cobertura individual de cada helper. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Firma pública previa usada por jobs, backfill, dispatcher o composición de Program; se preserva el contrato y se añade XML/revisión sin renombrado histórico general.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingBackfillRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingBackfillRepository.ResumeAsync`0(:StorageProcessingScope,:string,:long,:long,:int,:string,:CancellationToken)``; hash miembro `20200b3439c627884a69435bc75ac881074722a44f55d3847942d4a1ee8fd055` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## IStorageProcessingBackfillRepository.StartAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingBackfillRepository`. Acceso Public.

**Firma exacta:**

```text
StartAsync(cabinet: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, idempotencyKey: string, batchSize: int, actorId: int, requestId: string, token: System.Threading.CancellationToken = default, initiallyPaused: bool = false): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingBackfill>
```

**Responsabilidad:** Conserva el alta idempotente histórica usando el núcleo transaccional compartido; no ejecuta el recorrido.

**Validaciones y comportamiento:** Conserva la entrada pública de backfill y su firma, delegando la mutación al método enlistado; la transacción sigue siendo del store y se preserva replay previo.

**Parámetros:** cabinet: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, idempotencyKey: string, batchSize: int, actorId: int, requestId: string, token: System.Threading.CancellationToken = default, initiallyPaused: bool = false.

| Parámetro | Significado real |
|---|---|
| cabinet | Identidad acreditada del gabinete. |
| idempotencyKey | Clave canónica de repetición del backfill. |
| batchSize | Tamaño de lote entre uno y cien. |
| actorId | Actor administrativo del servidor. |
| requestId | Correlación original. |
| token | Cancelación de la transacción. |
| initiallyPaused | Pausa inicial acorde a la política vigente. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingBackfill>`. Backfill existente equivalente o nuevo registro durable; conserva la firma StartAsync por compatibilidad.

**Errores/excepciones:** Contrato de la implementación: ausencia/null o bool se conserva según retorno; códigos controlados y propagación de causa según05/08 y persistencia.

**Dependencias:** Tipos/colaboradores indicados en parámetros y03; sin dependencias de constructor adicionales declaradas para este propietario. Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ AgentContextHistoricalCompatibilityTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/AgentContextHistoricalCompatibilityTests.cs), [ AgentContextHistoricalErrorHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/AgentContextHistoricalErrorHttpTests.cs), [ AgentContextHistoricalHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/AgentContextHistoricalHttpTests.cs), [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingAdministrationMigrationTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationMigrationTests.cs), [ StorageProcessingDispatchRepositoryTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingDispatchRepositoryTests.cs), [ StorageProcessingDispatchServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingDispatchServiceTests.cs), [ StorageProcessingHostedTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingHostedTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Firma pública previa usada por jobs, backfill, dispatcher o composición de Program; se preserva el contrato y se añade XML/revisión sin renombrado histórico general.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingBackfillRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingBackfillRepository.StartAsync`0(:StorageProcessingIdentity,:string,:int,:int,:string,:CancellationToken,:bool)``; hash miembro `8904b99246b9411f4b0476307ebd74e4e56beb9156baf015856175c797fab126` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingBackfillRepository.ReanudarBackfillEnTransaccionAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingBackfillRepository`. Acceso Public.

**Firma exacta:**

```text
ReanudarBackfillEnTransaccionAsync(session: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore.Session, cabinet: string, id: long, revision: long, actorId: int, requestId: string, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingBackfill>
```

**Responsabilidad:** Reanuda desde el checkpoint existente dentro del commit/rollback de la sesión del comando.

**Validaciones y comportamiento:** Reanuda con revisión esperada, preserva LastDocumentId y contadores, y comparte commit/rollback del comando administrativo; no ejecuta trabajo.

**Parámetros:** session: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore.Session, cabinet: string, id: long, revision: long, actorId: int, requestId: string, token: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| session | Transacción prestada por el repositorio coordinador. |
| cabinet | Gabinete canónico. |
| id | Backfill objetivo. |
| revision | Revisión esperada del backfill. |
| actorId | Actor administrativo. |
| requestId | Correlación de reanudación. |
| token | Cancelación de la transacción. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingBackfill>`. Backfill reanudado o conflicto controlado sin reiniciar su avance.

**Errores/excepciones:** Los fallos de capas llamadas se propagan hacia la frontera correspondiente, con causa interna preservada. No serializar Exception.Message. Códigos posibles de la clase: STORAGE_PROCESSING_ENLISTED_BACKFILL_REQUIRED, STORAGE_PROCESSING_BACKFILL_NOT_FOUND, STORAGE_PROCESSING_BACKFILL_INVALID, STORAGE_PROCESSING_BACKFILL_CONFLICT, STORAGE_PROCESSING_DISPATCH_OPTIONS_INVALID, STORAGE_PROCESSING_LEASE_LOST, STORAGE_PROCESSING_BACKFILL_PAGE_INVALID, STORAGE_PROCESSING_ERROR_CODE_INVALID, STORAGE_PROCESSING_ADMISSION_INVALID, STORAGE_PROCESSING_JOB_IDENTITY_MISMATCH, STORAGE_PROCESSING_DOCUMENT_DELETED, STORAGE_PROCESSING_REVISION_CONFLICT. Esta lista es por clase y no afirma que cada rama se emita desde este método.

**Dependencias:** store: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore, intents: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIntentRepository Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationMigrationTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationMigrationTests.cs), [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs), [ StorageProcessingDispatchRepositoryTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingDispatchRepositoryTests.cs), [ StorageProcessingDispatchServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingDispatchServiceTests.cs) cubren la pieza a través de sus entradas; no se afirma cobertura individual de cada helper. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingBackfillRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingBackfillRepository.ReanudarBackfillEnTransaccionAsync`0(:StorageProcessingStore.Session,:string,:long,:long,:int,:string,:CancellationToken)``; hash miembro `bf560c53052bdc608f4927f1a309f0ee30f10b9f84b1efb5a6e032257f87e0cc` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingBackfillRepository.RegistrarBackfillEnTransaccionAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingBackfillRepository`. Acceso Public.

**Firma exacta:**

```text
RegistrarBackfillEnTransaccionAsync(session: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore.Session, cabinet: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, idempotencyKey: string, batchSize: int, actorId: int, requestId: string, token: System.Threading.CancellationToken = default, initiallyPaused: bool = false): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingBackfill>
```

**Responsabilidad:** Registra el backfill dentro de la transacción del comando sin crear otra conexión, cola ni checkpoint.

**Validaciones y comportamiento:** Comparte la sesión del llamador para alta de backfill y checkpoint inicial; no confirma ni dispone recursos ajenos. El default de interfaz rechaza explícitamente implementaciones no adaptadas.

**Parámetros:** session: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore.Session, cabinet: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, idempotencyKey: string, batchSize: int, actorId: int, requestId: string, token: System.Threading.CancellationToken = default, initiallyPaused: bool = false.

| Parámetro | Significado real |
|---|---|
| session | Transacción prestada por el repositorio coordinador del comando. |
| cabinet | Identidad acreditada del gabinete. |
| idempotencyKey | Clave canónica de repetición del backfill. |
| batchSize | Tamaño de lote entre uno y cien. |
| actorId | Actor administrativo del servidor. |
| requestId | Correlación original. |
| token | Cancelación de la transacción. |
| initiallyPaused | Pausa inicial acorde a la política vigente. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingBackfill>`. Registro durable equivalente o nuevo, sujeto al commit/rollback del propietario de la sesión.

**Errores/excepciones:** Los fallos de capas llamadas se propagan hacia la frontera correspondiente, con causa interna preservada. No serializar Exception.Message. Códigos posibles de la clase: STORAGE_PROCESSING_ENLISTED_BACKFILL_REQUIRED, STORAGE_PROCESSING_BACKFILL_NOT_FOUND, STORAGE_PROCESSING_BACKFILL_INVALID, STORAGE_PROCESSING_BACKFILL_CONFLICT, STORAGE_PROCESSING_DISPATCH_OPTIONS_INVALID, STORAGE_PROCESSING_LEASE_LOST, STORAGE_PROCESSING_BACKFILL_PAGE_INVALID, STORAGE_PROCESSING_ERROR_CODE_INVALID, STORAGE_PROCESSING_ADMISSION_INVALID, STORAGE_PROCESSING_JOB_IDENTITY_MISMATCH, STORAGE_PROCESSING_DOCUMENT_DELETED, STORAGE_PROCESSING_REVISION_CONFLICT. Esta lista es por clase y no afirma que cada rama se emita desde este método.

**Dependencias:** store: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore, intents: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIntentRepository Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationMigrationTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationMigrationTests.cs), [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs), [ StorageProcessingDispatchRepositoryTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingDispatchRepositoryTests.cs), [ StorageProcessingDispatchServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingDispatchServiceTests.cs) cubren la pieza a través de sus entradas; no se afirma cobertura individual de cada helper. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingBackfillRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingBackfillRepository.RegistrarBackfillEnTransaccionAsync`0(:StorageProcessingStore.Session,:StorageProcessingIdentity,:string,:int,:int,:string,:CancellationToken,:bool)``; hash miembro `342547d03176996b3cbb6bc929e135370fd460618a5e1f29c2ae028dde5f75c0` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingBackfillRepository.ResumeAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingBackfillRepository`. Acceso Public.

**Firma exacta:**

```text
ResumeAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, cabinet: string, id: long, revision: long, actorId: int, requestId: string, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingBackfill>
```

**Responsabilidad:** Conserva la reanudación histórica y su checkpoint mediante el núcleo transaccional compartido.

**Validaciones y comportamiento:** Conserva entrada pública y replay compatible de la reanudación anterior; delega el cambio de checkpoint al método enlistado sin abrir otra conexión.

**Parámetros:** scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, cabinet: string, id: long, revision: long, actorId: int, requestId: string, token: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| scope | Base y ámbito del servidor. |
| cabinet | Gabinete canónico. |
| id | Backfill objetivo. |
| revision | Revisión esperada del backfill. |
| actorId | Actor administrativo. |
| requestId | Correlación de reanudación. |
| token | Cancelación de la transacción. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingBackfill>`. Registro existente reanudado o conflicto; conserva ResumeAsync por compatibilidad.

**Errores/excepciones:** Los fallos de capas llamadas se propagan hacia la frontera correspondiente, con causa interna preservada. No serializar Exception.Message. Códigos posibles de la clase: STORAGE_PROCESSING_ENLISTED_BACKFILL_REQUIRED, STORAGE_PROCESSING_BACKFILL_NOT_FOUND, STORAGE_PROCESSING_BACKFILL_INVALID, STORAGE_PROCESSING_BACKFILL_CONFLICT, STORAGE_PROCESSING_DISPATCH_OPTIONS_INVALID, STORAGE_PROCESSING_LEASE_LOST, STORAGE_PROCESSING_BACKFILL_PAGE_INVALID, STORAGE_PROCESSING_ERROR_CODE_INVALID, STORAGE_PROCESSING_ADMISSION_INVALID, STORAGE_PROCESSING_JOB_IDENTITY_MISMATCH, STORAGE_PROCESSING_DOCUMENT_DELETED, STORAGE_PROCESSING_REVISION_CONFLICT. Esta lista es por clase y no afirma que cada rama se emita desde este método.

**Dependencias:** store: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore, intents: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIntentRepository Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationMigrationTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationMigrationTests.cs), [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs), [ StorageProcessingDispatchRepositoryTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingDispatchRepositoryTests.cs), [ StorageProcessingDispatchServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingDispatchServiceTests.cs) cubren la pieza a través de sus entradas; no se afirma cobertura individual de cada helper. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Firma pública previa usada por jobs, backfill, dispatcher o composición de Program; se preserva el contrato y se añade XML/revisión sin renombrado histórico general.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingBackfillRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingBackfillRepository.ResumeAsync`0(:StorageProcessingScope,:string,:long,:long,:int,:string,:CancellationToken)``; hash miembro `a7e31d84670d04f0bcd1e51a65ef8faf44d186229097b130ba570386fd3b4dcd` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingBackfillRepository.StartAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingBackfillRepository`. Acceso Public.

**Firma exacta:**

```text
StartAsync(cabinet: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, idempotencyKey: string, batchSize: int, actorId: int, requestId: string, token: System.Threading.CancellationToken = default, initiallyPaused: bool = false): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingBackfill>
```

**Responsabilidad:** Conserva el alta idempotente histórica usando el núcleo transaccional compartido; no ejecuta el recorrido.

**Validaciones y comportamiento:** Conserva la entrada pública de backfill y su firma, delegando la mutación al método enlistado; la transacción sigue siendo del store y se preserva replay previo.

**Parámetros:** cabinet: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, idempotencyKey: string, batchSize: int, actorId: int, requestId: string, token: System.Threading.CancellationToken = default, initiallyPaused: bool = false.

| Parámetro | Significado real |
|---|---|
| cabinet | Identidad acreditada del gabinete. |
| idempotencyKey | Clave canónica de repetición del backfill. |
| batchSize | Tamaño de lote entre uno y cien. |
| actorId | Actor administrativo del servidor. |
| requestId | Correlación original. |
| token | Cancelación de la transacción. |
| initiallyPaused | Pausa inicial acorde a la política vigente. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingBackfill>`. Backfill existente equivalente o nuevo registro durable; conserva la firma StartAsync por compatibilidad.

**Errores/excepciones:** Los fallos de capas llamadas se propagan hacia la frontera correspondiente, con causa interna preservada. No serializar Exception.Message. Códigos posibles de la clase: STORAGE_PROCESSING_ENLISTED_BACKFILL_REQUIRED, STORAGE_PROCESSING_BACKFILL_NOT_FOUND, STORAGE_PROCESSING_BACKFILL_INVALID, STORAGE_PROCESSING_BACKFILL_CONFLICT, STORAGE_PROCESSING_DISPATCH_OPTIONS_INVALID, STORAGE_PROCESSING_LEASE_LOST, STORAGE_PROCESSING_BACKFILL_PAGE_INVALID, STORAGE_PROCESSING_ERROR_CODE_INVALID, STORAGE_PROCESSING_ADMISSION_INVALID, STORAGE_PROCESSING_JOB_IDENTITY_MISMATCH, STORAGE_PROCESSING_DOCUMENT_DELETED, STORAGE_PROCESSING_REVISION_CONFLICT. Esta lista es por clase y no afirma que cada rama se emita desde este método.

**Dependencias:** store: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore, intents: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIntentRepository Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ AgentContextHistoricalCompatibilityTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/AgentContextHistoricalCompatibilityTests.cs), [ AgentContextHistoricalErrorHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/AgentContextHistoricalErrorHttpTests.cs), [ AgentContextHistoricalHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/AgentContextHistoricalHttpTests.cs), [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingAdministrationMigrationTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationMigrationTests.cs), [ StorageProcessingDispatchRepositoryTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingDispatchRepositoryTests.cs), [ StorageProcessingDispatchServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingDispatchServiceTests.cs), [ StorageProcessingHostedTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingHostedTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Firma pública previa usada por jobs, backfill, dispatcher o composición de Program; se preserva el contrato y se añade XML/revisión sin renombrado histórico general.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingBackfillRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingBackfillRepository.StartAsync`0(:StorageProcessingIdentity,:string,:int,:int,:string,:CancellationToken,:bool)``; hash miembro `ed7f652c1e76754ae1ccbf54f1df5ee6d1b02eb52b209b5c21637270e85fcb95` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

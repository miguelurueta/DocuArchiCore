# StorageProcessingDispatchRepository

Repo: **MiApp.Repository**. Ruta: `Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingDispatchRepository.cs`.

Fencing de intención/despacho y recuperación manual por retry_requested sin reemplazar jobs/snapshots.

[Índice](README.md) · [Inventario completo](../04-Funciones.md) · [Contrato HTTP](../05-Contratos-Api.md)

## IStorageProcessingDispatchRepository.RetryFailedChildAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingDispatchRepository`. Acceso Public.

**Firma exacta:**

```text
RetryFailedChildAsync(claim: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingClaim, fileId: long, maxAttempts: int, maxBackoffSeconds: int, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingRetry>
```

**Responsabilidad:** Reintenta un hijo fallido recuperable tras validar lease, política y cupo; una solicitud administrativa habilita un intento explícito sin borrar el historial.

**Validaciones y comportamiento:** Conserva lease, política, cupo y jobs existentes. Solo retry_requested permite un intento manual adicional; contador de intentos se mantiene y el worker hace retry_pending. Regresión automática y manual comprobadas.

**Parámetros:** claim: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingClaim, fileId: long, maxAttempts: int, maxBackoffSeconds: int, token: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| claim | Claim vigente del dispatcher. |
| fileId | Archivo del manifiesto que produjo el hijo. |
| maxAttempts | Límite de reintentos automáticos; un comando manual permite un intento adicional. |
| maxBackoffSeconds | Espera máxima entre reintentos automáticos. |
| token | Cancelación de la transacción. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingRetry>`. Estado de espera, pausa, aceptación o no recuperable; conserva los jobs originales y su contador de intentos.

**Errores/excepciones:** Contrato de la implementación: ausencia/null o bool se conserva según retorno; códigos controlados y propagación de causa según05/08 y persistencia.

**Dependencias:** Tipos/colaboradores indicados en parámetros y03; sin dependencias de constructor adicionales declaradas para este propietario. Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrativeRetryTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeRetryTests.cs), [ StorageProcessingDispatchRepositoryTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingDispatchRepositoryTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Nombre impuesto por la interfaz existente y consumidores previos de AgentContext/dispatcher; se conserva firma sin renombrado histórico general.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingDispatchRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingDispatchRepository.RetryFailedChildAsync`0(:StorageProcessingClaim,:long,:int,:int,:CancellationToken)``; hash miembro `a0f8b326bce62b7c3c3e87425c3c423a5b4fa2acb73e7e10ad6f51d6c0db1254` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingDispatchRepository.ClaimAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingDispatchRepository`. Acceso Public.

**Firma exacta:**

```text
ClaimAsync(identity: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, id: long, revision: long, policy: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingEffectivePolicy, owner: string, leaseSeconds: int, maxConcurrentDocuments: int, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingClaim?>
```

**Responsabilidad:** Adquiere el lease del dispatcher y recupera estado dispatched cuando ya existen jobs confirmados, sin duplicarlos.

**Validaciones y comportamiento:** Conserva adquisición por perfil/política/revisión/lease/cupo. Si hay jobs confirmados al recuperar ready/paused, valida las transiciones existentes y adquiere dispatched para enlazarlos sin duplicación; verificación física ocurre antes de procesar.

**Parámetros:** identity: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, id: long, revision: long, policy: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingEffectivePolicy, owner: string, leaseSeconds: int, maxConcurrentDocuments: int, token: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| identity | Identidad del documento en el ámbito acreditado. |
| id | Intención candidata que se vuelve a bloquear y comprobar. |
| revision | Revisión observada antes de adquirir el lease. |
| policy | Política efectiva que se contrasta con configuración bloqueada. |
| owner | Propietario nuevo y único del lease. |
| leaseSeconds | Caducidad del lease entre diez y3600 segundos. |
| maxConcurrentDocuments | Cupo máximo de documentos compatible con el motor. |
| token | Cancelación de la transacción. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingClaim?>`. Claim adquirido o null ante carrera, cupo, revisión, lease o política incompatibles; conserva jobs y snapshots existentes.

**Errores/excepciones:** Los fallos de capas llamadas se propagan hacia la frontera correspondiente, con causa interna preservada. No serializar Exception.Message. Códigos posibles de la clase: STORAGE_PROCESSING_DISPATCH_OPTIONS_INVALID, STORAGE_PROCESSING_INTENT_NOT_FOUND, STORAGE_PROCESSING_LEASE_LOST, STORAGE_PROCESSING_PROFILE_INVALID, STORAGE_PROCESSING_REVISION_CONFLICT, STORAGE_PROCESSING_LIMIT_INVALID, STORAGE_PROCESSING_ERROR_CODE_INVALID, STORAGE_PROCESSING_FAILURE_CAUSE_REQUIRED, STORAGE_PROCESSING_SHUTDOWN, STORAGE_PROCESSING_MANIFEST_REQUIRED, STORAGE_PROCESSING_FILE_NOT_FOUND, STORAGE_PROCESSING_IDENTITY_CONFLICT, STORAGE_PROCESSING_POLICY_CHANGED, STORAGE_PROCESSING_JOB_IDENTITY_MISMATCH, STORAGE_PROCESSING_PROCESSOR_INVALID, STORAGE_PROCESSING_DOCUMENT_BUSY, STORAGE_PROCESSING_PROFILE_CHANGED, STORAGE_PROCESSING_PROVIDER_BUSY. Esta lista es por clase y no afirma que cada rama se emita desde este método.

**Dependencias:** store: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrativeRetryTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeRetryTests.cs), [ StorageProcessingDispatchRepositoryTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingDispatchRepositoryTests.cs), [ StorageProcessingTextQueryRepositoryTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingTextQueryRepositoryTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Firma pública previa usada por jobs, backfill, dispatcher o composición de Program; se preserva el contrato y se añade XML/revisión sin renombrado histórico general.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingDispatchRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingDispatchRepository.ClaimAsync`0(:StorageProcessingIdentity,:long,:long,:StorageProcessingEffectivePolicy,:string,:int,:int,:CancellationToken)``; hash miembro `ce6a1fb2d1b9a8c852be8fee4864d50fea089c88578baf611e536ab77097cddd` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingDispatchRepository.RetryFailedChildAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingDispatchRepository`. Acceso Public.

**Firma exacta:**

```text
RetryFailedChildAsync(claim: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingClaim, fileId: long, maxAttempts: int, maxBackoffSeconds: int, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingRetry>
```

**Responsabilidad:** Reintenta un hijo fallido recuperable tras validar lease, política y cupo; una solicitud administrativa habilita un intento explícito sin borrar el historial.

**Validaciones y comportamiento:** Conserva lease, política, cupo y jobs existentes. Solo retry_requested permite un intento manual adicional; contador de intentos se mantiene y el worker hace retry_pending. Regresión automática y manual comprobadas.

**Parámetros:** claim: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingClaim, fileId: long, maxAttempts: int, maxBackoffSeconds: int, token: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| claim | Claim vigente del dispatcher. |
| fileId | Archivo del manifiesto que produjo el hijo. |
| maxAttempts | Límite de reintentos automáticos; un comando manual permite un intento adicional. |
| maxBackoffSeconds | Espera máxima entre reintentos automáticos. |
| token | Cancelación de la transacción. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingRetry>`. Estado de espera, pausa, aceptación o no recuperable; conserva los jobs originales y su contador de intentos.

**Errores/excepciones:** Los fallos de capas llamadas se propagan hacia la frontera correspondiente, con causa interna preservada. No serializar Exception.Message. Códigos posibles de la clase: STORAGE_PROCESSING_DISPATCH_OPTIONS_INVALID, STORAGE_PROCESSING_INTENT_NOT_FOUND, STORAGE_PROCESSING_LEASE_LOST, STORAGE_PROCESSING_PROFILE_INVALID, STORAGE_PROCESSING_REVISION_CONFLICT, STORAGE_PROCESSING_LIMIT_INVALID, STORAGE_PROCESSING_ERROR_CODE_INVALID, STORAGE_PROCESSING_FAILURE_CAUSE_REQUIRED, STORAGE_PROCESSING_SHUTDOWN, STORAGE_PROCESSING_MANIFEST_REQUIRED, STORAGE_PROCESSING_FILE_NOT_FOUND, STORAGE_PROCESSING_IDENTITY_CONFLICT, STORAGE_PROCESSING_POLICY_CHANGED, STORAGE_PROCESSING_JOB_IDENTITY_MISMATCH, STORAGE_PROCESSING_PROCESSOR_INVALID, STORAGE_PROCESSING_DOCUMENT_BUSY, STORAGE_PROCESSING_PROFILE_CHANGED, STORAGE_PROCESSING_PROVIDER_BUSY. Esta lista es por clase y no afirma que cada rama se emita desde este método.

**Dependencias:** store: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrativeRetryTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeRetryTests.cs), [ StorageProcessingDispatchRepositoryTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingDispatchRepositoryTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Nombre impuesto por la interfaz existente y consumidores previos de AgentContext/dispatcher; se conserva firma sin renombrado histórico general.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingDispatchRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingDispatchRepository.RetryFailedChildAsync`0(:StorageProcessingClaim,:long,:int,:int,:CancellationToken)``; hash miembro `8c111f59e75994dbd7fa7528b5192895b03add7c1feee4996284bb75447acb73` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

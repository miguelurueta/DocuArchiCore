# StorageProcessingTextVersionService

Repo: **MiApp.Services**. Ruta: `Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingTextVersionService.cs`.

Última intención, existencia y conjunto físico real sin Admission.IsCurrentAsync ni flags OCR como autoridad.

[Índice](README.md) · [Inventario completo](../04-Funciones.md) · [Contrato HTTP](../05-Contratos-Api.md)

## IStorageProcessingTextVersionService.VerificarVersionAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextVersionService`. Acceso Public.

**Firma exacta:**

```text
VerificarVersionAsync(identity: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, intent: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntent, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<bool>
```

**Responsabilidad:** Verifica última intención, existencia y conjunto físico sin marcar obsolete ni crear trabajo.

**Validaciones y comportamiento:** Comprueba identidad, última intención, existencia y conjunto físico; revalida al terminar y no llama IsCurrentAsync ni transiciones. No depende de activación OCR y preserva causas de configuración/datos.

**Parámetros:** identity: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, intent: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntent, cancellationToken: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| identity | Identidad documental autorizada por el caso de uso. |
| intent | Intención que se pretende leer. |
| cancellationToken | Cancelación de comprobaciones y hashing. |

**Retorno:** `System.Threading.Tasks.Task<bool>`. True si la extracción corresponde al conjunto vigente; false para versión sustituida o ausente.

**Errores/excepciones:** IDENTITY_CONFLICT para identidad incompatible; RECOVERY_PLAN_INVALID para snapshot nulo/JSON inválido/versión distinta2. PHYSICAL_CHANGED/PHYSICAL_INCOMPLETE/REPARSE_POINT, FileNotFoundException y DirectoryNotFoundException se traducen a false; otras causas y cancelación se propagan.

**Dependencias:** Tipos/colaboradores indicados en parámetros y03; sin dependencias de constructor adicionales declaradas para este propietario. Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingTextQueryServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingTextQueryServiceTests.cs), [ StorageProcessingTextVersionServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingTextVersionServiceTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingTextVersionService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextVersionService.VerificarVersionAsync`0(:StorageProcessingIdentity,:StorageProcessingIntent,:CancellationToken)``; hash miembro `efc685e741dfe0df602a4e4aeb3feaffd1e5d0c0bbecd631179f9c2b7b324169` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingTextVersionService..ctor

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextVersionService`. Acceso Public.

**Firma exacta:**

```text
.ctor(intents: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIntentRepository, sources: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingFileSourceResolver): No aplica
```

**Responsabilidad:** Reutiliza verificación física pura y conserva la lectura con OCR apagado, sin depender de IsCurrentAsync.

**Validaciones y comportamiento:** Inyecta repositorio de intenciones y verificador de conjunto; construcción no consulta ni cambia estados y no depende de gates OCR.

**Parámetros:** intents: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIntentRepository, sources: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingFileSourceResolver.

| Parámetro | Significado real |
|---|---|
| intents | Lecturas de intención y existencia del documento. |
| sources | Verificador existente del conjunto físico confirmado, sin resolver copias de trabajo. |

**Retorno:** `No aplica`. No retorna un valor; compone dependencias o el registro con los parámetros declarados.

**Errores/excepciones:** La construcción compone dependencias; no promete acceso a datos ni aceptación HTTP. Fallos de uso se describen en los métodos.

**Dependencias:** intents: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIntentRepository, sources: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingFileSourceResolver Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingTextVersionServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingTextVersionServiceTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingTextVersionService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextVersionService.primary(:IStorageProcessingIntentRepository,:IStorageProcessingFileSourceResolver)``; hash miembro `2a7f95a9b9b6b7e57cb5a805b1ecd14d30d01360ebd5676231ba798a5b914f2e` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingTextVersionService.VerificarVersionAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextVersionService`. Acceso Public.

**Firma exacta:**

```text
VerificarVersionAsync(identity: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, intent: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntent, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<bool>
```

**Responsabilidad:** Verifica última intención, existencia y conjunto físico sin marcar obsolete ni crear trabajo.

**Validaciones y comportamiento:** Comprueba identidad, última intención, existencia y conjunto físico; revalida al terminar y no llama IsCurrentAsync ni transiciones. No depende de activación OCR y preserva causas de configuración/datos.

**Parámetros:** identity: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, intent: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntent, cancellationToken: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| identity | Ámbito, gabinete y documento acreditados. |
| intent | Intención candidata del mismo documento. |
| cancellationToken | Cancelación del acceso a datos y archivos. |

**Retorno:** `System.Threading.Tasks.Task<bool>`. Vigencia comprobada o false para un conjunto sustituido; errores de configuración/datos conservan su causa.

**Errores/excepciones:** IDENTITY_CONFLICT para identidad incompatible; RECOVERY_PLAN_INVALID para snapshot nulo/JSON inválido/versión distinta2. PHYSICAL_CHANGED/PHYSICAL_INCOMPLETE/REPARSE_POINT, FileNotFoundException y DirectoryNotFoundException se traducen a false; otras causas y cancelación se propagan.

**Dependencias:** intents: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIntentRepository, sources: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingFileSourceResolver Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingTextQueryServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingTextQueryServiceTests.cs), [ StorageProcessingTextVersionServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingTextVersionServiceTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingTextVersionService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextVersionService.VerificarVersionAsync`0(:StorageProcessingIdentity,:StorageProcessingIntent,:CancellationToken)``; hash miembro `20da464fc59316a3855f4e9f142cb60255b090660317d23a5e0f15b87f47f437` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

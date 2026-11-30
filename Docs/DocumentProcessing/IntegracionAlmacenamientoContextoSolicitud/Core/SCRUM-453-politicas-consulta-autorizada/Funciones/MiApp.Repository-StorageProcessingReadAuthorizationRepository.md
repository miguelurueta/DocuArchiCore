# StorageProcessingReadAuthorizationRepository

Repo: **MiApp.Repository**. Ruta: `Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingReadAuthorizationRepository.cs`.

Permisos persistidos actuales: gabinete activo, grupo prioritario, fallback usuario, ambigüedad denegada y existencia documental.

[Índice](README.md) · [Inventario completo](../04-Funciones.md) · [Contrato HTTP](../05-Contratos-Api.md)

## IStorageProcessingReadAuthorizationRepository.ConsultarGabineteVisibleAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingReadAuthorizationRepository`. Acceso Public.

**Firma exacta:**

```text
ConsultarGabineteVisibleAsync(alias: string, daUserId: long, cabinet: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<string?>
```

**Responsabilidad:** Comprueba metadatos de gabinete y permiso vigente con precedencia de grupo sobre usuario.

**Validaciones y comportamiento:** Consulta metadatos activos y permiso persistido de grupo con precedencia, fallback a usuario solo sin fila de grupo y denegación ante ambigüedad; no cachea concesiones ni aplica política OCR como permiso.

**Parámetros:** alias: string, daUserId: long, cabinet: string, cancellationToken: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| alias | Alias acreditado por el servidor. |
| daUserId | Identidad DocuArchi del actor, no su ID administrativo. |
| cabinet | Gabinete seleccionado que se contrasta con metadatos. |
| cancellationToken | Cancelación de las lecturas. |

**Retorno:** `System.Threading.Tasks.Task<string?>`. Gabinete canónico permitido o null ante ausencia, denegación o ambigüedad.

**Errores/excepciones:** Actor/patrón/metadatos/permiso inválidos o ambiguos devuelven null; DATABASE/AUTHORIZATION_FAILED conserva result.Cause en error de Dapper. Alias fuera de catálogo rechaza, nunca se interpola desde body.

**Dependencias:** Tipos/colaboradores indicados en parámetros y03; sin dependencias de constructor adicionales declaradas para este propietario. Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingReadAuthorizationTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingReadAuthorizationTests.cs), [ StorageProcessingTextQueryServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingTextQueryServiceTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingReadAuthorizationRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingReadAuthorizationRepository.ConsultarGabineteVisibleAsync`0(:string,:long,:string,:CancellationToken)``; hash miembro `8ad2e41a5bceef8fd122501e799359f687c9f076fac5cc43ac33697102cfe483` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## IStorageProcessingReadAuthorizationRepository.PuedeLeerDocumentoAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingReadAuthorizationRepository`. Acceso Public.

**Firma exacta:**

```text
PuedeLeerDocumentoAsync(daUserId: long, cabinet: string, documentId: long, alias: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<bool>
```

**Responsabilidad:** Comprueba permiso vigente y existencia documental dentro del gabinete acreditado.

**Validaciones y comportamiento:** Revalida permiso y existencia del documento en la tabla acreditada por metadatos; no afirma ACL de módulos no inspeccionados.

**Parámetros:** daUserId: long, cabinet: string, documentId: long, alias: string, cancellationToken: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| daUserId | Actor DocuArchi acreditado. |
| cabinet | Gabinete seleccionado. |
| documentId | Identificador público positivo del documento. |
| alias | Alias del servidor. |
| cancellationToken | Cancelación de la lectura. |

**Retorno:** `System.Threading.Tasks.Task<bool>`. True únicamente con permiso persistido y documento existente; no certifica ACL de otro módulo.

**Errores/excepciones:** documentId no positivo o gabinete no acreditado devuelve false. Error de consulta preserva causa; no convierte falla DB en permiso denegado silencioso.

**Dependencias:** Tipos/colaboradores indicados en parámetros y03; sin dependencias de constructor adicionales declaradas para este propietario. Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingReadAuthorizationTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingReadAuthorizationTests.cs), [ StorageProcessingTextQueryServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingTextQueryServiceTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingReadAuthorizationRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingReadAuthorizationRepository.PuedeLeerDocumentoAsync`0(:long,:string,:long,:string,:CancellationToken)``; hash miembro `c7e3363a01b26b8b34775747a5b3e038c1f20dd47bf7e3d03ec24eab391244ea` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingReadAuthorizationRepository..ctor

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingReadAuthorizationRepository`. Acceso Public.

**Firma exacta:**

```text
.ctor(engine: MiApp.Repository.DataAccess.IDapperCrudEngine, connections: MiApp.Repository.Repositorio.DataAccess.IDbConnectionFactory): No aplica
```

**Responsabilidad:** Centraliza el comportamiento de permisos de gabinete previamente usado por AgentContext, sin depender de ese módulo.

**Validaciones y comportamiento:** Inyecta motor y catálogo de alias; las lecturas de permisos son por petición, sin caché de concesiones ni IO en construcción.

**Parámetros:** engine: MiApp.Repository.DataAccess.IDapperCrudEngine, connections: MiApp.Repository.Repositorio.DataAccess.IDbConnectionFactory.

| Parámetro | Significado real |
|---|---|
| engine | Motor Dapper parametrizado existente. |
| connections | Catálogo de alias configurados en servidor. |

**Retorno:** `No aplica`. No retorna un valor; compone dependencias o el registro con los parámetros declarados.

**Errores/excepciones:** La construcción compone dependencias; no promete acceso a datos ni aceptación HTTP. Fallos de uso se describen en los métodos.

**Dependencias:** engine: MiApp.Repository.DataAccess.IDapperCrudEngine, connections: MiApp.Repository.Repositorio.DataAccess.IDbConnectionFactory Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingReadAuthorizationTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingReadAuthorizationTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingReadAuthorizationRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingReadAuthorizationRepository.primary(:IDapperCrudEngine,:IDbConnectionFactory)``; hash miembro `f0b893f9912ff791563efadee3ad65fa2422edf1a1f012e317d0740bbdbc3936` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingReadAuthorizationRepository.ConsultarFilasAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingReadAuthorizationRepository`. Acceso Private.

**Firma exacta:**

```text
ConsultarFilasAsync<T>(query: MiApp.Repository.DataAccess.QueryOptions, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<T[]>
```

**Responsabilidad:** Ejecuta lecturas parametrizadas preservando causa y rechazando alias fuera del catálogo del servidor.

**Validaciones y comportamiento:** Comprueba alias permitido, ejecuta opciones parametrizadas sin auditoría de contenido y preserva result.Cause en fallo controlado. XML documenta cancelación y proyección genérica.

**Parámetros:** query: MiApp.Repository.DataAccess.QueryOptions, cancellationToken: System.Threading.CancellationToken.

| Parámetro | Significado real |
|---|---|
| query | Consulta construida exclusivamente con identificadores de código o metadatos acreditados. |
| cancellationToken | Cancelación de las lecturas. |

**Retorno:** `System.Threading.Tasks.Task<T[]>`. Filas disponibles; un fallo conserva la causa interna sin publicar SQL ni detalle crudo.

**Errores/excepciones:** UnauthorizedAccessException ante alias fuera de catálogo; AUTHORIZATION_FAILED con result.Cause ante result.Success=false; cancelación se propaga antes/después de Dapper.

**Dependencias:** engine: MiApp.Repository.DataAccess.IDapperCrudEngine, connections: MiApp.Repository.Repositorio.DataAccess.IDbConnectionFactory Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingReadAuthorizationTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingReadAuthorizationTests.cs), [ StorageProcessingTextQueryServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingTextQueryServiceTests.cs) cubren la pieza a través de sus entradas; no se afirma cobertura individual de cada helper. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingReadAuthorizationRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingReadAuthorizationRepository.ConsultarFilasAsync`1(:QueryOptions,:CancellationToken)``; hash miembro `20cce92bb176001a94d746132c1555fcee55ea739b1b5c53deab7f7173683ee3` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingReadAuthorizationRepository.ConsultarGabineteVisibleAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingReadAuthorizationRepository`. Acceso Public.

**Firma exacta:**

```text
ConsultarGabineteVisibleAsync(alias: string, daUserId: long, cabinet: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<string?>
```

**Responsabilidad:** Comprueba metadatos de gabinete y permiso vigente con precedencia de grupo sobre usuario.

**Validaciones y comportamiento:** Consulta metadatos activos y permiso persistido de grupo con precedencia, fallback a usuario solo sin fila de grupo y denegación ante ambigüedad; no cachea concesiones ni aplica política OCR como permiso.

**Parámetros:** alias: string, daUserId: long, cabinet: string, cancellationToken: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| alias | Alias acreditado del servidor. |
| daUserId | Identidad DocuArchi. |
| cabinet | Gabinete que se contrasta con metadatos activos. |
| cancellationToken | Cancelación de las lecturas. |

**Retorno:** `System.Threading.Tasks.Task<string?>`. Nombre canónico permitido o null si no se acredita acceso.

**Errores/excepciones:** Actor/patrón/metadatos/permiso inválidos o ambiguos devuelven null; DATABASE/AUTHORIZATION_FAILED conserva result.Cause en error de Dapper. Alias fuera de catálogo rechaza, nunca se interpola desde body.

**Dependencias:** engine: MiApp.Repository.DataAccess.IDapperCrudEngine, connections: MiApp.Repository.Repositorio.DataAccess.IDbConnectionFactory Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingReadAuthorizationTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingReadAuthorizationTests.cs), [ StorageProcessingTextQueryServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingTextQueryServiceTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingReadAuthorizationRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingReadAuthorizationRepository.ConsultarGabineteVisibleAsync`0(:string,:long,:string,:CancellationToken)``; hash miembro `2539b070f0cbcee3cfbd20972fe5c2b283f1c688b60890ff2e3c1596639fd0f9` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingReadAuthorizationRepository.PuedeLeerDocumentoAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingReadAuthorizationRepository`. Acceso Public.

**Firma exacta:**

```text
PuedeLeerDocumentoAsync(daUserId: long, cabinet: string, documentId: long, alias: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<bool>
```

**Responsabilidad:** Comprueba permiso vigente y existencia documental dentro del gabinete acreditado.

**Validaciones y comportamiento:** Revalida permiso y existencia del documento en la tabla acreditada por metadatos; no afirma ACL de módulos no inspeccionados.

**Parámetros:** daUserId: long, cabinet: string, documentId: long, alias: string, cancellationToken: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| daUserId | Identidad DocuArchi autenticada. |
| cabinet | Gabinete seleccionado. |
| documentId | Documento dentro del gabinete. |
| alias | Alias acreditado del servidor. |
| cancellationToken | Cancelación de las lecturas. |

**Retorno:** `System.Threading.Tasks.Task<bool>`. Permiso de gabinete y existencia; no extiende permisos del módulo consumidor.

**Errores/excepciones:** documentId no positivo o gabinete no acreditado devuelve false. Error de consulta preserva causa; no convierte falla DB en permiso denegado silencioso.

**Dependencias:** engine: MiApp.Repository.DataAccess.IDapperCrudEngine, connections: MiApp.Repository.Repositorio.DataAccess.IDbConnectionFactory Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingReadAuthorizationTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingReadAuthorizationTests.cs), [ StorageProcessingTextQueryServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingTextQueryServiceTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingReadAuthorizationRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingReadAuthorizationRepository.PuedeLeerDocumentoAsync`0(:long,:string,:long,:string,:CancellationToken)``; hash miembro `f91c48377a927713eaf095ffda4aa9fd9fe966342d08f2a60cda50a4134adba4` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

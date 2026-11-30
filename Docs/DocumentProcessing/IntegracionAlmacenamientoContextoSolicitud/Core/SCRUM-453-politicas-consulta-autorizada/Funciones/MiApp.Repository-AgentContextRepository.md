# AgentContextRepository

Repo: **MiApp.Repository**. Ruta: `Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/Comun/AgentContextRepository.cs`.

Consumidor previo adaptado al autorizador común; constructor histórico y wrapping de causa conservados.

[Índice](README.md) · [Inventario completo](../04-Funciones.md) · [Contrato HTTP](../05-Contratos-Api.md)

## AgentContextEvidenceRepository..ctor

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.AgentContext.Comun`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.AgentContext.Comun.AgentContextEvidenceRepository`. Acceso Public.

**Firma exacta:**

```text
.ctor(engine: MiApp.Repository.DataAccess.IDapperCrudEngine, connections: MiApp.Repository.Repositorio.DataAccess.IDbConnectionFactory, readAuthorization: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingReadAuthorizationRepository): No aplica
```

**Responsabilidad:** Conserva la firma de construcción histórica de dos argumentos, incluida su compatibilidad binaria.

**Validaciones y comportamiento:** Preserva constructor público histórico de dos argumentos y añade inyección del lector común mediante sobrecarga de tres; no cambia resolución de consumidores previos.

**Parámetros:** engine: MiApp.Repository.DataAccess.IDapperCrudEngine, connections: MiApp.Repository.Repositorio.DataAccess.IDbConnectionFactory, readAuthorization: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingReadAuthorizationRepository.

| Parámetro | Significado real |
|---|---|
| engine | Motor Dapper existente. |
| connections | Catálogo de alias del servidor. |
| readAuthorization | Contrato común de lectura documental vigente. |

**Retorno:** `No aplica`. No retorna un valor; compone dependencias o el registro con los parámetros declarados.

**Errores/excepciones:** La construcción compone dependencias; no promete acceso a datos ni aceptación HTTP. Fallos de uso se describen en los métodos.

**Dependencias:** engine: MiApp.Repository.DataAccess.IDapperCrudEngine, connections: MiApp.Repository.Repositorio.DataAccess.IDbConnectionFactory, readAuthorization: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingReadAuthorizationRepository Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingReadAuthorizationTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingReadAuthorizationTests.cs) cubren la pieza a través de sus entradas; no se afirma cobertura individual de cada helper. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/Comun/AgentContextRepository.cs:MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.AgentContext.Comun.AgentContextEvidenceRepository.AgentContextEvidenceRepository.ctor(:IDapperCrudEngine,:IDbConnectionFactory)``; hash miembro `17fe9cca8d722063475a5825890c7de8ebdd48f2066f73ed92ad432a957cf160` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## AgentContextEvidenceRepository..ctor

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.AgentContext.Comun`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.AgentContext.Comun.AgentContextEvidenceRepository`. Acceso Public.

**Firma exacta:**

```text
.ctor(engine: MiApp.Repository.DataAccess.IDapperCrudEngine, connections: MiApp.Repository.Repositorio.DataAccess.IDbConnectionFactory): No aplica
```

**Responsabilidad:** Conserva la firma de construcción histórica de dos argumentos, incluida su compatibilidad binaria.

**Validaciones y comportamiento:** Preserva constructor público histórico de dos argumentos y añade inyección del lector común mediante sobrecarga de tres; no cambia resolución de consumidores previos.

**Parámetros:** engine: MiApp.Repository.DataAccess.IDapperCrudEngine, connections: MiApp.Repository.Repositorio.DataAccess.IDbConnectionFactory.

| Parámetro | Significado real |
|---|---|
| engine | Motor Dapper existente. |
| connections | Catálogo de alias del servidor. |
| readAuthorization | Contrato común de lectura documental vigente. |

**Retorno:** `No aplica`. No retorna un valor; compone dependencias o el registro con los parámetros declarados.

**Errores/excepciones:** La construcción compone dependencias; no promete acceso a datos ni aceptación HTTP. Fallos de uso se describen en los métodos.

**Dependencias:** engine: MiApp.Repository.DataAccess.IDapperCrudEngine, connections: MiApp.Repository.Repositorio.DataAccess.IDbConnectionFactory, readAuthorization: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingReadAuthorizationRepository Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingReadAuthorizationTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingReadAuthorizationTests.cs) cubren la pieza a través de sus entradas; no se afirma cobertura individual de cada helper. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/Comun/AgentContextRepository.cs:MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.AgentContext.Comun.AgentContextEvidenceRepository.AgentContextEvidenceRepository.ctor(:IDapperCrudEngine,:IDbConnectionFactory)``; hash miembro `17fe9cca8d722063475a5825890c7de8ebdd48f2066f73ed92ad432a957cf160` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## AgentContextEvidenceRepository.CanReadAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.AgentContext.Comun`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.AgentContext.Comun.AgentContextEvidenceRepository`. Acceso Public.

**Firma exacta:**

```text
CanReadAsync(daUserId: long, cabinet: string, documentId: long, alias: string): System.Threading.Tasks.Task<bool>
```

**Responsabilidad:** Conserva la autorización histórica mediante el lector común sin hacer depender el núcleo de AgentContext.

**Validaciones y comportamiento:** Delega autorización al lector común y conserva envoltura histórica de fallos read-evidence con la causa original; mantiene contrato existente y constructor binario de dos argumentos.

**Parámetros:** daUserId: long, cabinet: string, documentId: long, alias: string.

| Parámetro | Significado real |
|---|---|
| daUserId | Actor DocuArchi acreditado. |
| cabinet | Gabinete que se contrasta con metadatos del servidor. |
| documentId | Documento solicitado dentro del gabinete. |
| alias | Alias acreditado del servidor. |

**Retorno:** `System.Threading.Tasks.Task<bool>`. Acceso histórico permitido o denegado; conserva envoltura de fallos de lectura existente.

**Errores/excepciones:** Los fallos de capas llamadas se propagan hacia la frontera correspondiente, con causa interna preservada. No serializar Exception.Message. Códigos posibles de la clase: STORAGE_PROCESSING_AUTHORIZATION_FAILED. Esta lista es por clase y no afirma que cada rama se emita desde este método.

**Dependencias:** engine: MiApp.Repository.DataAccess.IDapperCrudEngine, connections: MiApp.Repository.Repositorio.DataAccess.IDbConnectionFactory, readAuthorization: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingReadAuthorizationRepository Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingReadAuthorizationTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingReadAuthorizationTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Nombre impuesto por la interfaz existente y consumidores previos de AgentContext/dispatcher; se conserva firma sin renombrado histórico general.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/Comun/AgentContextRepository.cs:MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.AgentContext.Comun.AgentContextEvidenceRepository.CanReadAsync`0(:long,:string,:long,:string)``; hash miembro `4204300a6709a8cfc5ef70db7afa643e14c0d59826581b48fb752119058f8abf` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

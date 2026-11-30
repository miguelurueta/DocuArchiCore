# StorageProcessingTextQueryRepository

Repo: **MiApp.Repository**. Ruta: `Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingTextQueryRepository.cs`.

Selección de última intención y chunks OCR/Office por identidad/artefacto exactos; SQL parametrizado con LIKE literal.

[Índice](README.md) · [Inventario completo](../04-Funciones.md) · [Contrato HTTP](../05-Contratos-Api.md)

## IStorageProcessingTextQueryRepository.ConsultarCandidatosAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextQueryRepository`. Acceso Public.

**Firma exacta:**

```text
ConsultarCandidatosAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, cabinet: string, documentId: long?, limit: int, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingQueryCandidate>>
```

**Responsabilidad:** Selecciona como máximo un candidato reciente por documento del gabinete acreditado.

**Validaciones y comportamiento:** Selecciona última intención por documento del scope/gabinete y permite detectar exceso mediante límite interno. No presenta esta selección como página pública ni certifica autorización/frescura.

**Parámetros:** scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, cabinet: string, documentId: long?, limit: int, cancellationToken: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| scope | Ámbito del servidor. |
| cabinet | Gabinete canónico autorizado. |
| documentId | Documento opcional que restringe la selección. |
| limit | Límite de candidatos; permite solicitar uno adicional para detectar exceso. |
| cancellationToken | Cancelación de la lectura. |

**Retorno:** `System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingQueryCandidate>>`. Candidatos internos, sin certificar por sí solos permiso, disponibilidad ni versión física.

**Errores/excepciones:** Contrato de la implementación: ausencia/null o bool se conserva según retorno; códigos controlados y propagación de causa según05/08 y persistencia.

**Dependencias:** Tipos/colaboradores indicados en parámetros y03; sin dependencias de constructor adicionales declaradas para este propietario. Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingTextQueryRepositoryTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingTextQueryRepositoryTests.cs), [ StorageProcessingTextQueryServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingTextQueryServiceTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingTextQueryRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextQueryRepository.ConsultarCandidatosAsync`0(:StorageProcessingScope,:string,:long?,:int,:CancellationToken)``; hash miembro `5ccaf7b192305873962e4eda3c10fec2c489f8bb8b4f7b47aee984a93768dd9e` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## IStorageProcessingTextQueryRepository.ConsultarFragmentosAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextQueryRepository`. Acceso Public.

**Firma exacta:**

```text
ConsultarFragmentosAsync(identity: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, intentId: long, fileId: long, artifactId: long, processor: string, literal: string?, limit: int, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingQueryChunk>>
```

**Responsabilidad:** Lee o busca literalmente fragmentos acotados del archivo y artefacto verificados.

**Validaciones y comportamiento:** Consulta OCR/Office con filtros de identidad y LIKE escapado; genera referencia canónica y devuelve colección interna, sin paginación pública prematura.

**Parámetros:** identity: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, intentId: long, fileId: long, artifactId: long, processor: string, literal: string?, limit: int, cancellationToken: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| identity | Identidad documental del servidor. |
| intentId | Intención de versión candidata. |
| fileId | Archivo del manifiesto. |
| artifactId | Artefacto acreditado por la inspección del servicio. |
| processor | Tipo OCR/Office del dispatch, sin distinguir mayúsculas. |
| literal | Texto literal opcional; null permite leer todos los fragmentos del presupuesto. |
| limit | Máximo de filas a recuperar, sin paginación pública. |
| cancellationToken | Cancelación de la lectura. |

**Retorno:** `System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingQueryChunk>>`. Fragmentos internos con referencia exacta; el servicio revalida antes de contar/paginar públicamente.

**Errores/excepciones:** Contrato de la implementación: ausencia/null o bool se conserva según retorno; códigos controlados y propagación de causa según05/08 y persistencia.

**Dependencias:** Tipos/colaboradores indicados en parámetros y03; sin dependencias de constructor adicionales declaradas para este propietario. Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingTextQueryRepositoryTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingTextQueryRepositoryTests.cs), [ StorageProcessingTextQueryServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingTextQueryServiceTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingTextQueryRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextQueryRepository.ConsultarFragmentosAsync`0(:StorageProcessingIdentity,:long,:long,:long,:string,:string?,:int,:CancellationToken)``; hash miembro `d357d44580ecff53033cd6d5eeaaaa2be65342169ea25f2ecf0e06e4835bc4a7` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## IStorageProcessingTextQueryRepository.ContarFragmentosAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextQueryRepository`. Acceso Public.

**Firma exacta:**

```text
ContarFragmentosAsync(identity: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, intentId: long, fileId: long, artifactId: long, processor: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<long>
```

**Responsabilidad:** Cuenta fragmentos de un archivo y artefacto acreditados para controlar el presupuesto antes de buscar.

**Validaciones y comportamiento:** Cuenta fragmentos enlazados a intención/manifiesto/documento/artefacto/procesador acreditados para limitar costo antes del filtro literal, sin total global.

**Parámetros:** identity: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, intentId: long, fileId: long, artifactId: long, processor: string, cancellationToken: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| identity | Identidad documental del servidor. |
| intentId | Intención de la versión candidata. |
| fileId | Archivo del manifiesto. |
| artifactId | Artefacto que el servicio verificó disponible. |
| processor | Tipo OCR/Office del dispatch, sin distinguir mayúsculas. |
| cancellationToken | Cancelación de la lectura. |

**Retorno:** `System.Threading.Tasks.Task<long>`. Total de fragmentos vinculados a esa identidad, nunca un total global.

**Errores/excepciones:** Contrato de la implementación: ausencia/null o bool se conserva según retorno; códigos controlados y propagación de causa según05/08 y persistencia.

**Dependencias:** Tipos/colaboradores indicados en parámetros y03; sin dependencias de constructor adicionales declaradas para este propietario. Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingTextQueryRepositoryTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingTextQueryRepositoryTests.cs), [ StorageProcessingTextQueryServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingTextQueryServiceTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingTextQueryRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextQueryRepository.ContarFragmentosAsync`0(:StorageProcessingIdentity,:long,:long,:long,:string,:CancellationToken)``; hash miembro `f27e324ba3edb0ec91f2f7cbab0c1038e57ee710d6870e16c037a1e32b0e1d01` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingTextQueryRepository..ctor

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryRepository`. Acceso Public.

**Firma exacta:**

```text
.ctor(store: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore, engine: MiApp.Repository.DataAccess.IDapperCrudEngine): No aplica
```

**Responsabilidad:** Usa Dapper parametrizado y tablas OCR/Office existentes, sin índices o motores nuevos.

**Validaciones y comportamiento:** Inyecta store y motor de lecturas parametrizadas; identificadores SQL salen del código y no ejecuta consultas en construcción.

**Parámetros:** store: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore, engine: MiApp.Repository.DataAccess.IDapperCrudEngine.

| Parámetro | Significado real |
|---|---|
| store | Store responsable de transacciones y causas de persistencia. |
| engine | Motor Dapper de lectura compartido por la aplicación. |

**Retorno:** `No aplica`. No retorna un valor; compone dependencias o el registro con los parámetros declarados.

**Errores/excepciones:** La construcción compone dependencias; no promete acceso a datos ni aceptación HTTP. Fallos de uso se describen en los métodos.

**Dependencias:** store: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore, engine: MiApp.Repository.DataAccess.IDapperCrudEngine Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingTextQueryRepositoryTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingTextQueryRepositoryTests.cs), [ StorageProcessingTextQueryServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingTextQueryServiceTests.cs) cubren la pieza a través de sus entradas; no se afirma cobertura individual de cada helper. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingTextQueryRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryRepository.primary(:StorageProcessingStore,:IDapperCrudEngine)``; hash miembro `76d04897d6e9b1f4872968a4ba23384675a77200c73baaf59626e16d79af3bcd` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingTextQueryRepository.ConsultarCandidatosAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryRepository`. Acceso Public.

**Firma exacta:**

```text
ConsultarCandidatosAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, cabinet: string, documentId: long?, limit: int, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingQueryCandidate>>
```

**Responsabilidad:** Selecciona como máximo un candidato reciente por documento del gabinete acreditado.

**Validaciones y comportamiento:** Selecciona última intención por documento del scope/gabinete y permite detectar exceso mediante límite interno. No presenta esta selección como página pública ni certifica autorización/frescura.

**Parámetros:** scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, cabinet: string, documentId: long?, limit: int, cancellationToken: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| scope | Base y ámbito acreditados. |
| cabinet | Gabinete canónico. |
| documentId | Restricción documental opcional. |
| limit | Límite entre uno y mil para controlar candidatos. |
| cancellationToken | Cancelación de la lectura. |

**Retorno:** `System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingQueryCandidate>>`. Candidatos ordenados internamente que aún requieren autorización y vigencia físicas.

**Errores/excepciones:** Los fallos de capas llamadas se propagan hacia la frontera correspondiente, con causa interna preservada. No serializar Exception.Message. Códigos posibles de la clase: STORAGE_PROCESSING_QUERY_INVALID, STORAGE_PROCESSING_DATABASE_FAILED. Esta lista es por clase y no afirma que cada rama se emita desde este método.

**Dependencias:** store: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore, engine: MiApp.Repository.DataAccess.IDapperCrudEngine Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingTextQueryRepositoryTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingTextQueryRepositoryTests.cs), [ StorageProcessingTextQueryServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingTextQueryServiceTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingTextQueryRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryRepository.ConsultarCandidatosAsync`0(:StorageProcessingScope,:string,:long?,:int,:CancellationToken)``; hash miembro `6477781900ebdda7f28bdd0547c38211dc849af242adb0ea6642321b7b7d6d3c` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingTextQueryRepository.ConsultarFragmentosAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryRepository`. Acceso Public.

**Firma exacta:**

```text
ConsultarFragmentosAsync(identity: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, intentId: long, fileId: long, artifactId: long, processor: string, literal: string?, limit: int, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingQueryChunk>>
```

**Responsabilidad:** Lee o busca literalmente fragmentos acotados del archivo y artefacto verificados.

**Validaciones y comportamiento:** Consulta OCR/Office con filtros de identidad y LIKE escapado; genera referencia canónica y devuelve colección interna, sin paginación pública prematura.

**Parámetros:** identity: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, intentId: long, fileId: long, artifactId: long, processor: string, literal: string?, limit: int, cancellationToken: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| identity | Identidad del documento acreditado. |
| intentId | Intención candidata. |
| fileId | Archivo del manifiesto. |
| artifactId | Artefacto verificado disponible. |
| processor | Tipo OCR/Office del dispatch, sin distinguir mayúsculas. |
| literal | Texto literal opcional, no expresión SQL. |
| limit | Límite interno de fragmentos. |
| cancellationToken | Cancelación de la lectura. |

**Retorno:** `System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingQueryChunk>>`. Fragmentos de la identidad y artefacto con referencias canónicas reproducibles.

**Errores/excepciones:** Los fallos de capas llamadas se propagan hacia la frontera correspondiente, con causa interna preservada. No serializar Exception.Message. Códigos posibles de la clase: STORAGE_PROCESSING_QUERY_INVALID, STORAGE_PROCESSING_DATABASE_FAILED. Esta lista es por clase y no afirma que cada rama se emita desde este método.

**Dependencias:** store: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore, engine: MiApp.Repository.DataAccess.IDapperCrudEngine Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingTextQueryRepositoryTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingTextQueryRepositoryTests.cs), [ StorageProcessingTextQueryServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingTextQueryServiceTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingTextQueryRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryRepository.ConsultarFragmentosAsync`0(:StorageProcessingIdentity,:long,:long,:long,:string,:string?,:int,:CancellationToken)``; hash miembro `f97996e9c7a9d641c9f63b9abaf8d15186d918c90e8e621b49d66c9358ce3181` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingTextQueryRepository.ContarFragmentosAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryRepository`. Acceso Public.

**Firma exacta:**

```text
ContarFragmentosAsync(identity: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, intentId: long, fileId: long, artifactId: long, processor: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<long>
```

**Responsabilidad:** Cuenta fragmentos de un archivo y artefacto acreditados para controlar el presupuesto antes de buscar.

**Validaciones y comportamiento:** Cuenta fragmentos enlazados a intención/manifiesto/documento/artefacto/procesador acreditados para limitar costo antes del filtro literal, sin total global.

**Parámetros:** identity: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, intentId: long, fileId: long, artifactId: long, processor: string, cancellationToken: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| identity | Identidad documental acreditada. |
| intentId | Intención candidata. |
| fileId | Archivo confirmado del manifiesto. |
| artifactId | Artefacto verificado por el servicio. |
| processor | Tipo OCR/Office del dispatch, sin distinguir mayúsculas. |
| cancellationToken | Cancelación de la lectura. |

**Retorno:** `System.Threading.Tasks.Task<long>`. Total del archivo acreditado; no acredita por sí mismo permiso ni vigencia física.

**Errores/excepciones:** Los fallos de capas llamadas se propagan hacia la frontera correspondiente, con causa interna preservada. No serializar Exception.Message. Códigos posibles de la clase: STORAGE_PROCESSING_QUERY_INVALID, STORAGE_PROCESSING_DATABASE_FAILED. Esta lista es por clase y no afirma que cada rama se emita desde este método.

**Dependencias:** store: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore, engine: MiApp.Repository.DataAccess.IDapperCrudEngine Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingTextQueryRepositoryTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingTextQueryRepositoryTests.cs), [ StorageProcessingTextQueryServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingTextQueryServiceTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingTextQueryRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryRepository.ContarFragmentosAsync`0(:StorageProcessingIdentity,:long,:long,:long,:string,:CancellationToken)``; hash miembro `32b66743fdf2a28b56ddee5e3fe822a550c7503db06495ace7b3cbe2bf102073` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingTextQueryRepository.CrearConsultaFragmentos

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryRepository`. Acceso Private.

**Firma exacta:**

```text
CrearConsultaFragmentos(identity: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, intentId: long, fileId: long, artifactId: long, processor: string, literal: string?, limit: int): MiApp.Repository.DataAccess.QueryOptions
```

**Responsabilidad:** Construye únicamente identificadores fijos y joins de identidad; todos los valores se parametrizan.

**Validaciones y comportamiento:** Selecciona únicamente tablas de procesadores fijos, parametriza valores y escapa !/%/_. Joins acreditan artefacto/job/manifiesto y documento; no acepta SQL/tabla del cliente.

**Parámetros:** identity: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, intentId: long, fileId: long, artifactId: long, processor: string, literal: string?, limit: int.

| Parámetro | Significado real |
|---|---|
| identity | Identidad acreditada del documento. |
| intentId | Intención de extracción. |
| fileId | Archivo confirmado del manifiesto. |
| artifactId | Artefacto que se permite consultar. |
| processor | Selecciona las tablas fijas OCR u Office. |
| literal | Contenido literal opcional para LIKE escapado. |
| limit | Límite interno acotado. |

**Retorno:** `MiApp.Repository.DataAccess.QueryOptions`. Opciones SQL parametrizadas, sin SQL, tabla o alias elegidos por el cliente.

**Errores/excepciones:** QUERY_INVALID para identidad/IDs/patrón/límite/processor/literal fuera de reglas. processor se normaliza solo a OCR u OFFICE; ninguna tabla del cliente. No ejecuta SQL en esta función.

**Dependencias:** store: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore, engine: MiApp.Repository.DataAccess.IDapperCrudEngine Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingTextQueryRepositoryTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingTextQueryRepositoryTests.cs), [ StorageProcessingTextQueryServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingTextQueryServiceTests.cs) cubren la pieza a través de sus entradas; no se afirma cobertura individual de cada helper. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingTextQueryRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryRepository.CrearConsultaFragmentos`0(:StorageProcessingIdentity,:long,:long,:long,:string,:string?,:int)``; hash miembro `7b3983bd50b1337515d6507e1b3b1a04c03f40cef49e1d80968ee59c0fc41e31` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

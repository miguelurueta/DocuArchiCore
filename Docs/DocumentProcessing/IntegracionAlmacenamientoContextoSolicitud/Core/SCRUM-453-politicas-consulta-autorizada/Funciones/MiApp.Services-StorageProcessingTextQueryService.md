# StorageProcessingTextQueryService

Repo: **MiApp.Services**. Ruta: `Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingTextQueryService.cs`.

Autorización y vigencia antes de entrega y antes de total/página; presupuesto compartido; GET sin mutación.

[Índice](README.md) · [Inventario completo](../04-Funciones.md) · [Contrato HTTP](../05-Contratos-Api.md)

## IStorageProcessingTextQueryService.BuscarTextoGabineteAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextQueryService`. Acceso Public.

**Firma exacta:**

```text
BuscarTextoGabineteAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingSearchQueryDto, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingSearchPageDto>
```

**Responsabilidad:** Busca literalmente dentro de un gabinete acreditado.

**Validaciones y comportamiento:** Reúne conjunto completo dentro de presupuesto, excluye denegados y versiones sustituidas antes de total/página y revalida gabinete; error de presupuesto no devuelve resultados parciales.

**Parámetros:** request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingSearchQueryDto, cancellationToken: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| request | Consulta, gabinete y paginación acotada. |
| cancellationToken | Cancelación de la petición. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingSearchPageDto>`. Total exacto del conjunto autorizado/vigente y su página; exceso de presupuesto se rechaza sin resultados parciales.

**Errores/excepciones:** QUERY_INVALID/QUERY_BUDGET(400), DOCUMENT_NOT_VISIBLE(404) ante gabinete revocado o documento explícito invisible, configuración/datos500. Candidatos denegados se excluyen antes de total/página; nunca se devuelve éxito parcial por presupuesto.

**Dependencias:** Tipos/colaboradores indicados en parámetros y03; sin dependencias de constructor adicionales declaradas para este propietario. Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingTextQueryServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingTextQueryServiceTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingTextQueryService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextQueryService.BuscarTextoGabineteAsync`0(:StorageProcessingSearchQueryDto,:CancellationToken)``; hash miembro `5c0ff4481b8a2da3aba5b2eb7a1b482570c723108013f7bd379fbf35b30aad29` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## IStorageProcessingTextQueryService.ConsultarTextoDocumentoAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextQueryService`. Acceso Public.

**Firma exacta:**

```text
ConsultarTextoDocumentoAsync(documentId: long, request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryDto, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingDocumentTextDto>
```

**Responsabilidad:** Lee una página de texto de un documento visible y vigente.

**Validaciones y comportamiento:** Autoriza antes de leer y revalida al entregar; distingue excluded/pending/obsolete, versión y archivo solicitado. Pagina solo fragmentos acreditados sin llamar creación de jobs.

**Parámetros:** documentId: long, request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryDto, cancellationToken: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| documentId | Identificador público del documento. |
| request | Gabinete, archivo opcional y paginación. |
| cancellationToken | Cancelación de la petición. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingDocumentTextDto>`. Disponibilidad, versión y fragmentos seguros; invisible produce rechazo controlado.

**Errores/excepciones:** QUERY_INVALID(400), DOCUMENT_NOT_VISIBLE/FILE_NOT_FOUND(404), QUERY_BUDGET(400), QUERY_CONFIGURATION_INVALID/RECOVERY_PLAN_INVALID(500), errores DB preservados. Ausencia de extracción devuelve200 pending/excluded; versión sustituida devuelve200 obsolete sin texto.

**Dependencias:** Tipos/colaboradores indicados en parámetros y03; sin dependencias de constructor adicionales declaradas para este propietario. Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingTextQueryServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingTextQueryServiceTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingTextQueryService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextQueryService.ConsultarTextoDocumentoAsync`0(:long,:StorageProcessingTextQueryDto,:CancellationToken)``; hash miembro `845f85e1bd6a26d081720f1678d638b35554d7a17d741f5b6f9ad38d9aa0cb9d` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingTextQueryService..ctor

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryService`. Acceso Public.

**Firma exacta:**

```text
.ctor(currentUser: MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService, authorization: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingReadAuthorizationRepository, identities: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIdentityResolver, queries: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextQueryRepository, intents: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIntentRepository, policies: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyRepository, dispatches: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingDispatchRepository, results: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingResultService, versions: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextVersionService, limits: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingQueryOptions>): No aplica
```

**Responsabilidad:** Reutiliza identidad, permisos, inspección de archivos y fragmentos comunes sin llamar admisión ni workers.

**Validaciones y comportamiento:** Inyecta identidad DA, autorizador persistido, consultas/repositorios, inspector puro y presupuesto; no usa admisión ni procesamiento como permiso.

**Parámetros:** currentUser: MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService, authorization: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingReadAuthorizationRepository, identities: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIdentityResolver, queries: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextQueryRepository, intents: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIntentRepository, policies: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyRepository, dispatches: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingDispatchRepository, results: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingResultService, versions: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextVersionService, limits: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingQueryOptions>.

| Parámetro | Significado real |
|---|---|
| currentUser | Identidad y alias autenticados del servidor. |
| authorization | Permiso documental persistido y vigente. |
| identities | Resolvedor de gabinete y ámbito de base. |
| queries | Consulta parametrizada de candidatos y fragmentos. |
| intents | Lectura de intención de extracción. |
| policies | Política para distinguir exclusión de ausencia de extracción. |
| dispatches | Lectura de archivos del manifiesto confirmado. |
| results | Inspección existente de archivo/artefacto con publicación deshabilitada. |
| versions | Comprobación pura de vigencia, independiente de flags OCR. |
| limits | Presupuestos de consulta del servidor. |

**Retorno:** `No aplica`. No retorna un valor; compone dependencias o el registro con los parámetros declarados.

**Errores/excepciones:** La construcción compone dependencias; no promete acceso a datos ni aceptación HTTP. Fallos de uso se describen en los métodos.

**Dependencias:** currentUser: MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService, authorization: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingReadAuthorizationRepository, identities: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIdentityResolver, queries: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextQueryRepository, intents: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIntentRepository, policies: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyRepository, dispatches: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingDispatchRepository, results: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingResultService, versions: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextVersionService, limits: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingQueryOptions> Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingTextQueryServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingTextQueryServiceTests.cs) cubren la pieza a través de sus entradas; no se afirma cobertura individual de cada helper. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingTextQueryService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryService.primary(:ICurrentUserService,:IStorageProcessingReadAuthorizationRepository,:IStorageProcessingIdentityResolver,:IStorageProcessingTextQueryRepository,:IStorageProcessingIntentRepository,:IStorageProcessingPolicyRepository,:IStorageProcessingDispatchRepository,:IStorageProcessingResultService,:IStorageProcessingTextVersionService,:IOptions<StorageProcessingQueryOptions>)``; hash miembro `9d821cc897c5c8f77935ea1db0ef12fed0003e867092dac47d11683007620013` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingTextQueryService.AcreditarDocumentoAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryService`. Acceso Private.

**Firma exacta:**

```text
AcreditarDocumentoAsync(context: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryService.ContextoLectura, documentId: long, token: System.Threading.CancellationToken): System.Threading.Tasks.Task
```

**Responsabilidad:** Revalida permiso y existencia del documento sin usar política OCR como autorización.

**Validaciones y comportamiento:** Revalida permiso y existencia sin inferir acceso por política OCR; su retorno es tarea completada o rechazo controlado.

**Parámetros:** context: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryService.ContextoLectura, documentId: long, token: System.Threading.CancellationToken.

| Parámetro | Significado real |
|---|---|
| context | Actor y base acreditados. |
| documentId | Documento público solicitado. |
| token | Cancelación de la lectura. |

**Retorno:** `System.Threading.Tasks.Task`. Tarea completada con acceso o rechazo controlado sin metadatos del documento.

**Errores/excepciones:** DOCUMENT_NOT_VISIBLE cuando el autorizador no acredita permiso actual y existencia; fallos de autorización/datos conservan su causa.

**Dependencias:** currentUser: MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService, authorization: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingReadAuthorizationRepository, identities: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIdentityResolver, queries: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextQueryRepository, intents: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIntentRepository, policies: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyRepository, dispatches: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingDispatchRepository, results: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingResultService, versions: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextVersionService, limits: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingQueryOptions> Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingTextQueryServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingTextQueryServiceTests.cs) cubren la pieza a través de sus entradas; no se afirma cobertura individual de cada helper. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingTextQueryService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryService.AcreditarDocumentoAsync`0(:ContextoLectura,:long,:CancellationToken)``; hash miembro `61705c13ca513bbbf4f7565694a731127c5a28dec42cbedf2c2755921f8dfb59` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingTextQueryService.BuscarTextoGabineteAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryService`. Acceso Public.

**Firma exacta:**

```text
BuscarTextoGabineteAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingSearchQueryDto, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingSearchPageDto>
```

**Responsabilidad:** Busca literalmente dentro de un gabinete acreditado.

**Validaciones y comportamiento:** Reúne conjunto completo dentro de presupuesto, excluye denegados y versiones sustituidas antes de total/página y revalida gabinete; error de presupuesto no devuelve resultados parciales.

**Parámetros:** request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingSearchQueryDto, cancellationToken: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| request | Gabinete, literal y paginación. |
| cancellationToken | Cancelación de la petición. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingSearchPageDto>`. Coincidencias vigentes y autorizadas, sin conteos ni snippets de documentos invisibles.

**Errores/excepciones:** QUERY_INVALID/QUERY_BUDGET(400), DOCUMENT_NOT_VISIBLE(404) ante gabinete revocado o documento explícito invisible, configuración/datos500. Candidatos denegados se excluyen antes de total/página; nunca se devuelve éxito parcial por presupuesto.

**Dependencias:** currentUser: MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService, authorization: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingReadAuthorizationRepository, identities: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIdentityResolver, queries: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextQueryRepository, intents: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIntentRepository, policies: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyRepository, dispatches: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingDispatchRepository, results: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingResultService, versions: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextVersionService, limits: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingQueryOptions> Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingTextQueryServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingTextQueryServiceTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingTextQueryService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryService.BuscarTextoGabineteAsync`0(:StorageProcessingSearchQueryDto,:CancellationToken)``; hash miembro `9c58f570ea79fe0b762ea97ba4147888ea8da343d760b83aedad437174278dc5` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingTextQueryService.ConsultarTextoDocumentoAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryService`. Acceso Public.

**Firma exacta:**

```text
ConsultarTextoDocumentoAsync(documentId: long, request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryDto, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingDocumentTextDto>
```

**Responsabilidad:** Lee una página de texto de un documento visible y vigente.

**Validaciones y comportamiento:** Autoriza antes de leer y revalida al entregar; distingue excluded/pending/obsolete, versión y archivo solicitado. Pagina solo fragmentos acreditados sin llamar creación de jobs.

**Parámetros:** documentId: long, request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryDto, cancellationToken: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| documentId | Documento positivo dentro del gabinete. |
| request | Filtro de archivo y página acotados. |
| cancellationToken | Cancelación de la petición. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingDocumentTextDto>`. Estado real y texto de la versión exacta; no escribe jobs ni intenciones.

**Errores/excepciones:** QUERY_INVALID(400), DOCUMENT_NOT_VISIBLE/FILE_NOT_FOUND(404), QUERY_BUDGET(400), QUERY_CONFIGURATION_INVALID/RECOVERY_PLAN_INVALID(500), errores DB preservados. Ausencia de extracción devuelve200 pending/excluded; versión sustituida devuelve200 obsolete sin texto.

**Dependencias:** currentUser: MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService, authorization: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingReadAuthorizationRepository, identities: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIdentityResolver, queries: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextQueryRepository, intents: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIntentRepository, policies: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyRepository, dispatches: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingDispatchRepository, results: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingResultService, versions: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextVersionService, limits: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingQueryOptions> Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingTextQueryServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingTextQueryServiceTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingTextQueryService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryService.ConsultarTextoDocumentoAsync`0(:long,:StorageProcessingTextQueryDto,:CancellationToken)``; hash miembro `18908ffc092322437d99e5252377846800112950897a3f873bc4271c9413d2f2` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingTextQueryService.CrearExtracto

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryService`. Acceso Private.

**Firma exacta:**

```text
CrearExtracto(text: string, literal: string): string
```

**Responsabilidad:** Recorta alrededor de la coincidencia sin devolver texto fuera del límite público.

**Validaciones y comportamiento:** Recorta alrededor de la coincidencia hasta 320 caracteres; no modifica semántica del collation SQL ni retorna el fragmento completo sin límite.

**Parámetros:** text: string, literal: string.

| Parámetro | Significado real |
|---|---|
| text | Fragmento ya autorizado y vigente. |
| literal | Literal consultado. |

**Retorno:** `string`. Extracto de hasta 320 caracteres; el collation SQL sigue gobernando coincidencias.

**Errores/excepciones:** Sin código funcional propio; entradas internas de fragmentos ya acreditados. Devuelve máximo320 caracteres, con inicio cercano al literal; el collation SQL decide la coincidencia.

**Dependencias:** currentUser: MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService, authorization: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingReadAuthorizationRepository, identities: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIdentityResolver, queries: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextQueryRepository, intents: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIntentRepository, policies: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyRepository, dispatches: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingDispatchRepository, results: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingResultService, versions: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextVersionService, limits: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingQueryOptions> Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingTextQueryServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingTextQueryServiceTests.cs) cubren la pieza a través de sus entradas; no se afirma cobertura individual de cada helper. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingTextQueryService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryService.CrearExtracto`0(:string,:string)``; hash miembro `0e497670802d9414fa9c625fa37db47411e6af29a15c4f446ad733fa4500e67c` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingTextQueryService.EjecutarConPresupuestoAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryService`. Acceso Private.

**Firma exacta:**

```text
EjecutarConPresupuestoAsync<T>(operation: System.Func<MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryService.PresupuestoLectura, System.Threading.CancellationToken, System.Threading.Tasks.Task<T>>, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<T>
```

**Responsabilidad:** Aplica presupuestos de servidor y cancelación cooperativa sin convertir una cancelación del cliente en fallo interno.

**Validaciones y comportamiento:** Valida límites del servidor y aplica cancelación cooperativa; conserva cancelación del cliente y traduce vencimiento propio a rechazo por presupuesto, sin prometer deadline SQL estricto.

**Parámetros:** operation: System.Func<MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryService.PresupuestoLectura, System.Threading.CancellationToken, System.Threading.Tasks.Task<T>>, cancellationToken: System.Threading.CancellationToken.

| Parámetro | Significado real |
|---|---|
| operation | Lectura autorizada que comparte el presupuesto completo. |
| cancellationToken | Cancelación externa de la petición. |

**Retorno:** `System.Threading.Tasks.Task<T>`. Resultado completo o rechazo controlado por presupuesto, nunca una página parcial.

**Errores/excepciones:** QUERY_CONFIGURATION_INVALID para límites fuera de rango; vencimiento del token propio se traduce a QUERY_BUDGET con causa. Cancelación del cliente se propaga como OperationCanceledException; no se transforma en500 ni se devuelve página parcial.

**Dependencias:** currentUser: MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService, authorization: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingReadAuthorizationRepository, identities: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIdentityResolver, queries: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextQueryRepository, intents: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIntentRepository, policies: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyRepository, dispatches: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingDispatchRepository, results: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingResultService, versions: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextVersionService, limits: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingQueryOptions> Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingTextQueryServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingTextQueryServiceTests.cs) cubren la pieza a través de sus entradas; no se afirma cobertura individual de cada helper. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingTextQueryService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryService.EjecutarConPresupuestoAsync`1(:Func<PresupuestoLectura, CancellationToken, Task<T>>,:CancellationToken)``; hash miembro `ca331b3618f882813e37b3ed11139510dd76ce2fa480266b58e10b58e9aa54d6` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingTextQueryService.LeerDocumentoAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryService`. Acceso Private.

**Firma exacta:**

```text
LeerDocumentoAsync(context: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryService.ContextoLectura, candidate: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingQueryCandidate, fileId: long?, literal: string?, budget: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryService.PresupuestoLectura, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryService.LecturaDocumento>
```

**Responsabilidad:** Inspecciona la versión y artefactos existentes con publicación deshabilitada y reúne fragmentos dentro del presupuesto.

**Validaciones y comportamiento:** Acumula presupuesto de bytes/fragmentos, verifica versión y llama InspectFileAsync con publishLinks=false; distingue disponibilidad, archivo ajeno y fragmentos ausentes sin paginar públicamente.

**Parámetros:** context: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryService.ContextoLectura, candidate: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingQueryCandidate, fileId: long?, literal: string?, budget: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryService.PresupuestoLectura, token: System.Threading.CancellationToken.

| Parámetro | Significado real |
|---|---|
| context | Contexto de gabinete acreditado. |
| candidate | Última intención candidata del documento. |
| fileId | Archivo opcional de lectura directa. |
| literal | Literal opcional para búsqueda SQL. |
| budget | Presupuesto acumulado de toda la petición. |
| token | Cancelación de datos y archivos. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryService.LecturaDocumento>`. Disponibilidad y fragmentos internos sin paginar públicamente.

**Errores/excepciones:** DOCUMENT_NOT_VISIBLE si desaparece intención; RECOVERY_PLAN_INVALID ante snapshot corrupto; QUERY_BUDGET por bytes/chunks; FILE_NOT_FOUND para fileId ajeno al manifiesto inspeccionado. Estados de extracción se devuelven como disponibilidad y diagnóstico, no excepción HTTP del proveedor.

**Dependencias:** currentUser: MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService, authorization: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingReadAuthorizationRepository, identities: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIdentityResolver, queries: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextQueryRepository, intents: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIntentRepository, policies: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyRepository, dispatches: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingDispatchRepository, results: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingResultService, versions: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextVersionService, limits: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingQueryOptions> Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingReadAuthorizationTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingReadAuthorizationTests.cs), [ StorageProcessingTextQueryServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingTextQueryServiceTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingTextQueryService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryService.LeerDocumentoAsync`0(:ContextoLectura,:StorageProcessingQueryCandidate,:long?,:string?,:PresupuestoLectura,:CancellationToken)``; hash miembro `fd1ef65703dbcb47a47463414285b2ba07ebb19374e377d67c8bef2b74be1d73` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingTextQueryService.ProyectarDiagnosticoArchivo

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryService`. Acceso Private.

**Firma exacta:**

```text
ProyectarDiagnosticoArchivo(documentId: long, file: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingFileResult): MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextDiagnosticDto
```

**Responsabilidad:** Proyecta únicamente causas reconocidas del procesador y preserva desconocido como null.

**Validaciones y comportamiento:** Proyecta diagnóstico de archivo autorizado/vigente; reconoce causas OCR/Office con descripciones fijas y sanitización, mantiene desconocido null y nunca devuelve el mensaje del proveedor.

**Parámetros:** documentId: long, file: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingFileResult.

| Parámetro | Significado real |
|---|---|
| documentId | Documento autorizado y vigente de la extracción. |
| file | Inspección interna del archivo, sin mensajes crudos del proveedor. |

**Retorno:** `MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextDiagnosticDto`. Diagnóstico seguro que distingue error de extracción y cero coincidencias.

**Errores/excepciones:** No lanza un error HTTP por extracción fallida; transforma solo códigos conocidos a diagnóstico. Causa desconocida queda null y no usa ErrorMessage del job.

**Dependencias:** currentUser: MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService, authorization: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingReadAuthorizationRepository, identities: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIdentityResolver, queries: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextQueryRepository, intents: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIntentRepository, policies: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyRepository, dispatches: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingDispatchRepository, results: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingResultService, versions: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextVersionService, limits: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingQueryOptions> Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingTextQueryServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingTextQueryServiceTests.cs) cubren la pieza a través de sus entradas; no se afirma cobertura individual de cada helper. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingTextQueryService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryService.ProyectarDiagnosticoArchivo`0(:long,:StorageProcessingFileResult)``; hash miembro `6c497ce7cec0f66cea2c6449cef50e13ce640b5a8afab898ed4a7f1ba1b08fae` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingTextQueryService.ResolverContextoAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryService`. Acceso Private.

**Firma exacta:**

```text
ResolverContextoAsync(cabinet: string, documentId: long?, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryService.ContextoLectura>
```

**Responsabilidad:** Resuelve alias y actor DocuArchi desde sesión y gabinete desde permisos/metadatos del servidor.

**Validaciones y comportamiento:** Resuelve alias autenticado e IdUsuarioDa, no actor administrativo, y obtiene gabinete canónico por permiso/metadatos. Falta de acceso produce rechazo anti-enumeración.

**Parámetros:** cabinet: string, documentId: long?, token: System.Threading.CancellationToken.

| Parámetro | Significado real |
|---|---|
| cabinet | Gabinete solicitado, sin significado de permiso. |
| documentId | Documento opcional para una lectura directa. |
| token | Cancelación de la resolución. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryService.ContextoLectura>`. Contexto acreditado; recurso invisible produce rechazo anti-enumeración.

**Errores/excepciones:** DOCUMENT_NOT_VISIBLE si falta IdUsuarioDa positivo o gabinete permitido; errores de sesión/identity se propagan controlados. Para documentId presente acredita existencia antes de continuar.

**Dependencias:** currentUser: MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService, authorization: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingReadAuthorizationRepository, identities: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIdentityResolver, queries: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextQueryRepository, intents: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIntentRepository, policies: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyRepository, dispatches: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingDispatchRepository, results: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingResultService, versions: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextVersionService, limits: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingQueryOptions> Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingTextQueryServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingTextQueryServiceTests.cs) cubren la pieza a través de sus entradas; no se afirma cobertura individual de cada helper. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingTextQueryService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryService.ResolverContextoAsync`0(:string,:long?,:CancellationToken)``; hash miembro `b08e96fe0e5cbcc6dce33a68731083cad26f57d1407a84070b807d16e7d43ffe` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingTextQueryService.ValidarSolicitud

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryService`. Acceso Private.

**Firma exacta:**

```text
ValidarSolicitud(request: object): void
```

**Responsabilidad:** Valida DTOs también al invocar el caso de uso fuera de MVC.

**Validaciones y comportamiento:** Ejecuta DataAnnotations también fuera de MVC y devuelve rechazo funcional controlado; no incluye valores crudos del cliente en mensajes.

**Parámetros:** request: object.

| Parámetro | Significado real |
|---|---|
| request | Petición pública con atributos y validaciones de combinación. |

**Retorno:** `void`. Valida DTOs también al invocar el caso de uso fuera de MVC.

**Errores/excepciones:** QUERY_INVALID si request nulo o DataAnnotations/IValidatableObject falla. No consulta permisos ni datos.

**Dependencias:** currentUser: MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService, authorization: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingReadAuthorizationRepository, identities: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIdentityResolver, queries: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextQueryRepository, intents: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIntentRepository, policies: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyRepository, dispatches: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingDispatchRepository, results: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingResultService, versions: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingTextVersionService, limits: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingQueryOptions> Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingTextQueryServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingTextQueryServiceTests.cs) cubren la pieza a través de sus entradas; no se afirma cobertura individual de cada helper. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingTextQueryService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryService.ValidarSolicitud`0(:object)``; hash miembro `ca997fc36ce94a1defd3e89eea3a74498215af8968bc90aed8bee0c58a8fb34a` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

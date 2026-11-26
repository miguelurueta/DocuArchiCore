# SCRUM-503 — Casos de uso y fronteras HTTP

Se contrastaron Controllers, servicios/repositorios incluidos, Program.cs y respuestas sintéticas 025. Las clases Controller declaran Authorize y ApiController. Program conserva autenticación/JWT, autorización y casing sin modificaciones. El middleware puede resolver 401 antes del Controller. El actor/alias provienen de claims y no del body. La validación declarada por atributos/nullable no sustituye los validadores manuales del servicio; DTOs, filtros y contratos de cada origen se describen en 18.

Las pruebas 025 observan el contrato del listado en Production de TestServer; los ejecutores de módulos y FE están fuera de esta consulta y no se certifican. La fachada de contexto con radicado en ruta conserva su endpoint existente; aquí se documentan las dos queries y action incluidas, no una migración general de APIs.

## UC-01 — Consultar datos y menú

Actores: Cliente autenticado que solicita una de las dos fachadas existentes.

Precondiciones: JWT válido, alias/actor acreditados y referencias técnicas del origen según 18.

Principal: El Controller delega; el servicio valida entrada, resuelve contexto, consulta filas/total y proyecta el menú negociado sin ejecutar módulos.

Alternativas: IncludeConfig=false conserva filas/paginación; vacío no fabrica documento; ausente/1 mantiene recorrido anterior; Consulta conserva lectura.

Errores: 401 por middleware; validaciones y fallos de contexto/datos conservan HTTP/código/mensaje de cada fachada y diagnóstico seguro.

Resultados: Datos/referencias y cinco opciones operacionales, o versiones en Consulta v2; ninguna entrada concede ejecución.

Símbolos contrastados:

- `Query(request: MiApp.DTOs.DTOs.GestorDocumental.Documentos.ListaDocumentosRadicados.ListaDocumentosRadicadosTreeQueryRequestDto, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<object>>>`
- `Query(request: MiApp.DTOs.DTOs.GestorDocumental.Documentos.ListaDocumentosRadicados.ListaDocumentosRadicadosTreeQueryRequestDto, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<object>>>`
- `QueryAsync(request: MiApp.DTOs.DTOs.GestorDocumental.Documentos.ListaDocumentosRadicados.ListaDocumentosRadicadosTreeQueryRequestDto, usuarioId: int, defaultDbAlias: string, defaultWorkflowDbAlias: string?, usuarioLogin: string, usuarioRadicadorId: int?, requestId: string, ipAddress: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.GestorDocumental.Documentos.ListaDocumentosRadicados.OperationalDocumentListExecutionResult>`

## UC-02 — Resolver referencias persistidas

Actores: Cliente autenticado dentro del contexto del módulo de origen.

Precondiciones: PR utiliza contexto con expediente de su módulo; DA gabinete/documento; MIG registro unsigned; sin referencias ajenas al discriminante.

Principal: Los resolutores consultan registro/system1/columnas/documento y fijan el ID interno JsonIgnore para filas y total.

Alternativas: PR admite redundancias para desambiguar su clave compuesta; WF/RA conservan radicado y sus controles existentes.

Errores: Referencia inexistente o ambigua, gabinete contradictorio, ID unsigned inválido o columnas/identidad incoherentes producen rechazo técnico compatible.

Resultados: Contexto del documento persistido sin radicado ficticio ni evaluadores de permisos de acciones.

Símbolos contrastados:

- `ResolveAsync(request: MiApp.Services.Service.GestorDocumental.ContextoDocumental.ContextoDocumentalRequest, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Repository.Repositorio.GestorDocumental.ContextoDocumental.ContextoDocumentalQueryResult>`
- `ResolveAsync(request: MiApp.Services.Service.GestorDocumental.ContextoDocumental.ContextoDocumentalRequest, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Repository.Repositorio.GestorDocumental.ContextoDocumental.ContextoDocumentalQueryResult>`
- `ResolveAsync(request: MiApp.Services.Service.GestorDocumental.ContextoDocumental.ContextoDocumentalRequest, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Repository.Repositorio.GestorDocumental.ContextoDocumental.ContextoDocumentalQueryResult>`

## UC-03 — Propagar fallo seguro

Actores: Cliente autenticado y operador que correlaciona la respuesta con logs seguros.

Precondiciones: Existe un fallo observado en contexto, filas, total o frontera; no se inventa causa desconocida.

Principal: Se conserva causa/cadena en memoria y se clasifica por tipo/código observado; respuesta y logs exponen solo datos controlados y requestId.

Alternativas: Resultado fallido sin excepción conserva RESULTADO_n; causa desconocida conserva TechnicalCode/TechnicalDetail null; cancelación se propaga.

Errores: No registrar excepción cruda, SQL, tokens, rutas o contenido documental; conservar contratos previos en Production.

Resultados: HTTP seguro y correlacionado; el fallo real MySQL1146 del contenedor se verifica en ambas fachadas sin nombre de tabla.

Símbolos contrastados:

- `CompletarFallo<T>(respuesta: MiApp.DTOs.DTOs.Utilidades.AppResponses<T>, requestId: string, etapa: string, causa: System.Exception? = null, codigoResultado: int = 0): void`
- `ClasificarCausaDisponible(causa: System.Exception?, codigoResultado: int): (string? Codigo, string? Detalle)`

## UC-04 — Conservar acción histórica sin ejecutores nuevos

Actores: Cliente anterior autenticado que utiliza la ruta action existente.

Precondiciones: Actor/alias válidos y ActionId/referencias compatibles con el recorrido de apertura histórico.

Principal: El Controller delega al servicio de acción, que conserva ver_documento y devuelve referencias para resolver visualización.

Alternativas: agregar_item se rechaza; eliminar_item indica usar DELETE existente; firma/tipología/versiones/reemplazo pertenecen a módulos separados.

Errores: Acción desconocida o referencias inválidas devuelven error compatible; el texto no refleja ActionId arbitrario.

Resultados: No hay altas simuladas, borrado, cambios SQL/XML o ejecución de las cinco acciones desde action.

Símbolos contrastados:

- `Action(request: MiApp.DTOs.DTOs.GestorDocumental.Documentos.ListaDocumentosRadicados.ListaDocumentosRadicadosTreeActionRequestDto): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestorDocumental.Documentos.ListaDocumentosRadicados.ListaDocumentosRadicadosTreeMutationResultDto?>>>`
- `EjecutaAccionListaDocumentosRadicadosTreeAsync(req: MiApp.DTOs.DTOs.GestorDocumental.Documentos.ListaDocumentosRadicados.ListaDocumentosRadicadosTreeActionRequestDto, idUsuarioGestion: int, defaultDbAlias: string): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestorDocumental.Documentos.ListaDocumentosRadicados.ListaDocumentosRadicadosTreeMutationResultDto?>>`

### POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/action | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute

Authorize/ApiController en la clase y middleware JWT/UseAuthorization existentes en Program; claims de actor/alias acreditados, sin permisos nuevos del listado.

Validación manual de identidad, discriminante/referencias, versión y filtros en servicios; los atributos DTO no implican autorización. La acción conserva apertura y rechazos compatibles.

### POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/query | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute

Authorize/ApiController en la clase y middleware JWT/UseAuthorization existentes en Program; claims de actor/alias acreditados, sin permisos nuevos del listado.

Validación manual de identidad, discriminante/referencias, versión y filtros en servicios; los atributos DTO no implican autorización. Contexto y predicado persistidos antes de leer filas/total; reglas de acciones permanecen en sus módulos.

El retorno AppResponses<object> contiene DynamicUiTableDto con IncludeConfig=true o DynamicUiRowsOnlyDto con false; se contrastó la construcción del cuerpo y el casing existente con HTTP observado 025.

### POST /api/GestorDocumental/Documentos/ListaDocumentosRadicadosOperacional/query | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute

Authorize/ApiController en la clase y middleware JWT/UseAuthorization existentes en Program; claims de actor/alias acreditados, sin permisos nuevos del listado.

Validación manual de identidad, discriminante/referencias, versión y filtros en servicios; los atributos DTO no implican autorización. Contexto y predicado persistidos antes de leer filas/total; reglas de acciones permanecen en sus módulos.

El retorno AppResponses<object> contiene DynamicUiTableDto con IncludeConfig=true o DynamicUiRowsOnlyDto con false; se contrastó la construcción del cuerpo y el casing existente con HTTP observado 025.

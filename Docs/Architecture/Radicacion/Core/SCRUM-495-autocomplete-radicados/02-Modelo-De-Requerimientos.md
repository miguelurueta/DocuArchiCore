# Casos de uso — SCRUM-495

El controller declara ApiController/Authorize. Se conserva el mecanismo global JWT y se leen defaulalias/usuarioid con IClaimValidationService. Actor positivo int; no política de propietario nueva. 401/403 pueden tener cuerpo vacío y OpenAPI los declara void explícito. Revisar Program.cs como contexto global, no como API reimplementada.

JSON global PropertyNamingPolicy=null conservado. DTO nuevos fijan camelCase y números Strict. El filtro local de orden -3000 anticipa binding automático sólo en esta acción. Id positivo seguro, texto trim 2..60, tipo trim/minúsculas entrante|saliente, límite omitido 10 o entero 1..20; null explícito inválido. DeclaredRequired no acredita obligatoriedad funcional: validar DTO, filtro y servicio conjuntamente.

## UC-01

actors: Usuario autenticado de Radicación.

preconditions: Contexto válido; plantilla seleccionada coincide con única activa/default de dirección; esquema compatible.

mainFlow: Validar request; acreditar selección/tabla/dirección; consultar lote literal ordenado; contrastar identidad; proyectar página y contexto.

alternatives: Sin coincidencias es éxito vacío; entrada/salida consultan su propia tabla/plantilla; tabla compartida sigue filtrada.

errors: Sin éxito parcial por identidad incoherente o fallo de proveedor.

results: 200 con items/hasMore y metadatos exactos, sin escrituras.

Firmas:

`ConsultarSugerenciasRadicadosAsync(solicitud: MiApp.DTOs.DTOs.Radicacion.Radicados.Autocomplete.SolicitudSugerenciasRadicadosDto?, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>`

`BuscarSugerenciasRadicadosAsync(solicitud: MiApp.DTOs.DTOs.Radicacion.Radicados.Autocomplete.SolicitudSugerenciasRadicadosDto?, aliasDa: string, usuarioId: int, requestId: string?, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Radicados.Autocomplete.ResultadoSugerenciasRadicadosDto>>`

`ConsultarCoincidenciasRadicadosAsync(criterios: MiApp.Models.Models.Radicacion.Radicados.Autocomplete.CriteriosBusquedaRadicados, aliasDa: string, diagnostico: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Models.Models.Radicacion.Radicados.Autocomplete.ResultadoBusquedaRadicados>`

## UC-02

actors: Consumidor HTTP y administrador de configuración existente.

preconditions: Request inválido, plantilla ausente, dirección cruzada o configuración activa/default incoherente.

mainFlow: Validar binding/contrato/contexto/selección antes de leer documentos.

alternatives: ID seguro mayor que int no se trunca y produce plantilla no encontrada; no se sustituye selección por otra.

errors: 400 de campo/contexto, 404 de plantilla, 500 CONFIGURACION_INVALIDA para ausencia/duplicidad/marca incoherente.

results: AppResponses funcional de fallo, nunca vacío exitoso como sustituto.

Firmas:

`OnActionExecuting(context: Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext): void`

`ValidarSolicitudSugerenciasRadicados(solicitud: MiApp.DTOs.DTOs.Radicacion.Radicados.Autocomplete.SolicitudSugerenciasRadicadosDto?): string?`

## UC-03

actors: Consumidor y soporte mediante correlación segura.

preconditions: Identidad ambigua, referencia contradictoria, esquema incompatible o dependencia fallida.

mainFlow: Diferenciar motivo; conservar causa principal y secundaria; proyectar catálogo, diagnóstico seguro y log correlacionado.

alternatives: Fallo sin excepción mantiene código técnico nulo si no se conoce causa; timeout por sí solo no acredita dependencia caída.

errors: 409 identidad, 500 configuración/consulta o 503 sólo para indisponibilidad acreditada.

results: Sin SQL, PII, rutas, stack o secretos en HTTP/log; Production conserva diagnóstico seguro.

Firmas:

`CrearErrorSugerenciasRadicados(codigo: string, requestId: string?, diagnostico: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics? = null, codigoTecnico: string? = null, usuarioId: int? = null, duracionMs: long = 0): MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Radicados.Autocomplete.ResultadoSugerenciasRadicadosDto>`

`ProyectarCausaTecnicaSugerencias(causa: System.Exception?): (string? Codigo, string Detalle, bool NoDisponible)`

## UC-04

actors: Usuario autenticado o petición sin autenticación/cancelada.

preconditions: Falta autorización/contexto o el cliente cancela; búsqueda repetida permitida.

mainFlow: Aplicar seguridad existente y observar cancelación antes/después de acceso heredado y entre lecturas.

alternatives: Conexión propia se libera y fallo de liberación no eclipsa primaria; no se promete interrumpir SQL heredado ya enviado.

errors: 401/403 del mecanismo global o CONTEXTO_INVALIDO; cancelación se propaga.

results: Sin DML, relaciones nuevas, consumo de consecutivos ni reparación de datos/configuración.

Firmas:

`ConsultarSugerenciasRadicadosAsync(solicitud: MiApp.DTOs.DTOs.Radicacion.Radicados.Autocomplete.SolicitudSugerenciasRadicadosDto?, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>`

`ConsultarLoteDocumentalAsync<T>(opciones: MiApp.Repository.DataAccess.QueryOptions, conexion: System.Data.IDbConnection, diagnostico: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<T>>`

## Endpoint

POST /api/radicacion/radicados/autocomplete | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute

`ConsultarSugerenciasRadicadosAsync(solicitud: MiApp.DTOs.DTOs.Radicacion.Radicados.Autocomplete.SolicitudSugerenciasRadicadosDto?, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>`

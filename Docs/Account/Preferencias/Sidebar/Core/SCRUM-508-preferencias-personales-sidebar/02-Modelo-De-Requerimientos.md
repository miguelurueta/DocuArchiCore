# Casos de uso y fronteras — SCRUM-508

## UC-01

Usuario autenticado desde un módulo autorizado.

Claims únicos, empresa/módulo/alias acreditados y propietario canónico vigente.

Resolver propietario, consultar persistencia sin insertar y proyectar los cuatro campos públicos.

Ausencia real devuelve blue/none/revision 0/updatedAt null; identidades vinculadas comparten el mismo propietario.

401 sin autenticación; 403 sin acceso acreditable; 500 o 503 por dependencia fallida, nunca defaults exitosos.

HTTP 200 con estado realmente persistido o defaults por ausencia; Cache-Control no-store y correlación.

Símbolos participantes:

- ConsultarPreferenciaSidebarAsync(cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
- ResolverPropietarioSidebarAsync(principal: System.Security.Claims.ClaimsPrincipal, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.Account.Preferencias.Sidebar.PropietarioSidebar?>
- ConsultarPreferenciaSidebarAsync(usuarioGestionId: uint, aliasGestion: string, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Models.Models.Account.Preferencias.Sidebar.PreferenciaSidebar?>

## UC-02

Usuario autenticado que guarda o restablece sus preferencias.

Solicitud estricta con tres campos, catálogo exacto, propietario acreditado y revisión observada.

Bloquear propietario, revalidar ámbito/vigencia, comparar revisión, guardar el par y confirmar commit antes del éxito.

Mismo par y revisión vigente conservan fechas/revisión; reset usa blue/none; revisión obsoleta siempre es conflicto.

400 por binding/catálogo; 403 por propietario no vigente; 409 por revisión o límite; 500/503 por dependencia.

Una fila y un par confirmado por propietario; dos competidores producen un ganador y un 409.

Símbolos participantes:

- GuardarPreferenciaSidebarAsync(solicitud: MiApp.DTOs.DTOs.Account.Preferencias.Sidebar.GuardarPreferenciaSidebarSolicitud, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
- GuardarParSidebarAcreditadoAsync(propietario: MiApp.Services.Service.Account.Preferencias.Sidebar.PropietarioSidebar, solicitud: MiApp.DTOs.DTOs.Account.Preferencias.Sidebar.GuardarPreferenciaSidebarSolicitud, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Models.Models.Account.Preferencias.Sidebar.PreferenciaSidebar?>
- GuardarParProtegidoAsync(usuarioId: uint, empresaId: int, alias: string, color: string, patron: string, revision: int, conexion: System.Data.IDbConnection, transaccion: System.Data.IDbTransaction, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Models.Models.Account.Preferencias.Sidebar.ResultadoGuardadoSidebar>

## UC-03

Solicitante sin autenticación válida o con contexto incompatible.

Token ausente, inválido, expirado, de recuperación, claims duplicados o ámbito no acreditado.

Rechazar en autorización o resolución de propietario antes de leer o guardar preferencias.

El handler histórico de tipologías conserva su sobre; las rutas ajenas se delegan al descriptor anterior.

401 SIDEBAR_PREFERENCE_UNAUTHORIZED o 403 SIDEBAR_PREFERENCE_FORBIDDEN.

Respuesta propia sin datos internos y con no-store; sin mutación.

Símbolos participantes:

- ConsultarPreferenciaSidebarAsync(cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
- GuardarPreferenciaSidebarAsync(solicitud: MiApp.DTOs.DTOs.Account.Preferencias.Sidebar.GuardarPreferenciaSidebarSolicitud, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
- HandleAsync(next: Microsoft.AspNetCore.Http.RequestDelegate, context: Microsoft.AspNetCore.Http.HttpContext, policy: Microsoft.AspNetCore.Authorization.AuthorizationPolicy, authorizeResult: Microsoft.AspNetCore.Authorization.Policy.PolicyAuthorizationResult): System.Threading.Tasks.Task

## UC-04

Usuario autorizado ante fallo de lectura, escritura o confirmación.

Dependencia fallida con causa conocida, desconocida o resultado fallido sin excepción.

Conservar la cadena principal y fallos secundarios, clasificar solo información disponible y publicar diagnóstico permitido.

Rollback fallido no sustituye causa principal; commit incierto requiere GET para reconciliar sin reintento ciego.

500 SIDEBAR_PREFERENCE_ERROR o 503 SIDEBAR_PREFERENCE_UNAVAILABLE con etapa, operación y diagnóstico seguro.

Production conserva correlación HTTP/logs sin SQL, mensajes privados, rutas, secretos ni datos personales.

Símbolos participantes:

- ConsultarPreferenciaSidebarAsync(cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
- GuardarPreferenciaSidebarAsync(solicitud: MiApp.DTOs.DTOs.Account.Preferencias.Sidebar.GuardarPreferenciaSidebarSolicitud, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
- CrearRespuestaErrorSidebar(codigo: string?, requestId: string, operacion: MiApp.Services.Service.Account.Preferencias.Sidebar.OperacionSidebar, duracionMs: long, causa: System.Exception? = null, usuarioId: uint? = null, limiteRevision: bool = false): MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Account.Preferencias.Sidebar.PreferenciaSidebarRespuesta?>

## Revisión HTTP

GET /api/account/me/preferencias/sidebar | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute

[Authorize] exige autenticación JWT; PropietarioSidebarService contrasta propósito, claims, catálogo, alias, vínculo directo y vigencia. El decorador conserva el handler previo fuera del sidebar.

FronteraHttpPreferenciaSidebar rechaza query y cuerpos GET y normaliza binding antes del filtro automático. El convertidor exige presencia/tipos/nombres únicos y Services valida los catálogos ordinales; required no sustituye estos controles.

GET no tiene DTO de entrada ni parámetros funcionales.

PUT /api/account/me/preferencias/sidebar | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute

[Authorize] exige autenticación JWT; PropietarioSidebarService contrasta propósito, claims, catálogo, alias, vínculo directo y vigencia. El decorador conserva el handler previo fuera del sidebar.

FronteraHttpPreferenciaSidebar rechaza query y cuerpos GET y normaliza binding antes del filtro automático. El convertidor exige presencia/tipos/nombres únicos y Services valida los catálogos ordinales; required no sustituye estos controles.

PUT recibe GuardarPreferenciaSidebarSolicitud; la respuesta declarada en ProducesResponseType es AppResponses<PreferenciaSidebarRespuesta>.

## Objetivo y reglas

Objetivo: persistir el par por propietario acreditado. Reglas: catálogo ordinal, revisión antes de contenido, misma transacción y éxito posterior al commit. Actores, precondiciones, flujo y alternativas se detallan en UC-01..UC-04. Postcondiciones: GET no escribe; PUT deja un par completo confirmado o rechazo/error verificable. Criterios: aislamiento entre módulos/cuentas, un ganador por revisión, UTC y diagnóstico sanitizado/correlacionado. Fuera De Alcance: UI React, nuevas preferencias, reparación de identidades, borrado de datos y cambios globales de autenticación.

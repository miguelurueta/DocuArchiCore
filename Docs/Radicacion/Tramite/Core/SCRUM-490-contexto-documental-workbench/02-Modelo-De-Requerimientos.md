# Requerimientos y casos de uso — SCRUM-490

RQ-01..RQ-08 y D-01..D-08 están definidos en los artefactos OpenSpec de esta entrega. Modalidad 1 es regresión de continuidad existente; el contexto RADICACION aplica a modalidades documentales 2/3.

## UC-01

Radicador autenticado que registra un documento.

Claims válidos, plantilla y trámite backend validados, sin activo incompatible para la modalidad documental.

El alta persiste el registro según política, confirma la transacción y proyecta el contexto documental para modalidades 2/3.

La modalidad 1 conserva Workflow directo y no requiere contexto RADICACION.

Se conservan rechazos existentes y el fallo parcial de traspaso con identidad del alta; el catch inesperado publica diagnóstico controlado.

Respuesta compatible con contexto confirmado cuando corresponde y sin estado, tarea ni ruta inventados.

Firmas contrastadas:

- `RegistrarRadicacionEntranteAsync(request: MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteRequestDto, idUsuarioGestion: int, defaultDbAlias: string, ipUsuario: string, tipoModuloRadicacion: int): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteResponseDto>>`
- `RegistrarRadicacionEntranteConDiagnosticoAsync(request: MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteRequestDto, idUsuarioRadicador: int, idUsuarioGestion: int, defaultDbAlias: string, ipUsuario: string, tipoModuloRadicacion: int, moduloRegistro: string, estructuraPlantilla: MiApp.Models.Models.Radicacion.PlantillaRadicado.SystemPlantillaRadicado, camposDinamicosPlantilla: System.Collections.Generic.IReadOnlyCollection<MiApp.Models.Models.Radicacion.PlantillaRadicado.DetallePlantillaRadicado>, parametrosBackendResult: MiApp.DTOs.DTOs.Radicacion.Tramite.ParametrosRadicadosDto, citaEstructuraTipoDoEntrante: MiApp.Models.Models.Radicacion.TipoTramite.TipoDocEntrante, diagnosticoPersistencia: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteResponseDto>>`
- `CrearContextoDocumental(idTramite: long?, direccionPersistida: int?, idGabinete: long?, nombreGabinete: string?, nombreTramite: string?, utilizaPendientes: bool, rutaEfectiva: int? = null, rutaConfigurada: int? = null): MiApp.DTOs.DTOs.Radicacion.Tramite.RadicacionPendienteContextoDocumentalDto`
- `RegistrarEntrante(request: MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteRequestDto, tipoModuloRadicacion: int = 1): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteResponseDto>>>`

## UC-02

Radicador autenticado que toma un pendiente propio.

Estado 1 de propietario y plantilla autorizados, sin activo incompatible.

La toma conserva las validaciones y transición 1 a 0 y publica la FK concreta y dirección persistida con el mapper común.

Soporte documental mantiene tarea nula; una dirección ausente o no soportada permanece nula.

Propietario, plantilla, estado o activo incompatible conservan sus rechazos y estados HTTP existentes.

Contexto del mismo trámite y estado activo confirmado, sin sustituir la clasificación interna.

Firmas contrastadas:

- `TomaPendiente(idEstadoRadicado: long, idUsuarioGestion: int, defaultDbAlias: string, defaultDbAliasWorkflow: string?, request: MiApp.DTOs.DTOs.Radicacion.Tramite.TomarRadicadoPendienteRequestDto?, requestId: string? = null): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.TomarRadicadoPendienteResponseDto>>`
- `TomarPendiente(idEstadoRadicado: long, request: MiApp.DTOs.DTOs.Radicacion.Tramite.TomarRadicadoPendienteRequestDto?): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.TomarRadicadoPendienteResponseDto>>>`

## UC-03

Radicador autenticado que recupera su asignado.

Claims válidos y relación de usuario/plantilla autorizados.

La consulta lee el estado 0 del actor y proyecta clave concreta, dirección y ruta efectiva disponible.

Sin activo devuelve éxito y contexto nulo; sin ruta efectiva no usa la ruta configurada como reemplazo.

El fallo de dependencia conserva la causa disponible y publica sólo una descripción técnica controlada correlacionada.

Activo autorizado o ausencia de activo distinguida de un error técnico.

Firmas contrastadas:

- `SolicitaEstadoActivo(idUsuarioGestion: int, defaultDbAlias: string, requestId: string? = null, workflowDbAlias: string? = null): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RadicacionPendienteEstadoActivoDto>>`
- `EstadoActivo(): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RadicacionPendienteEstadoActivoDto>>>`

## UC-04

Consumidor autenticado de las operaciones existentes relacionadas.

Autenticación y validaciones propias del endpoint existente; el cambio no autoriza operaciones nuevas.

Se preservan continuidad Workflow, validación previa, flujo inicial, contador y envío a pendiente como contexto/regresión del componente.

La continuidad confirmada limpia contexto RADICACION en React y evita recuperar estado-activo.

Los casos de contexto sin cambios conservan su contrato; esta entrega no migra globalmente sus errores.

Compatibilidad del componente documentada con límites explícitos; no se acredita una UI ejecutada.

Firmas contrastadas:

- `RegistrarRadicacionEntranteAsync(request: MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteRequestDto, idUsuarioGestion: int, defaultDbAlias: string, ipUsuario: string, tipoModuloRadicacion: int): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteResponseDto>>`
- `FlujoInicial(idTipoTramite: int): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.FlujoInicialDto>>>`
- `ValidarEntrante(request: MiApp.DTOs.DTOs.Radicacion.Tramite.ValidarRadicacionEntranteRequestDto): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.ValidarRadicacionEntranteResponseDto>>>`
- `Contador(): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RadicacionPendientesContadorDto>>>`
- `EnviarPendiente(idEstadoRadicado: long, request: MiApp.DTOs.DTOs.Radicacion.Tramite.EnviarRadicadoPendienteRequestDto?): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.EnviarRadicadoPendienteResponseDto>>>`

## Fronteras HTTP y validación

Se inspeccionaron Authorize del controlador, JWT y UseAuthentication/UseAuthorization de Program.cs, y AddAuthorization sin FallbackPolicy específica añadida. Los servicios resuelven pertenencia y plantilla; esta revisión no certifica configuración productiva de JWT.

Se contrastaron ApiController y binding existente, claims defaulalias/usuarioid, parámetros de ruta/query y validaciones del servicio. IdPlantilla del alta conserva JsonIgnore; atributos y nullabilidad no demuestran por sí solos obligatoriedad funcional.

- GET /api/radicacion/flujo-inicial | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute → `FlujoInicialDto`
- POST /api/radicacion/registrar-entrante | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute → `RegistrarRadicacionEntranteResponseDto`
- POST /api/radicacion/validar-entrante | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute → `ValidarRadicacionEntranteResponseDto`
- GET /api/radicacion/pendientes/contador | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute → `RadicacionPendientesContadorDto`
- POST /api/radicacion/pendientes/{idEstadoRadicado:long}/enviar-pendiente | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute → `EnviarRadicadoPendienteResponseDto`
- GET /api/radicacion/pendientes/estado-activo | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute → `RadicacionPendienteEstadoActivoDto`
- POST /api/radicacion/pendientes/{idEstadoRadicado:long}/tomar | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute → `TomarRadicadoPendienteResponseDto`

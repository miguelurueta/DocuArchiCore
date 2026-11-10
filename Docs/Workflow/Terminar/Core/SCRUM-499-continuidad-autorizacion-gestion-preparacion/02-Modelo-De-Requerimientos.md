# Requerimientos y casos de uso

RQ-01..09 y D-01..07 están definidos en la especificación/refinamiento del cambio OpenSpec. Esta carpeta documenta la implementación propia y conserva los antecedentes SCRUM-418/472 separados.

## UC-01 — preparar como responsable operativo

Actores: B autenticado como responsable; A es el actor histórico del alta.

Precondiciones: permiso ra.gestion.respuesta, identidad Gestión habilitada, empresa y área coincidentes, respuesta/tarea/ruta/radicado consistentes y asignación Workflow activa unívoca al usuario relacionado con B.

Principal: el controlador obtiene claims, el servicio acredita responsabilidad y asignación y compone la preparación sin escribir, formalizar ni enviar.

Alternativas: propietario y responsable coincidentes conservan el acceso; bloqueos funcionales de política/aprobación/documento/correo pueden permanecer con HTTP 200.

Errores: 400 por solicitud inválida; 401 sin autenticación; 403 por acceso; 409 por contexto inconsistente ya autorizado; 500 por lectura fallida.

Resultado: contexto y referencia de preparación, no-store, correlación y puedeConfirmar=false.

## UC-02 — rechazar acceso sin divulgar contexto

Actores: A histórico o C sin responsabilidad operativa.

Precondiciones: sesión autenticada; respuesta que no tiene al solicitante como responsable vigente o controles de identidad/permiso/empresa/área incumplidos.

Principal: rechazar antes de componer correo, firmantes y catálogo, preservando un envelope seguro.

Alternativas: compartir área con B o permanecer como propietario no concede acceso; responsable ausente no activa fallback histórico.

Errores: 403 con PREPARACION_FORBIDDEN; no revelar propietario, responsable, área, empresa ni existencia del objeto por cambiar a 409.

Resultado: data nula y requestId correlacionado; motivo efectivo solo en log interno controlado.

## UC-03 — conservar fallo técnico

Actores: B con controles previos acreditados y una dependencia que falla.

Precondiciones: fallo de lectura real o resultado Success=false, con o sin causa conocida.

Principal: conservar la operación/cadena interna y proyectar un diagnóstico controlado mediante la fábrica existente.

Alternativas: causa desconocida no inventa TechnicalCode; cancelación del request se propaga sin fabricar una respuesta de denegación.

Errores: 500 PREPARACION_READ_FAILED con Stage/Operation, detalle seguro y correlación, sin ex.Message, SQL, stack, rutas o secretos.

Resultado: respuesta HTTP serializada compatible en Production y motivo LECTURA_FALLIDA en logs.

## Frontera revisada

Autorización: [Authorize] en PreparacionRespuestaController, claims desde ICurrentUserService y autorización de objeto en servicio; no hay permiso concedido por un dato del payload. Validación: filtro PreparacionModelState para binding inválido, IDs/identidad/alias en servicio, habilitación Gestión filtrada por repository y contexto/asignación comprobados antes de composición.

Entrada: identificadores escalares de ruta/query y CancellationToken; no hay DTO de request. Salida: AppResponses<PreparacionRespuestaDto?> con contexto, política, bloqueos y referencia, sin adjuntos ni operación durable. La aprobación visible no acredita una versión documental aprobada; confirmación permanece deshabilitada.

Las firmas exactas y los símbolos participantes se completan desde el inventario Roslyn en 04-Funciones.md y el contrato documental local; esa verificación estructural se complementa con E2E-01..05 ejecutadas y registradas en Evidencias/04-E2E-Real.json.

## Firmas y revisión de frontera contrastadas

- `Get(idRespuestaRadicado: long, idTareaWf: long, ct: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestionCorrespondencia.GestionRespuesta.Core.Preparacion.PreparacionRespuestaDto?>>>`
- `Preparar(respuestaId: long, tareaId: long, actor: MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.Core.Preparacion.ActorPreparacion, requestId: string, ct: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestionCorrespondencia.GestionRespuesta.Core.Preparacion.PreparacionRespuestaDto?>>`
- `ValidarAsignacionWorkflowAsync(contexto: MiApp.Models.Models.GestionCorrespondencia.GestionRespuesta.Core.Preparacion.ContextoPreparacionRow, actor: MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.Core.Preparacion.ActorPreparacion, ct: System.Threading.CancellationToken): System.Threading.Tasks.Task<(string? Codigo, string Motivo)>`
- `ComponerPreparacionAsync(contexto: MiApp.Models.Models.GestionCorrespondencia.GestionRespuesta.Core.Preparacion.ContextoPreparacionRow, identidad: MiApp.Models.Models.GestionCorrespondencia.GestionRespuesta.Core.Preparacion.IdentidadPreparacionRow, actor: MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.Core.Preparacion.ActorPreparacion, requestId: string, ct: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestionCorrespondencia.GestionRespuesta.Core.Preparacion.PreparacionRespuestaDto?>>`
- `LeerOperacionConocidaAsync<T>(operation: MiApp.Models.Models.GestionCorrespondencia.GestionRespuesta.Core.Preparacion.LecturaPreparacion, action: System.Func<System.Threading.Tasks.Task<T>>): System.Threading.Tasks.Task<T>`

[Authorize] exige autenticación; ICurrentUserService resuelve identidad/empresa/aliases/permiso y el servicio aplica responsabilidad, área y asignación al objeto.

PreparacionModelState conserva binding inválido; el servicio valida IDs positivos y contexto antes de composición; la identidad Gestión se filtra activa/habilitada y no se infiere obligatoriedad funcional de DeclaredRequired.

## Sustitución de fuente en Contexto y huella

Contexto conserva IdPropietario como alias de ID_REMIT_DEST_INT, igual que IdResponsable. La huella mantiene la propiedad y utiliza explícitamente IdPropietario=(int?)IdResponsable. La columna física puede ser null/0/A/B sin cambiar estos valores; los demás datos/versiones constantes conservan la referencia. No se muta el contexto recibido ni la persistencia.

Firma de lectura contrastada: `Contexto(respuestaId: long, alias: string, ct: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Models.Models.GestionCorrespondencia.GestionRespuesta.Core.Preparacion.ContextoPreparacionRow?>`.

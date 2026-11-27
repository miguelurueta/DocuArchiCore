# SCRUM-488 — Consulta diagnóstica

## UC-488-01

actors: Actor autenticado que consulta la política del estado de Radicación propio.

preconditions: Bandera habilitada, claims de alias/usuario válidos, relación Gestión a Radicación utilizable y configuración compatible; Workflow exige identidad/tarea propias.

mainFlow: Consultar registro autorizado; clasificar modalidad; preparar referencias de tarea/destino cuando corresponda; devolver política declarativa sin ejecutar acción.

alternatives: Módulo 3 devuelve cierre; módulo 2 manual devuelve preview de conectores; módulo 2 gestionado devuelve destino y preview protegido, con URI de transiciones opcional.

errors: Conservar los códigos/HTTP públicos y distinguir en metadata los motivos de lectura, identidad, vínculo, lookup, propiedad, configuración, respuesta/aprobación/destino e incompletitud.

results: Éxito completo o rechazo con Stage, Operation, TechnicalCode y TechnicalDetail controlados; mismo RequestId en message, meta y log; GET sin escrituras.

Endpoint: GET /api/radicacion/estados/{idEstadoRadicado:long}/politica-terminacion | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute

[Authorize] del controlador exige autenticación. Program conserva UseAuthentication/UseAuthorization y la política global existente; no se añade permiso global. IClaimValidationService valida defaulalias/usuarioid; el servicio y gateway mantienen propietario DA, identidad Workflow y propietario efectivo.

Binding escalar long por ruta; el servicio exige ID positivo. El action no recibe DTO de entrada. La configuración MVC preserva nombres de DTO PascalCase dentro del envelope existente; DeclaredRequired no prueba obligatoriedad funcional. Las guardas del servicio por modalidad se contrastaron con las pruebas HTTP.

La entrada es el ID escalar long de ruta y CancellationToken; no existe DTO de petición para este GET.

Firmas participantes:

- `GetPolicy(idEstadoRadicado: long, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Terminar.RadicationCompletionPolicyDto>>>`
- `GetAsync(idEstadoRadicado: long, idUsuarioGestion: int, defaultDbAlias: string, defaultWorkflowAlias: string?, requestId: string, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Terminar.RadicationCompletionPolicyDto>>`
- `ConsultarPoliticaTerminacionRadicacionAsync(idEstadoRadicado: long, defaultDbAlias: string, diagnostico: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics?, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.Models.Models.Radicacion.Terminar.RadicationCompletionPolicyRecord>>`
- `ResolveAsync(request: MiApp.Models.Models.Radicacion.Terminar.WorkflowTerminationPolicyRequest, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Models.Models.Radicacion.Terminar.WorkflowTerminationPolicyResolution>`

Cobertura: fuentes explícitas del contrato local; alcance histórico de datos reales y matriz Docker autorizada separados en [07-Pruebas.md](07-Pruebas.md).

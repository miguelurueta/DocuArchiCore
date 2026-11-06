# SCRUM-487 — Casos de uso implementados

RQ-01..06 y decisiones D-01..07 se trazan a la especificación OpenSpec. Estos ocho casos delimitan este cambio y su compatibilidad, sin declarar todos los casos de los módulos históricos.

## UC-01 — Envío inicial Normal por Ruta o Flujo

Actores: Actor autenticado propietario Workflow y radicador autorizado.

Precondiciones: Estado seleccionado único y primer estado; DA activo 0, plantilla/tipo/ruta y permiso válidos; conector Normal autorizado.

Flujo principal: Validar contexto y requisitos, preparar DA 0→2 y crear el siguiente estado mediante el motor común.

Alternativas: Marcador inicial 0 o 1; Ruta o Flujo mantienen su resolución canónica de destino.

Errores: Selección, versión, vínculo, permiso, configuración o requisitos inválidos producen rechazo tipado.

Resultado: Mismo IdTareaWorkflow, origen cerrado con marcador 0, nuevo estado sin selección heredada y DA enviado 2.

Participantes exactos:

- `CompleteAsync(idTarea: long, request: MiApp.DTOs.DTOs.Workflow.Terminar.CompleteWorkflowTaskRequestDto, idempotencyKey: string?, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Workflow.Terminar.CompleteWorkflowTaskResponseDto>>>`
- `CompleteAsync(command: MiApp.Models.Models.Workflow.Terminar.CompleteWorkflowTaskCommand, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.Workflow.Terminar.CompleteWorkflowTaskServiceResult>`
- `ResolveAsync(command: MiApp.Models.Models.Workflow.Terminar.CompleteWorkflowTaskCommand, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.Workflow.Terminar.TrustedWorkflowTerminationPreparation>`

## UC-02 — Envío inicial Final por Ruta o Flujo

Actores: Actor autenticado autorizado para la tarea y su radicado.

Precondiciones: Mismas guardias iniciales y una actividad final única de la ruta correspondiente al conector.

Flujo principal: Preparar contexto DA compartido y conservar la instrucción Final del motor.

Alternativas: Marcador 0/1 y Ruta/Flujo; Final conserva usuario nulo y campos de flujo 0 en su estado terminal.

Errores: Actividad final ausente/ambigua o contexto DA inválido impide confirmar.

Resultado: DA 0→2 y estado final de la misma tarea; no se crea un sucesor Normal ficticio.

Participantes exactos:

- `CompleteAsync(idTarea: long, request: MiApp.DTOs.DTOs.Workflow.Terminar.CompleteWorkflowTaskRequestDto, idempotencyKey: string?, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Workflow.Terminar.CompleteWorkflowTaskResponseDto>>>`
- `ResolveAsync(command: MiApp.Models.Models.Workflow.Terminar.CompleteWorkflowTaskCommand, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.Workflow.Terminar.TrustedWorkflowTerminationPreparation>`
- `CompleteAsync(command: MiApp.Models.Models.Workflow.Terminar.CompleteWorkflowTaskCommand, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.Workflow.Terminar.CompleteWorkflowTaskServiceResult>`

## UC-03 — Workflow puro o posterior

Actores: Actor autorizado de la actividad Workflow actual.

Precondiciones: Sin vínculo DA y marcador 0, o vínculo único DA 2 con al menos un estado anterior y marcador actual 0.

Flujo principal: Conservar la terminación existente sin plan ni UPDATE DA.

Alternativas: Workflow puro sin alias DA conserva su recorrido; una lectura fallida nunca equivale a ausencia.

Errores: Marcador 1 sin vínculo o historial incoherente se rechaza con causa conocida.

Resultado: Requisitos y transacción Workflow conservados sin repetir cierre DA.

Participantes exactos:

- `ResolveAsync(command: MiApp.Models.Models.Workflow.Terminar.CompleteWorkflowTaskCommand, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.Workflow.Terminar.TrustedWorkflowTerminationPreparation>`
- `CompleteAsync(command: MiApp.Models.Models.Workflow.Terminar.CompleteWorkflowTaskCommand, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.Workflow.Terminar.CompleteWorkflowTaskServiceResult>`

## UC-04 — Rechazo inicial diagnosticado

Actores: Actor autenticado que presenta una intención de terminación.

Precondiciones: Tarea/selección/conector se validan en el recorrido canónico antes de habilitar una preparación.

Flujo principal: Leer vínculos sin ocultar estados y clasificar pendiente, duplicidad, identidad, permiso y configuración.

Alternativas: Modo gestionado o cierre simple no se convierten en envío manual.

Errores: Códigos técnicos específicos de 05; las consultas fallidas preservan la causa disponible.

Resultado: Sin plan de escritura cuando se rechaza; HTTP estable con diagnóstico seguro y correlación en Production.

Participantes exactos:

- `CompleteAsync(idTarea: long, request: MiApp.DTOs.DTOs.Workflow.Terminar.CompleteWorkflowTaskRequestDto, idempotencyKey: string?, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Workflow.Terminar.CompleteWorkflowTaskResponseDto>>>`
- `ResolveAsync(command: MiApp.Models.Models.Workflow.Terminar.CompleteWorkflowTaskCommand, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.Workflow.Terminar.TrustedWorkflowTerminationPreparation>`

## UC-05 — Revalidación y rollback

Actores: Motor transaccional que ejecuta el plan interno autorizado.

Precondiciones: Snapshot inicial y topología de una conexión; tablas requeridas transaccionales.

Flujo principal: Bloquear y releer contexto/rango, comparar snapshot y actualizar exactamente una fila DA.

Alternativas: MySQL inicial usa Serializable; Workflow ordinario conserva ReadCommitted; SQL Server utiliza HOLDLOCK en las lecturas de contexto.

Errores: Cambio del contexto, fila afectada distinta de una o fallo posterior aborta la transacción; los errores secundarios no reemplazan la causa principal.

Resultado: Origen, sucesor, DA, auditoría, intención y outbox se confirman juntos o se revierten.

Participantes exactos:

- `CompleteAsync(command: MiApp.Models.Models.Workflow.Terminar.CompleteWorkflowTaskCommand, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.Workflow.Terminar.CompleteWorkflowTaskServiceResult>`
- `RevalidarContextoInicialAsync(topology: MiApp.Models.Models.Workflow.Terminar.WorkflowAtomicTopology, contexto: MiApp.Repository.Repositorio.Workflow.Terminar.ContextoConfiableEnvioInicialRadicacion, scope: MiApp.Repository.Repositorio.Workflow.Terminar.WorkflowTransitionScope, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task`

## UC-06 — Replay de intención confirmada

Actores: Mismo actor y clave de idempotencia de una intención confirmada.

Precondiciones: Payload compatible y resultado canónico persistido.

Flujo principal: Reconciliar la intención antes de exigir nuevamente estado inicial, token o DA activo.

Alternativas: Payload incompatible mantiene conflicto de idempotencia; una intención distinta no reutiliza el resultado.

Errores: Topología o lectura de idempotencia fallida conserva diagnóstico y no inventa éxito.

Resultado: Resultado original, sin nuevo estado ni nuevo cierre DA.

Participantes exactos:

- `CompleteAsync(idTarea: long, request: MiApp.DTOs.DTOs.Workflow.Terminar.CompleteWorkflowTaskRequestDto, idempotencyKey: string?, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Workflow.Terminar.CompleteWorkflowTaskResponseDto>>>`
- `CompleteAsync(command: MiApp.Models.Models.Workflow.Terminar.CompleteWorkflowTaskCommand, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.Workflow.Terminar.CompleteWorkflowTaskServiceResult>`

## UC-07 — Destino gestionado existente

Actores: Actor autenticado habilitado para el recorrido gestionado.

Precondiciones: Selección gestionada con policyVersion y token, respuesta/destino y aprobaciones conforme a sus reglas existentes.

Flujo principal: Conservar validación del token y preparación gestionada histórica, sin snapshot manual.

Alternativas: Su capacidad de consultar tarea activa y enlazar respuesta mantiene el contrato previo.

Errores: Token, respuesta, aprobaciones, destino o vínculo inválidos conservan sus categorías existentes.

Resultado: Terminación gestionada preservada por regresión; no se atribuye su implementación original a SCRUM-487.

Participantes exactos:

- `CompleteAsync(idTarea: long, request: MiApp.DTOs.DTOs.Workflow.Terminar.CompleteWorkflowTaskRequestDto, idempotencyKey: string?, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Workflow.Terminar.CompleteWorkflowTaskResponseDto>>>`
- `ResolveAsync(command: MiApp.Models.Models.Workflow.Terminar.CompleteWorkflowTaskCommand, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.Workflow.Terminar.TrustedWorkflowTerminationPreparation>`
- `CompleteAsync(command: MiApp.Models.Models.Workflow.Terminar.CompleteWorkflowTaskCommand, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.Workflow.Terminar.CompleteWorkflowTaskServiceResult>`

## Frontera HTTP y DTO

POST /api/workflow/tareas/{idTarea:long}/terminaciones | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute

El controlador mantiene [Authorize]; Program.cs registra JwtBearer, UseAuthentication y UseAuthorization sin nueva política fallback declarada. El endpoint valida claims IdUsuarioWorkflow y emp; la preparación resuelve identidad, propietario efectivo, selección, versión y permisos del conector, y agrega la autorización DA inicial.

Binding [ApiController], ruta long y cuerpo no nulo; tokenVersion positivo y exactamente una selección manual/gestionada; Idempotency-Key no vacío. JsonUnmappedMemberHandling.Disallow rechaza campos ajenos. Program.cs conserva PropertyNamingPolicy=null; los DTO usan JsonPropertyName explícitos. No se infiere obligatoriedad funcional de DeclaredRequired.

El retorno del controlador usa AppResponses<CompleteWorkflowTaskResponseDto>; el DTO de notificación se incorpora como propiedad del DTO de respuesta y se documenta junto con su tipo, sin inferirlo de un atributo del endpoint.

DTO de entrada: CompleteWorkflowTaskRequestDto; salida: CompleteWorkflowTaskResponseDto y notificación anidada. Propiedades, tipos, defaults, nulabilidad y atributos: tabla 04. Selección manual exige idConector; selección gestionada exige policyVersion y managedDestinationPreviewToken, conservando exclusión mutua. No aplica: campos autoritativos DA en el request, pues el contrato no los acepta.

## UC-08 — Recepción y continuación desde un nodo virtual del flujo

actors: Radicador y receptor Workflow autenticados.

preconditions: Destino virtual acreditado, estado seleccionado para continuar y nodo único del mismo flujo.

mainFlow: Crear sucesor con actividad efectiva; acreditar la diferencia al continuar y consultar conectores del nodo configurado. Revalidar el plan bajo bloqueo.

alternatives: Origen ordinario conserva igualdad estricta. Ruta conserva requisitos anteriores; ManagedDestination y Final no adoptan una excepción general.

errors: Responsable/grupo/actividad/ruta incoherentes y nodo ordinario con diferencia se rechazan. Fallo de consulta no acredita la relación.

results: Consulta de bandeja incluye el sucesor y se conserva continuidad por el nodo. No certifica UI ni selección por API.

Participantes: ValidarOrigenVirtualAsync(tarea: MiApp.Models.Models.Workflow.Terminar.WorkflowPreviewTaskRow, nodo: MiApp.Models.Models.Workflow.Terminar.WorkflowFlowActivityRow, identidad: MiApp.Models.Models.Workflow.Terminar.WorkflowPreviewIdentity, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<bool>; TransitionConnectorResolver.ResolveSelectionAsync; WorkflowTerminationPreparationResolver.ResolveAsync; CompleteWorkflowTaskService.EjecutarTerminacionEnTransaccionAsync. Endpoints: GET /api/workflow/tareas/{idTarea}/transiciones y POST /api/workflow/tareas/{idTarea}/terminaciones. Sin endpoint moderno de selección en el alcance.

Firmas exactas de UC-08:

- ValidarOrigenVirtualAsync(tarea: MiApp.Models.Models.Workflow.Terminar.WorkflowPreviewTaskRow, nodo: MiApp.Models.Models.Workflow.Terminar.WorkflowFlowActivityRow, identidad: MiApp.Models.Models.Workflow.Terminar.WorkflowPreviewIdentity, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<bool>
- ResolveSelectionAsync(context: MiApp.Models.Models.Workflow.Terminar.TransitionResolutionContext, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Models.Models.Workflow.Terminar.TransitionConnectorSelectionResult>
- ResolveAsync(command: MiApp.Models.Models.Workflow.Terminar.CompleteWorkflowTaskCommand, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.Workflow.Terminar.TrustedWorkflowTerminationPreparation>
- EjecutarTerminacionEnTransaccionAsync(command: MiApp.Models.Models.Workflow.Terminar.CompleteWorkflowTaskCommand, preparation: MiApp.Services.Service.Workflow.Terminar.TrustedWorkflowTerminationPreparation, connector: MiApp.Models.Models.Workflow.Terminar.ResolvedTransitionConnector?, topology: MiApp.Models.Models.Workflow.Terminar.WorkflowAtomicTopology, scope: MiApp.Repository.Repositorio.Workflow.Terminar.WorkflowTransitionScope, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.Workflow.Terminar.CompleteWorkflowTaskServiceResult>

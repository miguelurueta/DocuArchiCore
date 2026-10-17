# Inventario técnico verificado

## Criterio de alcance

Este inventario cubre las piezas que implementan o transportan la modalidad `WorkflowManagedDestination`, sus dos endpoints y las escrituras de la transición. Las dependencias preexistentes usadas únicamente por `ManualConnector` se relacionan como compatibilidad, no como implementación nueva. Las rutas son relativas a la raíz del repositorio indicado.

## APIs

| Tipo | Repositorio / ruta del archivo | Clase o interfaz | Nombre exacto | Parámetros y tipos | Retorno | Descripción | Relaciones o dependencias |
|---|---|---|---|---|---|---|---|
| Endpoint GET | `DocuArchi.Api` / `Controllers/Radicacion/Terminar/RadicationCompletionPolicyController.cs` | `RadicationCompletionPolicyController` | `GET /api/radicacion/estados/{idEstadoRadicado:long}/politica-terminacion` / `GetPolicy` | Route `long idEstadoRadicado`; `CancellationToken` | `Task<ActionResult<AppResponses<RadicationCompletionPolicyDto>>>` | Preview de política, `[Authorize]`; requiere claims de Gestión y alias | Feature toggle, claims, `IRadicationCompletionPolicyService` |
| Endpoint POST | `DocuArchi.Api` / `Controllers/Workflow/Terminar/WorkflowTaskTerminationsController.cs` | `WorkflowTaskTerminationsController` | `POST /api/workflow/tareas/{idTarea:long}/terminaciones` / `CompleteAsync` | Route `long idTarea`; body `CompleteWorkflowTaskRequestDto`; header `string? Idempotency-Key`; `CancellationToken` | `Task<ActionResult<AppResponses<CompleteWorkflowTaskResponseDto>>>` | Confirma transición, `[Authorize]`; requiere claims `IdUsuarioWorkflow` y `emp` | Mapper, claims, `ICompleteWorkflowTaskService` |

## Services y contratos

| Tipo | Repositorio / ruta del archivo | Clase o interfaz | Nombre exacto | Parámetros y tipos | Retorno | Descripción | Relaciones o dependencias |
|---|---|---|---|---|---|---|---|
| Interfaz/servicio | `MiApp.Services` / `Service/Radicacion/Terminar/RadicationCompletionPolicyService.cs` | `IRadicationCompletionPolicyService` / `RadicationCompletionPolicyService` | `GetAsync` | `long, int, string, string?, string, CancellationToken` | `Task<AppResponses<RadicationCompletionPolicyDto>>` | Valida propietario/estado y clasifica modo | `IRemitDestInternoR`, policy repository, gateway |
| Interfaz/servicio | `MiApp.Services` / `Service/Radicacion/Terminar/WorkflowTerminationPolicyGateway.cs` | `IWorkflowTerminationPolicyGateway` / `WorkflowTerminationPolicyGateway` | `ResolveAsync` | `WorkflowTerminationPolicyRequest, CancellationToken` | `Task<WorkflowTerminationPolicyResolution>` | Autoriza tarea y radicado, dirige resolución gestionada/manual | Preview authorization/task repository, radication repository |
| Interfaz/servicio | `MiApp.Services` / `Service/Radicacion/Terminar/WorkflowTerminationPolicyGateway.cs` | `IWorkflowManagedDestinationPolicyResolver` / implementación en `WorkflowManagedDestinationPolicyResolver.cs` | `ResolveAsync` | `WorkflowTerminationPolicyRequest, WorkflowPreviewIdentity, WorkflowPreviewTaskRow, CancellationToken` | `Task<WorkflowTerminationPolicyResolution>` | Adapta la resolución interna al preview público | Resolver gestionado y token service |
| Interfaz/servicio | `MiApp.Services` / `Service/Workflow/Terminar/WorkflowManagedDestinationResolver.cs` | `IWorkflowManagedDestinationResolver` / `WorkflowManagedDestinationResolver` | `ResolveAsync` | `WorkflowManagedDestinationRequest, CancellationToken` | `Task<WorkflowManagedDestinationResolution>` | Resuelve radicado, respuesta, requisitos, aprobación, destino y fingerprint | Managed repository/evaluator/fingerprint |
| Interfaz/servicio | `MiApp.Services` / `Service/Workflow/Terminar/WorkflowManagedResponseEvaluator.cs` | `IWorkflowManagedResponseEvaluator` / `WorkflowManagedResponseEvaluator` | `Evaluate` | `WorkflowManagedResponseRow, WorkflowManagedResponseRequirements` | `WorkflowManagedDestinationStatus` | Aplica requisitos condicionales de respuesta | Usado por resolver gestionado |
| Interfaz/servicio | `MiApp.Services` / `Service/Workflow/Terminar/WorkflowManagedDestinationFingerprint.cs` | `IWorkflowManagedDestinationFingerprint` / `WorkflowManagedDestinationFingerprint` | `Compute` | `WorkflowManagedDestinationFingerprintInput` | `string` | Calcula SHA-256 canónico de los hechos autoritativos | Usado al emitir y confirmar preview |
| Interfaz/servicio | `MiApp.Services` / `Service/Workflow/Terminar/ManagedDestinationPreviewTokenService.cs` | `IManagedDestinationPreviewTokenService` / `ManagedDestinationPreviewTokenService` | `Issue`; `Validate` | `WorkflowManagedDestinationResolution`; `string` | `string`; `ManagedDestinationPreviewTokenValidation` | Emite y valida token Data Protection con expiración | `IDataProtectionProvider`, options, `TimeProvider` |
| Interfaz/servicio | `MiApp.Services` / `Service/Workflow/Terminar/CompleteWorkflowTaskService.cs` y `WorkflowTerminationPreparationResolver.cs` | `IWorkflowTerminationPreparationResolver` / `WorkflowTerminationPreparationResolver` | `ResolveAsync` | `CompleteWorkflowTaskCommand, CancellationToken` | `Task<TrustedWorkflowTerminationPreparation>` | Revalida selección, token, resolución y transición | Repositories de tarea/radicación, resolver/token gestionado |
| Interfaz/servicio | `MiApp.Services` / `Service/Workflow/Terminar/CompleteWorkflowTaskService.cs` | `ICompleteWorkflowTaskService` / `CompleteWorkflowTaskService` | `CompleteAsync` | `CompleteWorkflowTaskCommand, CancellationToken` | `Task<CompleteWorkflowTaskServiceResult>` | Ejecuta replay o transacción atómica | UoW, idempotencia, tarea, sucesor, Radicación, auditoría |

## Repositories e implementaciones

| Tipo | Repositorio / ruta del archivo | Clase o interfaz | Nombre exacto | Parámetros y tipos | Retorno | Descripción | Relaciones o dependencias |
|---|---|---|---|---|---|---|---|
| Repository | `MiApp.Repository` / `Repositorio/Radicacion/Terminar/RadicationCompletionPolicyRepository.cs` | `IRadicationCompletionPolicyRepository` / `RadicationCompletionPolicyRepository` | `GetAsync` | `long idEstadoRadicado, string defaultDbAlias, CancellationToken` | `Task<AppResponses<RadicationCompletionPolicyRecord>>` | Carga configuración de terminación del estado | `IDapperCrudEngine` |
| Repository | `MiApp.Repository` / `Repositorio/Workflow/Terminar/WorkflowManagedDestinationRepository.cs` | `IWorkflowManagedDestinationRepository` / `WorkflowManagedDestinationRepository` | `ResolveRadicacionAsync`; `ResolveResponseAsync`; `HasPendingApprovalAsync`; `ResolveDestinationAsync` | Véase [funciones](04-Funciones.md) | Resultados tipados / `Task<bool>` | Lecturas autoritativas con `Limit=2` | `IDapperCrudEngine`, dialecto |
| Repository | `MiApp.Repository` / `Repositorio/Workflow/Terminar/WorkflowRadicacionPreparationRepository.cs` | `IWorkflowRadicacionPreparationRepository` / `WorkflowRadicacionPreparationRepository` | `ResolveAsync` | `bool, long, int, int, string, CancellationToken` | `Task<WorkflowRadicacionPreparationResult>` | Prepara transición esperada/objetivo sin escribir | Store de preparación |
| Repository | `MiApp.Repository` / `Repositorio/Workflow/Terminar/WorkflowIdempotencyRepository.cs` | `IWorkflowIdempotencyRepository` / `WorkflowIdempotencyRepository` | `ReserveAsync`; `ReplayAsync`; `CompleteAsync` | Clave/hash/scope y cancelación | `Task<WorkflowIdempotencyReservation>` / `Task` | Garantiza una intención y resultado canónico | Store y lock reader |
| Repository | `MiApp.Repository` / `Repositorio/Workflow/Terminar/WorkflowTaskTransitionRepository.cs` | `IWorkflowTaskTransitionRepository` / `WorkflowTaskTransitionRepository` | `LockActiveAsync`; `CloseAsync` | tarea/token o lock, scope, cancelación | `Task<WorkflowTaskLockResult>` / `Task<WorkflowTaskCloseResolution>` | Bloquea y cierra estado actual | `IWorkflowTaskTransitionStore` |
| Repository | `MiApp.Repository` / `Repositorio/Workflow/Terminar/WorkflowSuccessorTaskRepository.cs` | `IWorkflowSuccessorTaskRepository` / `WorkflowSuccessorTaskRepository` | `CreateAsync` | `long, TrustedWorkflowSuccessorInstruction, WorkflowTransitionScope, CancellationToken` | `Task<long>` | Crea estado sucesor | `IWorkflowSuccessorTaskStore` |
| Repository | `MiApp.Repository` / `Repositorio/Workflow/Terminar/WorkflowRadicacionTransitionRepository.cs` | `IWorkflowRadicacionTransitionRepository` / `WorkflowRadicacionTransitionRepository` | `UpdateIfRequiredAsync` | `WorkflowAtomicTopology, TrustedRadicacionStateTransition, WorkflowTransitionScope, CancellationToken` | `Task<WorkflowRadicacionUpdateResolution>` | Actualiza Radicación y vínculo técnico condicionado | Transition store |
| Repository | `MiApp.Repository` / `Repositorio/Workflow/Terminar/WorkflowTerminationAuditRepository.cs` | `IWorkflowTerminationAuditRepository` / `WorkflowTerminationAuditRepository` | `CreateAsync` | `TrustedWorkflowTerminationAudit, WorkflowTransitionScope, CancellationToken` | `Task<long>` | Inserta auditoría | Audit store |
| Stores Dapper | `MiApp.Repository` / `Repositorio/Workflow/Terminar/DapperCrudWorkflowTransitionStores.cs` | Stores Dapper de tarea, sucesor, Radicación, auditoría e idempotencia | `CloseAsync`, `InsertActiveStateAsync`, `UpdateAsync`, `InsertAsync`, `TryReserveAsync`, `CompleteAsync` | Modelos confiables + `WorkflowTransitionScope` | Filas afectadas / IDs | SQL parametrizado dentro de la conexión/transacción compartida | Tablas enumeradas en `03-Cambios-Tecnicos.md` |

## Componentes complementarios del alta inicial corregidos por SCRUM-418

| Tipo | Repositorio / ruta del archivo | Clase o interfaz | Nombre exacto | Parámetros y tipos | Retorno | Descripción | Relaciones o dependencias |
|---|---|---|---|---|---|---|---|
| Servicio | `MiApp.Services` / `Service/Radicacion/Tramite/RegistrarRadicacionEntranteService.cs` | `IRegistrarRadicacionEntranteService` / `RegistrarRadicacionEntranteService` | `RegistrarRadicacionEntranteAsync` | `RegistrarRadicacionEntranteRequestDto, int, string, string, int` | `Task<AppResponses<RegistrarRadicacionEntranteResponseDto>>` | Orquesta el alta ya existente y entrega identidad de ruta/tarea | Repositories de Radicación y Workflow |
| Builder | `MiApp.Repository` / `Repositorio/Radicador/Tramite/RegistroPlantillaBuilder.cs` | `IRegistroPlantillaBuilder` / `RegistroPlantillaBuilder` | `Build` | `RegistrarRadicacionEntranteRequestDto, IReadOnlyCollection<DetallePlantillaRadicado>, ParametrosRadicadosDto, int, string, string` | `RegistroPlantillaBuildResult` | Adapta significado público a columnas físicas legacy cruzadas | Dapper `DynamicParameters` |
| Repository | `MiApp.Repository` / `Repositorio/Workflow/RutaTrabajo/RegistroRadicadoTareaWorkflowRepository.cs` | `IRegistroRadicadoTareaWorkflowRepository` / `RegistroRadicadoTareaWorkflowRepository` | `RegistrarTareaWorkflowAsync` | Ruta/gabinete/imagen/actividad/usuario/flujo/estados/relaciones/fecha/alias tipados | `Task<AppResponses<RegistroTareaWorkflowResultDto>>` | Inserta tarea, datos adicionales y estado inicial en una transacción | `IDbConnectionFactory` |
| Repository | `MiApp.Repository` / `Repositorio/Radicador/PlantillaRadicado/RaRadEstadosModuloRadicacionR.cs` | `IRaRadEstadosModuloRadicacionR` / `RaRadEstadosModuloRadicacionR` | `ActualizaVinculosWorkflowRadicacion` | `string, long, string, int, int, long` | `Task<AppResponses<bool>>` | Enlaza estado y respuesta con ruta/tarea verificando cardinalidad | `IDbConnectionFactory`, `IDapperCrudEngine` |

## Models internos

| Tipo | Repositorio / ruta del archivo | Clase o interfaz | Nombre exacto | Parámetros y tipos | Retorno | Descripción | Relaciones o dependencias |
|---|---|---|---|---|---|---|---|
| Modelo | `MiApp.Models` / `Models/Workflow/Terminar/ManagedDestinationModels.cs` | record | `WorkflowManagedDestinationRequest` | 13 propiedades posicionales tipadas | No aplica | Entrada interna server-owned usada por GET y POST | No se enlaza desde HTTP |
| Modelo | misma ruta | record | `WorkflowManagedDestinationResolution` | Propiedades de identidad, destino, respuesta, fingerprint y plan | `bool IsReady` | Resultado recalculado confiable | `ManagedDestinationSuccessorPlan` |
| Modelo | misma ruta | record | `ManagedDestinationPreviewTokenPayload` | Esquema, política, IDs, fingerprint y fechas UTC | No aplica | Payload autenticado y temporal | Data Protection |
| Modelo | misma ruta | record | `ManagedDestinationSuccessorPlan` | Ruta, actividad, usuario, grupo, flujo y estado | No aplica | Plan del estado sucesor | Consumido por preparation resolver |
| Modelo | `MiApp.Models` / `Models/Workflow/Terminar/CompleteWorkflowTaskModels.cs` | record | `CompleteWorkflowTaskCommand` | tarea, actor, token, selección, idempotencia y hash | No aplica | Comando compuesto por API | `WorkflowIdempotencyKey`, `WorkflowPayloadHash` |
| Modelo | misma ruta | record | `CompleteWorkflowTaskResult` | IDs, actualización, consistencia, auditoría | No aplica | Resultado canónico persistido | Respuesta DTO por AutoMapper |

## DTOs de entrada y salida

| DTO | Propiedad JSON | Tipo | Obligatoria / validación | Descripción |
|---|---|---|---|---|
| `CompleteWorkflowTaskRequestDto` | `tokenVersion` | `long` | Sí; JSON number `> 0` | Copia exacta del `StateId` activo publicado por preview/política; se compara antes y durante el bloqueo |
| `CompleteWorkflowTaskRequestDto` | `idConector` | `long?` | Sólo modo manual; `> 0` | Selección manual preexistente |
| `CompleteWorkflowTaskRequestDto` | `policyVersion` | `string?` | Sólo modo gestionado; no vacío | Versión de política devuelta por GET |
| `CompleteWorkflowTaskRequestDto` | `managedDestinationPreviewToken` | `string?` | Sólo modo gestionado; no vacío, protegido y vigente | Snapshot opaco; nunca se registra |
| `RadicationCompletionPolicyDto` | `policyVersion` | `string` | Sí en éxito | Versión del contrato de política |
| `RadicationCompletionPolicyDto` | `mode` | `string` | Sí | Modo discriminante |
| `RadicationCompletionPolicyDto` | `action` | `RadicationCompletionActionDto` | Sí | Acción y confirmación visible |
| `RadicationCompletionPolicyDto` | `workflow` | `RadicationCompletionWorkflowDto?` | Requerido para modo Workflow | Tarea, token y preview |
| `RadicationCompletionPolicyDto` | `nextAction` | `RadicationCompletionNextActionDto?` | Requerido para modo gestionado | Operación y URI del comando |
| `RadicationCompletionActionDto` | `key`, `label` | `string` | No vacíos en éxito | Identidad/texto de acción |
| `RadicationCompletionActionDto` | `requiresConfirmation` | `bool` | Sí | Indica confirmación de UI |
| `RadicationCompletionActionDto` | `confirmationMessage` | `string?` | Opcional | Mensaje seguro |
| `RadicationCompletionWorkflowDto` | `taskId` | `string` | Positivo representado como texto | Tarea canónica |
| `RadicationCompletionWorkflowDto` | `tokenVersion` | `long` | JSON number `> 0` | `StateId` activo canónico; distinto del preview token protegido |
| `RadicationCompletionWorkflowDto` | `transitionsPreviewUri` | `string?` | Sólo modo manual | URI del preview de conectores |
| `RadicationCompletionWorkflowDto` | `managedDestinationPreview` | `RadicationManagedDestinationPreviewDto?` | Sólo modo gestionado | Etiqueta y token |
| `RadicationManagedDestinationPreviewDto` | `destinationLabel` | `string?` | No vacío en éxito gestionado; saneado y máximo 120 | Destino informativo |
| `RadicationManagedDestinationPreviewDto` | `previewToken` | `string` | No vacío en éxito gestionado | Token Data Protection |
| `RadicationCompletionNextActionDto` | `operation` | `string` | No vacío | `CompleteWorkflowTask` |
| `RadicationCompletionNextActionDto` | `commandUri` | `string?` | Requerido gestionado | URI del POST |
| `CompleteWorkflowTaskResponseDto` | `idTareaCerrada` | `long` | Sí; positivo | Tarea cerrada |
| `CompleteWorkflowTaskResponseDto` | `idTareaSucesora` | `long?` | Normal: positivo; Final: nulo | Sucesora lógica |
| `CompleteWorkflowTaskResponseDto` | `radicacionActualizada` | `bool` | Sí | Confirma transición de Radicación |
| `CompleteWorkflowTaskResponseDto` | `modoConsistencia` | `WorkflowTransitionConsistencyDto` | Sí; `AtomicRequired` | Modo efectivo |
| `CompleteWorkflowTaskResponseDto` | `idAuditoria`, `idEstadoCreado` | `long?` | Positivos cuando aplican | IDs persistidos |
| `CompleteWorkflowTaskResponseDto` | `tipo` | `string` | Sí | `Normal` o `Final` |
| `CompleteWorkflowTaskResponseDto` | `notificacion` | `CompleteWorkflowTaskNotificationDto?` | Estructura compatible; no solicitada en ManagedDestination | Resultado poscommit |

Los DTOs no tienen atributos DataAnnotations. Las reglas de obligatoriedad se ejecutan en controller/Services y mediante invariantes de modelos; el request rechaza propiedades JSON no declaradas.

## Infraestructura de validación y documentación

| Tipo | Repositorio | Ruta del archivo | Nombre exacto | Parámetros y tipos | Retorno | Descripción | Relaciones o dependencias |
|---|---|---|---|---|---|---|---|
| Manifiesto inmutable | `DocuArchiCore` | `openspec/changes/scrum-418-terminar-tarea-completar-gestion/build-manifest.json` | `SCRUM-418 build manifest` | No aplica | Workspace multi-repositorio | Fija Core revisado y los cinco merges satélite usados por CI | `workspace-reconstruct.ps1`, PR #692 |
| Proyecto de prueba | `DocuArchiCore` | `tests/EmailRepository.Tests/EmailRepository.Tests.csproj` | `SatelliteRoot` | propiedad MSBuild `string` | Referencias de proyecto resueltas | Permite ejecutar el guard documental desde HEAD usando satélites inmutables | `MiApp.Repository`, `MiApp.Services`, `DocuArchi.Api` |
| Workflow CI | `DocuArchiCore` | `.github/workflows/reusable-multirepo-backend-build.yml` | `Validate SCRUM-242 documentation references` | `SatelliteRoot: string` | exit code | Ejecuta el contrato documental sin depender de que el snapshot Core histórico contenga el proyecto | `DocumentationDiagramsContractTests` |

## Tablas leídas y escritas

| Tabla | Lectura | Escritura | Uso |
|---|---|---|---|
| `ra_rad_estados_modulo_radicacion` | Sí | `UPDATE` | Radicado único, vínculo de tarea y estado `0 -> 2` |
| `system_plantilla_radicado` y tabla dinámica de plantilla | Sí | No durante terminación | Plantilla y radicado |
| `ra_respuesta_radicado` | Sí | `UPDATE` técnico condicionado | Respuesta única y `ID_REMIT_DEST_INT` |
| `ra_cd_solicitudes_aprobacion` | Sí | No | Aprobación pendiente del propietario (`FECHA_REGISTRO_APROBACION IS NULL`) |
| `remit_dest_interno`, `usuario_workflow`, `grupos_workflow`, `listado_actividades_workflow` | Sí | No | Mapeo de destino |
| `estados_tarea_workflow` | Sí | `UPDATE` + `INSERT` | Lock/cierre y sucesora |
| `workflow_terminaciones_idempotencia` | Sí | `INSERT` + `UPDATE` | Reserva y resultado canónico |
| `wf_log_workflow` | No aplica | `INSERT` | Auditoría |

## Elementos no verificables en esta revisión

- El montaje compartido y durable del key ring entre réplicas es una condición de despliegue, no demostrable desde el código.
- La interfaz de usuario consumidora está fuera de estos seis repositorios y no se inspeccionó.
- Las pruebas de integración que requieren contenedores permanecen omitidas donde Docker no está disponible; se enumeran en `07-Pruebas.md`.
- La semántica completa de todos los conectores manuales pertenece a SCRUM-376/377/379; sólo se verificó que el endpoint compartido conserva esa rama.

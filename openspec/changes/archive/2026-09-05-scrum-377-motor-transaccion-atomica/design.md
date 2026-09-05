## Context

- Jira issue key: SCRUM-377
- Jira summary: MOTOR-TRANSACCION-ATOMICA
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-377
- Effective documentation directory: `Docs/Workflow/Terminar/Core/SCRUM-377-motor-transaccion-atomica-terminar-tarea/` (renamed at the user's request).

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Multi-engine scope extension

The original Jira prompt and first implementation are MySQL-specific. At the user's
request, this scope is extended to multi-engine atomic persistence. This section
supersedes MySQL-only statements in the Problem Statement where they conflict with the
following decisions.

- Support is opt-in through an approved engine matrix. No provider is enabled merely
  because a connection string exists.
- `IWorkflowDatabaseDialect` owns provider metadata checks, trusted identifier quoting,
  locking/CAS syntax, id generation and transaction-capability validation. The UoW owns
  one provider-neutral `IDbConnection`/`IDbTransaction` supplied by that dialect/factory.
- `DapperCrudEngine`/`QueryOptions` remain the default for conventional CRUD when they
  receive the caller-owned connection and transaction. Parameterized dialect queries are
  retained for compound primitives that require lock semantics, exact row counts,
  idempotency conflict handling or generated identifiers.
- AtomicRequired never spans two database engines or two local transaction domains. Such
  a topology fails closed with `WORKFLOW_ATOMICITY_UNAVAILABLE`; no distributed commit,
  compensation or eventual fallback is introduced.
- G-01 and G-04 are per-engine gates. Each enabled engine requires its own disposable
  fixture proving shared-transaction rollback, idempotency replay and concurrency.

### Approved engine matrix

The owner approved MySQL 5.1 (`MySql.Data` 9.5.0) and SQL Server 2022
(`Microsoft.Data.SqlClient` 6.1.3) as the target engines for this change. PostgreSQL is
explicitly disabled because no effective alias, dialect, DDL or disposable fixture is
available. MySQL permits WF and DA in separate databases only when both aliases resolve
to the same server/port and one local transaction can address both. SQL Server permits
WF and DA only in the same database and transaction domain, using trusted `wf` and `da`
schemas. Neither target is enabled for production writes until its disposable fixture
proves G-01/G-04 (commit, rollback, replay and concurrency); the existing MySQL path must
not be advertised as multi-engine support until the provider-neutral refactor and both
engine fixtures pass.

## Problem Statement

Prompt 03 — Motor de transición atómica WF y DA CONTEXTO La terminación de una tarea de Workflow puede cerrar el estado activo, crear una tarea sucesora y, para las rutas configuradas, cambiar también el estado de Radicación (DA). El legado ejecuta partes de esta operación mediante conexiones separadas, con riesgo de confirmar Workflow y fallar después en DA. Este corte establece un único contrato de escritura que elimina esa inconsistencia cuando la infraestructura permite una transacción local compartida. La exploración ya identificó alias lógicos distintos ( WF y DA ) y una topología variable por ambiente. Por tanto, la atomicidad no se presume: debe probarse por alias efectivo, conexión y privilegios reales antes de habilitar escritura. ROL ESPERADO Actúa como arquitecto de persistencia y desarrollador backend senior .NET 10/MySQL. Implementa el motor de transición de escritura sólo cuando las compuertas G-01 (prueba real de transacción cruzada y política D-01) y G-04 (contrato D-05 de idempotencia y concurrencia) estén cumplidas y trazables. Inspecciona patrones de la solución antes de modificar código; no copies el motor, SQL o componentes del repositorio legado. OBJETIVO Implementar CompleteWorkflowTaskService y un coordinador de persistencia transaccional para una transición Normal : cerrar una única tarea activa, crear una única tarea sucesora y actualizar Radicación si la configuración efectiva lo exige, todo en una operación atómica. El comando recibe un identificador de tarea, conector seleccionado, token de concurrencia e idempotency key. Resuelve nuevamente tarea, conector, autorización y reglas en servidor; nunca acepta desde el cliente alias, usuario efectivo, destino, ruta, actividad, permisos ni SQL. ALCANCE Y FLUJO CANONICO Implementar el flujo siguiente sólo para conectores Normal aprobados por los Prompts 01 y 02: claims + idTarea + idConector + tokenVersion + idempotencyKey
  -> validar request, usuario, G-01 y G-04
  -> resolver tarea activa, ruta efectiva, conector y reglas vigentes
  -> adquirir conexión única elegible para WF y DA
  -> BEGIN
       verificar idempotencia y bloqueo/estado/token esperado
       cerrar estado de tarea activo (update condicional)
       crear una única tarea sucesora normal
       actualizar estado DA si la configuración efectiva lo requiere
       persistir auditoría e idempotencia
     COMMIT
  -> devolver resultado confirmado El corte no ejecuta scripts, eventos dinámicos, envío de correo, publicación, despacho de outbox ni FINALIZAR . Final se difiere al Prompt 05. Automatico y Reasignacion se rechazan hasta disponer de sus políticas y contratos propios; no se habilitan automáticamente con el Prompt 05. WorkflowManagedDestination del Prompt 00 es una variante de Normal , no un Automatico . Para esta rama, el request incluye policyVersion y un selector de destino opaco emitido por la política; para la selección manual incluye idConector . Las dos formas son mutuamente excluyentes. El backend recalcula la política, el conector y el destino usando el idTarea real antes de abrir la transacción. RUTAS CANONICAS DEL MULTI-REPO Ubicar cada responsabilidad en la capa correspondiente: Controller: DocuArchi.Api/Controllers/Workflow/Terminar/ . DTOs HTTP: MiApp.DTOs/DTOs/Workflow/Terminar/ . Modelos de comando/resultado: MiApp.Models/Models/Workflow/Terminar/ . Servicio y coordinador: MiApp.Services/Service/Workflow/Terminar/ . Repositorios y unidad de trabajo: MiApp.Repository/Repositorio/Workflow/Terminar/ . DI modular: DocuArchi.Api/Infrastructure/DependencyInjection/WorkflowTerminarServiceCollectionExtensions.cs . Pruebas focales: en el proyecto de pruebas existente, por ejemplo tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/ . La plantilla multi-repo exigida es DocuArchi.Api/Controllers/<Dominio>/<Componente>/ , MiApp.DTOs/DTOs/<Dominio>/<Componente>/ , MiApp.Models/Models/<Dominio>/<Componente>/ , MiApp.Services/Service/<Dominio>/<Componente>/ y MiApp.Repository/Repositorio/<Dominio>/<Componente>/ . Para esta funcionalidad, <Dominio>/<Componente> se materializa como Workflow/Terminar . RESTRICCIONES CRITICAS Usar .NET 10, C#, async/await y propagar CancellationToken por controller, service, repositorios y transacción. AtomicRequired requiere una sola MySqlConnection , una sola MySqlTransaction y tablas calificadas por base/esquema cuando WF y DA estén en bases distintas del mismo servidor. Dos conexiones, dos commits o una compensación manual no son atómicos y no están permitidos en este modo. Antes de la primera escritura validar la elegibilidad real: alias efectivo, servidor, base/esquema, conexión compartida, permisos de ambas tablas y prueba automatizada de rollback completo. Si no se cumple, devolver WORKFLOW_ATOMICITY_UNAVAILABLE sin mutar datos. EventualConsistency sólo puede existir como política explícita aprobada por D-01 , parametrizada por ruta/tenant y auditada. No es fallback automático de AtomicRequired y no se implementa en este corte sin decisión documentada. Todo update de estado, auditoría e idempotencia debe ser condicional y verificar filas afectadas. Cero o más de una fila esperada implica rollback y conflicto controlado. No usar WebForms, Session , HttpContext.Current , ConfigurationManager , DataTable , dynamic , código compilado en ejecución, VBCodeProvider , dependencias del legado ni reglas if por ruta. Usar consultas parametrizadas y metadatos confiables/allowlist. Está prohibido construir sentencias con valores externos o identificadores controlados por el cliente. No iniciar transacción ni hacer escrituras antes de resolver autorización, tarea activa, ruta efectiva, conector y reglas. Un fallo funcional deja intactos Workflow, DA, auditoría e idempotencia. El controller usa [ApiController] , [Authorize] y AppResponses<T> . No SQL, no acceso directo a repositorios; delegar a service/use case. CONTRATO HTTP Y OPENAPI Exponer y documentar en Swagger/OpenAPI: POST /api/workflow/tareas/{idTarea}/terminaciones El request manual incluye idConector , tokenVersion y los datos funcionales que el Prompt 02 permita para validar reglas. La rama de destino gestionado incluye policyVersion , managedDestinationPreviewToken y tokenVersion ; no acepta idConector , usuario ni destino proporcionados por el cliente. Idempotency-Key llega como header obligatorio y se asocia a usuario, tarea y operación. No recibir alias, usuario, destino, ruta, actividad, estado ni decisión de consistencia desde cliente. El response 200 / 201 devuelve AppResponses<T> con id de tarea cerrada, tarea sucesora cuando exista, estado de sincronización DA, modo de consistencia aplicado e identificador de auditoría seguros. Declarar ProducesResponseType y documentar 400 , 401 , 403 , 404 , 409 , 422 , 500 y 503 cuando apliquen. Repetir la misma idempotency key con el mismo usuario, tarea y payload compatible devuelve el resultado original sin una segunda transición. Una solicitud con una key nueva para una tarea ya cerrada devuelve conflicto controlado; una misma key con payload incompatible se rechaza también de forma controlada. ERRORES, SEGURIDAD Y OBSERVABILIDAD Aplicar ErrorCatalog , ErrorDescriptor , ErrorResponseFactory y Sanitizacion . Cada error funcional debe devolver Code estable, UserMessage seguro y requestId /meta de correlación. No ex.Message crudo hacia frontend : nunca exponer excepciones, stack trace, rutas internas, SQL, detalles de conexión o secretos; devolver mensaje sanitizado y UserMessage . Definir o registrar códigos equivalentes a: WORKFLOW_ATOMICITY_UNAVAILABLE → 503, sin escrituras. WORKFLOW_TASK_NOT_FOUND_OR_INACTIVE → 404. WORKFLOW_TASK_ACCESS_DENIED → 403. WORKFLOW_CONNECTOR_NOT_AVAILABLE y WORKFLOW_TRANSITION_KIND_NOT_SUPPORTED → 409/422. WORKFLOW_RULE_VALIDATION_FAILED → 422. WORKFLOW_TASK_CONCURRENCY_CONFLICT → 409. WORKFLOW_IDEMPOTENCY_KEY_REUSED_WITH_DIFFERENT_PAYLOAD → 409. WORKFLOW_MANAGED_DESTINATION_UNAVAILABLE o WORKFLOW_COMPLETION_PREVIEW_TOKEN_INVALID → 409/422, sin escrituras. WORKFLOW_TRANSACTION_UNEXPECTED_ERROR → 500, con rollback y mensaje genérico. Registrar logs estructurados por fase/stage ( Preconditions , Resolve , Begin , CloseTask , CreateSuccessor , UpdateRadicacion , Audit , Commit , Rollback ) con requestId , usuarioId , alias lógico permitido, identificadores no sensibles, durationMs , errorCode y metaStatus . Sanitizacion prohíbe registrar tokens, passwords, connection strings, contenido documental y SQL sensible; tampoco registrar el request completo, secretos o datos personales innecesarios. PERSISTENCIA, CONCURRENCIA E IDEMPOTENCIA Definir contratos explícitos, por ejemplo IWorkflowTransitionUnitOfWork , IWorkflowTransitionRepository , IRadicacionTransitionRepository , IWorkflowIdempotencyRepository e ICompleteWorkflowTaskService . La unidad de trabajo es dueña de abrir, confirmar y revertir una única conexión/transacción compartida; repositorios reciben esa conexión y transacción, no crean otras en forma implícita. Para CRUD convencional usar DapperCrudEngine y QueryOptions conforme al patrón vigente. Las operaciones compuestas de transición, lock y estados condicionales pueden usar Dapper parametrizado en repositorios especializados, explicando en la documentación por qué no corresponden a CRUD genérico. No permitir interpolación de entradas de usuario en consultas. La consistencia se debe comprobar con condiciones persistidas, no sólo en memoria: Bloqueo o compare-and-swap de la tarea activa con tokenVersion /estado esperado. Cierre condicional de exactamente una tarea activa. Inserción única de la sucesora, vinculada a la transición/auditoría. Actualización DA dentro de la misma transacción sólo cuando configuración lo ordena. Registro de auditoría e idempotencia antes de COMMIT . Ante excepción, cancelación o conteo inesperado, ROLLBACK completo y sin efectos secundarios posteriores. Registrar DI en DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs ; este módulo usa DocuArchi.Api/Infrastructure/DependencyInjection/WorkflowTerminarServiceCollectionExtensions.cs y expone AddWorkflowTerminar(IServiceCollection services, IConfiguration configuration) . En Program.cs sólo se permite la llamada de alto nivel builder.Services.Add<Modulo>(builder.Configuration) ; para este módulo, builder.Services.AddWorkflowTerminar(builder.Configuration) . Las dependencias concretas se mantienen dentro de la extensión. No usar BuildServiceProvider , service locator ni registro monolítico. DOCUMENTACION TECNICA Antes de documentar, ubicar documentación existente de Workflow/Terminar y actualizar documentación existente que describa transiciones, consistencia o Radicación; si no se encuentra, solicitar ruta al usuario antes de crear documentación paralela. Usar la ruta canónica Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/ ; para este cambio, Docs/Workflow/Terminar/Core/SCRUM-000-terminar-tarea-workflow/ . Incluir 01-Resumen.md , 02-Cambios-Tecnicos.md , 03-Funciones.md , 04-Contratos.md , 05-Pruebas.md , 06-Observabilidad.md y 09-Riesgos-Y-Compatibilidad.md . Para el estándar end-to-end agregar o actualizar 02-Modelo-De-Requerimientos.md , 03-Cambios-Tecnicos.md , 04-Funciones.md , 05-Contratos-Api.md , 06-Documento-Tecnico-Frontend.md , 07-Pruebas.md , 08-Observabilidad.md y Diagramas/01-Casos-De-Uso.md , Diagramas/02-Secuencia.md , Diagramas/03-Estados.md , Diagramas/04-Clases.md . 03-Funciones.md debe registrar por cada función pública sus parámetros, retorno, errores, autorización, lecturas/escrituras, transacción y comportamiento ante rollback. Documentar también la prueba de atomicidad G-01, los alias efectivos sin secretos, los criterios de G-04 y la tabla de decisiones para AtomicRequired / EventualConsistency . PRUEBAS OBLIGATORIAS Agregar pruebas unitarias, de integración focales y de base de datos transaccional según convenciones vigentes. Cubrir como mínimo: Transición Normal exitosa: un cierre, una sucesora, DA cuando aplique, auditoría e idempotencia. Usuario no autorizado, tarea inexistente/inactiva, conector no disponible y regla incumplida: cero escrituras. Token/estado obsoleto y dos solicitudes paralelas: un único cierre, una única sucesora y conflicto controlado para la otra. Doble reintento con la misma idempotency key: resultado original sin duplicar; misma key con payload distinto: conflicto. Fallo inducido después de cerrar WF y antes de actualizar DA: rollback completo y ninguna auditoría/idempotencia confirmada. Conexión/alias no elegible o privilegios insuficientes: WORKFLOW_ATOMICITY_UNAVAILABLE antes de mutar. Prueba real de una conexión escribiendo WF y DA seguida de rollback, verificando ambas tablas para cada topología habilitada. Destino gestionado válido: recalcula política y destino, usa idTarea real y ejecuta una sola transición Normal ; token o política obsoletos no escriben. Conector final, automático no gestionado o reasignación: rechazo controlado sin cerrar tarea. Cancelación durante la operación y excepción inesperada: rollback, respuesta sanitizada y sin eventos/correos/outbox. Ejecutar dotnet build sobre la solución o proyectos impactados y dotnet test sobre pruebas unit y focales/afectadas. Reportar comandos reales, resultado, número de pruebas y toda limitación reproducible de infraestructura. CRITERIOS DE ACEPTACION El endpoint autenticado usa [ApiController] , [Authorize] , AppResponses<T> y Swagger/OpenAPI con contrato y códigos HTTP documentados. La transición normal se ejecuta sólo tras resolver en servidor tarea, ruta efectiva, conector, reglas, permisos y compuertas G-01/G-04. AtomicRequired confirma o revierte conjuntamente WF, DA, auditoría e idempotencia mediante una única conexión/transacción; ante cualquier falla no queda estado parcial. Sin elegibilidad de transacción cruzada se rechaza antes de escribir; no existe fallback silencioso ni doble commit. Concurrencia e idempotencia persisten una única transición y entregan resultados/conflictos controlados. Final, automático y reasignación no producen cierre accidental en este corte. Repositorios usan DapperCrudEngine y QueryOptions donde aplican, y consultas parametrizadas especializadas para el flujo compuesto. Errores, ErrorCatalog , ErrorDescriptor , ErrorResponseFactory , Sanitizacion , logs y métricas cumplen los contratos definidos sin filtrar datos sensibles. DI modular, documentación técnica, diagramas, dotnet build y pruebas unit/focales quedan actualizados. ENTREGABLE FINAL Entregar: Archivos creados/modificados con ruta física y responsabilidad. Contrato HTTP, request/response, códigos de error e idempotency key. Diseño de unidad de trabajo y evidencia de la política AtomicRequired /G-01/G-04. Explicación de locks, conteos condicionales, rollback e idempotencia. Resultado de dotnet build y dotnet test , con pruebas ejecutadas y limitaciones. Enlaces a documentación/diagramas, riesgos abiertos y alcance diferido a los Prompts 04 y 05.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-377-motor-transaccion-atomica.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Topology template: none

Allowed topology templates:
- none
- dto-service-api-core

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: https://github.com/miguelurueta/DocuArchiCore/pull/560

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | none | Merge before Models |
| 2 | MiApp.Models | implementation | repo_build | MiApp.DTOs | Merge after DTOs validation |
| 3 | MiApp.Repository | implementation | repo_build | MiApp.DTOs, MiApp.Models | Merge after contracts and models |
| 4 | MiApp.Services | implementation | repo_build | MiApp.DTOs, MiApp.Models, MiApp.Repository | Merge after persistence contracts |
| 5 | DocuArchi.Api | implementation | repo_build | MiApp.DTOs, MiApp.Models, MiApp.Repository, MiApp.Services | Merge after service/API contract validation |
| 6 | DocuArchiCore | final_integration | full_reconstruct | DocuArchi.Api | All satellite PRs merged; full reconstruction and Swagger validation pass |
## Arquitectura extensible de terminación

SCRUM-377 mantiene un único orquestador atómico (`CompleteWorkflowTaskService`) y
selecciona una estrategia de terminación por tipo. En este corte solo se habilita
`NormalConnectorTerminationStrategy`; Automático, Reasignación y Final quedan
diferidos hasta contar con políticas y contratos propios. Las estrategias no crean
conexiones ni transacciones: reciben el `WorkflowTransitionScope` del orquestador.

### Actividades virtuales de responsable

La evidencia del legado (`workflow/ClassWorkflow.vb`, `Terminar_Tarea_Workflow`) demuestra
que `USUARIORESPONSABLE` y `USUARIORESPONSABLERADICADOR` son actividades virtuales con
resolución dinámica de destino. No deben tratarse como una simple enumeración de tipo ni
aceptar destino aportado por el cliente. Se incorporan al diseño como una política
`DestinationResolutionPolicy` server-side, inicialmente dentro de la variante Normal,
con estas reglas: resolver plantilla/radicado, usuario de gestión, usuario Workflow,
grupo y actividad; exigir la relación radicador→gestión para `USUARIORESPONSABLERADICADOR`;
rechazar relaciones faltantes; y rechazar flujos externos. La política queda separada de
la autorización del actor y de la creación de la sucesora.

### Decisión de alcance SCRUM-377

Dentro de este SCRUM se registra y prueba el contrato, las fuentes, los rechazos y la
trazabilidad de ambas políticas. La implementación productiva del lector/resolver
server-side se deja como tarea verificable posterior del mismo SCRUM, porque el resolver
permanece fail-closed cuando una política obligatoria carece de datos o lector moderno.
La composición productiva usa `WorkflowTerminationPreparationResolver` y sus puertos
tipados; no habilita una terminación si la preparación no queda completamente resuelta.

### Regla confirmada por el propietario

Queda aprobada la regla de que `USUARIORESPONSABLE` y
`USUARIORESPONSABLERADICADOR` son actividades virtuales con destino calculado
exclusivamente por el servidor. El cliente no puede suministrar ni alterar usuario,
grupo o actividad sucesora; las relaciones faltantes o la incompatibilidad con flujo
externo producen rechazo sin escrituras. Esta decisión es base obligatoria para la tarea
de implementación del resolver.

### Sucesora individual o grupal

El propietario aprobó que una transición Normal pueda crear una sucesora individual o
grupal. Para destino individual, el plan contiene un `WorkflowUserId` concreto. Para
destino grupal, `WorkflowUserId` es nulo y el plan contiene el `WorkflowGroupId` confiable;
la fila de `estados_tarea_workflow` persiste la actividad sin `Id_Usuario`, y el grupo se
deriva y valida mediante `grupos_workflow.id_Actividad` más la ruta efectiva. Las dos
modalidades son mutuamente excluyentes y se calculan en servidor. No resolver un usuario
no es error cuando existe exactamente un grupo activo y coherente; sí son errores la
ausencia de ambos destinos y cualquier relación ambigua. Esta decisión reemplaza la
recomendación previa de exigir siempre `WorkflowUserId > 0`.

### `BalancedUser` fuera de alcance

El propietario aprobó bloquear `BalancedUser` hasta un cambio específico. SCRUM-377
habilita sólo `DirectUser` y `Group`. Si el conector exige balanceo
(`estado_valida_balanceo = 1`) y no trae un destino individual ya resuelto por una
política permitida, el servidor rechaza la preparación antes de abrir la UoW. No invoca
el balanceador legacy, no selecciona por contadores y no degrada automáticamente a una
tarea grupal. El cambio futuro deberá resolver selección determinista, concurrencia,
contadores, auditoría, idempotencia y rollback como una unidad coherente.

### Origen Ruta/Flujo derivado de la tarea

El propietario aprobó conservar sólo `ConnectorId` en el request. El servidor determina
el origen de forma mutuamente excluyente desde la tarea activa:
`ID_FLUJO_TRABAJO = 0` consulta exclusivamente conectores de Ruta y
`ID_FLUJO_TRABAJO > 0` consulta exclusivamente conectores de Flujo, exigiendo en este
último caso una actividad de flujo fuente válida y coherente. El cliente no declara el
origen. La preparación rechaza estados incompletos, cero o múltiples coincidencias, y el
lock/CAS vuelve a verificar flujo y actividad antes de escribir. Así, identificadores
numéricamente iguales en las dos tablas no generan ambigüedad.

### Política Normal por defecto y actividades virtuales

La actividad destino se consulta mediante el join server-side
`wf.listado_actividades_workflow.Actividades_Generales_Workflow_Id_Actividad_General`
→ `wf.actividades_generales_workflow.Id_Actividad_General`. La evidencia legacy confirma
en la tabla general las columnas `Tipo_Actividad`, `Nombre_tipo_actividad` y
`Agrupacion_actividad`, y confirma que `USUARIORESPONSABLE` y
`USUARIORESPONSABLERADICADOR` se discriminan por `Nombre_tipo_actividad`. Esta lectura no
clasifica la operación de terminación.

`TerminarTarea` de SCRUM-377 aplica Normal por defecto. Los dos nombres especiales sólo
seleccionan una política virtual de resolución de destino dentro de Normal. Cualquier otro
nombre de actividad continúa como Normal ordinaria; no requiere una fila de mapeo moderna.
Automática, Final y Reasignación serán políticas futuras activadas por contratos explícitos
propios, no por el tipo o nombre de actividad. `actividad_final` tampoco selecciona ni veta
la política de este endpoint. Los IDs de actividad general no se codifican en C#.

### Requisitos documentales sin lector moderno

Las banderas `Estado_soicita_autorizacion`,
`Estado_soicita_autorizacion_firma_digital`, `Estado_copia_estructura`,
`Estado_asigna_expediente`, `estado_firma_digital` y, para Flujo,
`Estado_copia_estructura_total` aplican una política temporal fail-closed. Cero significa
que la comprobación no es exigida. Un valor activo exige un lector moderno registrado y
una respuesta satisfecha y vigente. Si no existe lector, la fuente es indeterminada o la
respuesta no acredita el requisito, la preparación rechaza antes de abrir la UoW; nunca
supone el requisito cumplido ni invoca el ejecutor legacy.

### Cardinalidad aprobada del estado DA

Cuando el plan server-side exige sincronización DA, debe resolver exactamente una fila
objetivo coherente con tarea, radicado y estado esperado. Cero filas y más de una fila son
conflictos controlados: se rechazan antes de la UoW cuando se detectan en preparación y se
vuelven a verificar mediante escritura condicional dentro de la transacción. Ningún caso
permite cerrar Workflow ni modificar DA parcialmente.

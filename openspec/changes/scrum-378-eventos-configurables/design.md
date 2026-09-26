## Context

- Jira issue key: SCRUM-378
- Jira summary: EVENTOS-CONFIGURABLES
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-378

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

Prompt 04 — Eventos configurables y extensibilidad segura CONTEXTO El legado permite asociar scripts como PRETERMINARACTIVIDAD , TERMINARACTIVIDAD y FINALIZAR , que compila y ejecuta código VB en tiempo de ejecución dentro del proceso web con acceso a Session y conexiones. Ese mecanismo no puede migrarse a .NET 10: no posee límite de seguridad, versionado ni transaccionalidad confiable. El motor nuevo requiere extensibilidad configurable, pero separa validación, transición transaccional e integración externa. La configuración selecciona capacidades previamente aprobadas; no entrega código arbitrario para que la API lo ejecute. ROL ESPERADO Actúa como arquitecto .NET 10, especialista en seguridad de aplicaciones y sistemas de integración. Implementa la infraestructura de eventos sólo después de que las decisiones D-02 (semántica de eventos), D-04 (plugins excepcionales) y D-07 (notificaciones) estén aprobadas. Revisa los patrones reales de la solución antes de cambiar código y no portes VBCodeProvider , CodeDom, WebForms, Session ni cadenas de conexión o scripts del repositorio legado. OBJETIVO Proporcionar extensibilidad segura para la terminación de Workflow: validaciones previas puras capaces de vetar antes de escribir, y efectos posteriores entregados por outbox con idempotencia y reintento. Una vez que la transición se confirma, un evento posterior fallido no puede revertir Workflow ni Radicación. El resultado debe permitir evolucionar integraciones y notificaciones sin recompilar la API para cada configuración, manteniendo un catálogo de eventos/handlers versionado, aprobado y auditable. MODELO Y ALCANCE FUNCIONAL Implementar contratos tipados y un catálogo de capacidades, no un intérprete de scripts: Contrato Momento Efecto permitido Política BeforeTransition Antes de BEGIN y revalidable en la transición Validación pura, sin efectos externos persistentes Puede vetar con violaciones estructuradas. AfterTransition Después de COMMIT , vía outbox Integración/notificación idempotente No revierte la transición; reintenta o queda visible como fallido. CompensableIntegration Worker posterior, sólo si es crítico Efecto externo con compensación explícita Exige clave de idempotencia, timeout y compensación aprobada. BeforeFinalization / AfterFinalization Para conector final, futuro Prompt 05 Equivalentes a los anteriores No habilitar hasta la política de finalización. Definir al menos: IWorkflowEventCatalog para eventos, versión, estado de aprobación, propietario y capacidades permitidas. IBeforeTransitionHandler con entrada mínima y BeforeTransitionResult ; sólo devuelve permitido/veto y violaciones con Code / UserMessage . IWorkflowOutboxRepository para registrar el intent de evento dentro de la transacción de la transición. IWorkflowOutboxDispatcher /worker para reclamar, ejecutar, reintentar, marcar éxito/fallo y aplicar deduplicación. IAfterTransitionHandler y ICompensableIntegrationHandler para handlers tipados, seleccionados por catálogo y no por reflexión/código proporcionado por el cliente. El payload del evento contiene sólo identificadores y contexto mínimo (transición, tarea, conector, usuario lógico, idempotency key, requestId y versión de contrato). El worker recarga los datos necesarios con sus propios permisos; no serializar documentos, secretos, claims completos, objetos de conexión ni datos internos innecesarios. Modificar el flujo transaccional del Prompt 03 únicamente para insertar la fila de outbox, cuando haya eventos posteriores aprobados, antes de COMMIT y mediante la misma conexión/transacción. El despacho ocurre después de confirmar. Si no hay eventos configurados, no se inserta outbox; si falla el dispatcher, la transición sigue confirmada y el evento queda reintentable/visible. Fuera de alcance: compilar, evaluar o ejecutar scripts legacy; invocar directamente integraciones desde el controller o dentro de la transacción; enviar correo directamente; habilitar plugins no aprobados; implementar la finalización de tarea; y usar outbox como sustituto de la prueba de atomicidad WF/DA. RUTAS CANONICAS DEL MULTI-REPO Usar las capas existentes sin crear estructuras paralelas: Controller existente, si requiere ajuste contractual: DocuArchi.Api/Controllers/Workflow/Terminar/ . DTOs: MiApp.DTOs/DTOs/Workflow/Terminar/ . Modelos/eventos/outbox: MiApp.Models/Models/Workflow/Terminar/ . Servicios, handlers y worker: MiApp.Services/Service/Workflow/Terminar/ . Repositorios: MiApp.Repository/Repositorio/Workflow/Terminar/ . DI: DocuArchi.Api/Infrastructure/DependencyInjection/WorkflowTerminarServiceCollectionExtensions.cs . Pruebas focales: en el proyecto existente, por ejemplo tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/ . La plantilla física multi-repo que debe preservarse es DocuArchi.Api/Controllers/<Dominio>/<Componente>/ , MiApp.DTOs/DTOs/<Dominio>/<Componente>/ , MiApp.Models/Models/<Dominio>/<Componente>/ , MiApp.Services/Service/<Dominio>/<Componente>/ y MiApp.Repository/Repositorio/<Dominio>/<Componente>/ ; para este módulo se materializa como Workflow/Terminar . RESTRICCIONES CRITICAS Usar .NET 10, C#, async/await y CancellationToken en API, handlers, repositorios y worker. No usar VBCodeProvider , CodeDom, Assembly.Load de artefactos no aprobados, dynamic , eval , reflection para invocar código configurable, Session , HttpContext.Current , IDbConnection expuesto a handlers, alias sensibles ni cadenas de conexión en payloads. AssemblyLoadContext puede aislar dependencias y descargar assemblies, pero no es un sandbox ni una frontera de seguridad. No usarlo como justificación para ejecutar código no confiable en la API. BeforeTransition debe ser determinista, de sólo lectura, con timeout y sin llamadas externas persistentes. Un veto impide el inicio de la transacción o provoca rollback si se revalida dentro de ella; no emite correo, outbox ni eventos posteriores. AfterTransition y CompensableIntegration se ejecutan exclusivamente por el dispatcher/worker después del commit, con deduplicación por evento, transición, versión y idempotency key. Nunca revierten el estado de Workflow o DA. El catálogo sólo permite handlers incluidos en la aplicación o plugins previamente aprobados, firmados/versionados y bajo feature flag. Un evento inexistente, deshabilitado, no aprobado o fuera de capacidades se rechaza con error funcional y no se ejecuta. Para plugin excepcional aprobado por D-04: compilar/validar al publicar versión, ejecutar en proceso/worker separado con cuenta de mínimo privilegio, timeout, cancelación, límites de recursos y red por allowlist; persistir hash, autor, aprobador, capacidades y feature flag. No implementar este plugin mientras D-04 no lo autorice. No construir sentencias con entradas externas. Todas las consultas son parametrizadas y los nombres de evento/handler se resuelven mediante catálogo y allowlist confiables. Si se modifica el límite HTTP, el controller usa [ApiController] , [Authorize] y AppResponses<T> . No SQL, no acceso directo a repositorios; delegar a service/use case. CONTRATOS HTTP, OPENAPI Y ERRORES Este prompt no crea una ruta pública de ejecución de eventos. Si el endpoint de terminación existente expone estado de eventos/outbox, documentarlo en Swagger/OpenAPI y mantener AppResponses<T> con ProducesResponseType para 200 , 400 , 401 , 403 , 404 , 409 , 422 y 500 según aplique. Los clientes no pueden enviar un nombre de handler, tipo, assembly, payload arbitrario ni decidir si un evento se ejecuta. Usar ErrorCatalog , ErrorDescriptor , ErrorResponseFactory y Sanitizacion . Toda respuesta de error debe incluir Code estable, UserMessage seguro y requestId /meta de correlación. No ex.Message crudo hacia frontend : no exponer stack trace, rutas, SQL, secretos, errores de broker/worker o detalles de infraestructura; responder con mensaje sanitizado y UserMessage . Registrar códigos equivalentes a: WORKFLOW_BEFORE_EVENT_VETOED . WORKFLOW_EVENT_NOT_APPROVED . WORKFLOW_EVENT_CONFIGURATION_INVALID . WORKFLOW_OUTBOX_DISPATCH_FAILED . WORKFLOW_EVENT_IDEMPOTENCY_CONFLICT . WORKFLOW_EVENT_HANDLER_UNEXPECTED_ERROR . PERSISTENCIA, DI Y OBSERVABILIDAD El repositorio encapsula persistencia del catálogo y outbox; el service decide fase, autorización y contrato; el worker sólo reclama/ejecuta handlers idempotentes. Ningún DTO HTTP, controller o handler recibe acceso SQL directo. Usar DapperCrudEngine y QueryOptions en CRUD de catálogo, configuración y estado de outbox según los patrones existentes. Las consultas de reclamación/lease, compare-and-swap y deduplicación pueden usar Dapper parametrizado en repositorios especializados, documentando por qué no corresponden a CRUD genérico. No interpolar valores de cliente en consultas. El outbox debe incluir identificador inmutable, tipo y versión, payload mínimo, idempotencyKey , correlación, estado, número de intentos, próxima ejecución, lease/control de concurrencia, resultado sanitizado y timestamps. Los índices/restricciones únicos deben impedir doble publicación de la misma intención confirmada. Registrar DI en DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs ; para este módulo, DocuArchi.Api/Infrastructure/DependencyInjection/WorkflowTerminarServiceCollectionExtensions.cs , con AddWorkflowTerminar(IServiceCollection services, IConfiguration configuration) . En Program.cs sólo se permite builder.Services.Add<Modulo>(builder.Configuration) ; para este caso, builder.Services.AddWorkflowTerminar(builder.Configuration) . Mantener los registros concretos dentro de la extensión; no usar BuildServiceProvider , service locator ni registro monolítico. Emitir logs/telemetría estructurada por fase/stage ( BeforeValidate , OutboxPersist , OutboxClaim , Dispatch , Retry , DeadLetter , Compensate ) con requestId , usuarioId , identificadores no sensibles, durationMs , errorCode y metaStatus . Aplicar Sanitizacion : no registrar tokens, passwords, connection strings, contenido documental ni SQL sensible; tampoco bodies completos, payloads con secretos o datos personales innecesarios. DOCUMENTACION TECNICA Antes de documentar, ubicar documentación existente de Workflow/Terminar y actualizar documentación existente sobre scripts, eventos, integraciones u outbox; si no se encuentra, solicitar ruta al usuario antes de crear documentación paralela. Usar Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/ ; para este cambio, Docs/Workflow/Terminar/Core/SCRUM-000-terminar-tarea-workflow/ . Incluir 01-Resumen.md , 02-Cambios-Tecnicos.md , 03-Funciones.md , 04-Contratos.md , 05-Pruebas.md , 06-Observabilidad.md y 09-Riesgos-Y-Compatibilidad.md . Para documentación de extremo a extremo, agregar o actualizar 02-Modelo-De-Requerimientos.md , 03-Cambios-Tecnicos.md , 04-Funciones.md , 05-Contratos-Api.md , 06-Documento-Tecnico-Frontend.md , 07-Pruebas.md , 08-Observabilidad.md y Diagramas/01-Casos-De-Uso.md , Diagramas/02-Secuencia.md , Diagramas/03-Estados.md , Diagramas/04-Clases.md . 03-Funciones.md debe detallar cada función pública con parámetros, retorno, errores, autorización, lecturas/escrituras, fase del evento y comportamiento de reintento. Documentar explícitamente la matriz legacy → política nueva: migrar a handler tipado, reformular como regla declarativa, retirar o bloquear hasta decisión funcional. PRUEBAS OBLIGATORIAS Agregar pruebas unitarias, focales de repositorio/worker y de integración transaccional según la convención vigente. Como mínimo cubrir: BeforeTransition permitido y veto previo: veto deja WF, DA, auditoría, idempotencia y outbox intactos. Handler previo con timeout/error: fallo controlado, sin mutación ni efecto externo. Transición confirmada con evento posterior: fila outbox escrita en la misma transacción y despachada una sola vez. Fallo posterior: Workflow/DA permanecen confirmados; outbox queda reintentable con backoff y no duplica el efecto. Dos workers reclaman el mismo mensaje: sólo uno ejecuta gracias a lease/condición persistida. Reintento con la misma idempotency key, evento/versionado y transición: no duplica la integración. Evento inexistente, deshabilitado, no aprobado, capacidad no permitida o payload inválido: rechazo sanitizado y auditable. El handler no recibe Session , HttpContext , conexiones, secretos ni datos documentales; los logs aplican sanitización. Plugin excepcional queda deshabilitado sin D-04, y su configuración no puede habilitarse por cliente. Cancelación y fallo de infraestructura durante dispatch: lease/reintento coherente, telemetría y ausencia de rollback de transición. Ejecutar dotnet build para los proyectos impactados y dotnet test sobre pruebas unit y focales/afectadas. Informar los comandos reales, resultados, cantidad de pruebas y limitaciones reproducibles. CRITERIOS DE ACEPTACION No existe compilación o ejecución de scripts legacy/arbitrarios dentro de DocuArchi.Api . Los eventos previos son puros, vetan antes de persistir y no generan efectos externos. Los eventos posteriores se persisten en outbox con la misma transacción de la transición y se despachan después del commit de manera idempotente. Un error posterior no revierte WF/DA; se reintenta o queda visible con estado operativo y trazabilidad. Catálogo, versiones, aprobaciones, capacidades y feature flags restringen qué handlers pueden ejecutarse. El plugin excepcional permanece deshabilitado hasta D-04 y, si se aprueba, queda fuera del proceso API con mínimo privilegio. API, errores, ErrorCatalog , ErrorDescriptor , ErrorResponseFactory , Sanitizacion , AppResponses<T> , Swagger/OpenAPI y observabilidad cumplen los contratos definidos. Persistencia usa DapperCrudEngine y QueryOptions donde aplican, consultas parametrizadas, DI modular y pruebas de concurrencia/idempotencia. Documentación técnica, diagramas, dotnet build y pruebas unit/focales quedan actualizados. ENTREGABLE FINAL Entregar: Archivos creados/modificados con ruta y responsabilidad. Catálogo de eventos/handlers, contratos de entrada/salida y matriz legacy → política nueva. Diseño de outbox, deduplicación, lease, reintento, dead-letter y compensación si aplica. Catálogo de errores, autorización, sanitización y telemetría implementadas. Evidencia de dotnet build y dotnet test , con pruebas y limitaciones. Enlaces a documentación/diagramas y decisiones pendientes para finalización y notificaciones.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-378-eventos-configurables.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Topology template: dto-service-api-core

Allowed topology templates:
- none
- dto-service-api-core

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: DocuArchiCore PR #632 coordinates OpenSpec, documentation, architecture evidence and publish.

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Models | implementation | repo_build | none | Event/outbox contracts compile |
| 2 | MiApp.DTOs | implementation | repo_build | MiApp.Models | Client cannot send handler/type/assembly/payload |
| 3 | MiApp.Repository | implementation | repo_build | MiApp.Models | Parameterized persistence; no business logic |
| 4 | MiApp.Services | implementation | repo_build | Models + Repository | Before is pure; After is outbox-only |
| 5 | DocuArchi.Api | implementation | repo_build | DTOs + Services | AppResponses and modular DI |
| 6 | DocuArchiCore | final_integration | full_reconstruct | all previous | OpenSpec, documentation, architecture review and E2E evidence approved |

## Confirmed Decisions

- D-02: Semantic resolution of connectors/rules is provided by Prompt 02 and is not redefined by SCRUM-378.
- D-04: Exceptional plugins remain disabled in this change; no API-side dynamic code, reflection-selected code or untrusted assembly execution is allowed.
- D-07: Notifications are represented only as outbox intentions. Workflow does not send mail or depend on legacy SMTP/provider repositories.

## Confirmed Scope

- Change type: backend end-to-end infrastructure update for `Workflow/Terminar`.
- Primary goal: replace legacy event scripts with safe typed catalog, pure before-transition validation and posterior outbox dispatch.
- Existing canonical paths:
  - `DocuArchi.Api/Controllers/Workflow/Terminar/`
  - `DocuArchi.Api/Infrastructure/DependencyInjection/WorkflowTerminarServiceCollectionExtensions.cs`
  - `MiApp.DTOs/DTOs/Workflow/Terminar/`
  - `MiApp.Models/Models/Workflow/Terminar/`
  - `MiApp.Services/Service/Workflow/Terminar/`
  - `MiApp.Repository/Repositorio/Workflow/Terminar/`
  - `tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/`
- Documentation target: `Docs/Workflow/Terminar/Core/SCRUM-378-eventos-configurables/`.
- Existing documentation to reference instead of duplicating:
  - `Docs/Workflow/Terminar/Core/SCRUM-376-conectores-regla-terminar-tarea/`
  - `Docs/Workflow/Terminar/Core/SCRUM-377-motor-transaccion-atomica-terminar-tarea/`
  - `Docs/Architecture/Workflow/Terminar/Prompt/BackEnd/04-eventos-y-extensibilidad.md`

## Logical Persistence Model

Catalog entries must expose at least:

- eventName, version, phase, approvalState, owner, handlerKey, capabilities, featureFlag, plugin metadata when applicable and timestamps.

Outbox entries must expose at least:

- immutable outboxId, eventName, version, phase, transition/task/connector identifiers, logical user, minimal payload, idempotencyKey, correlation/requestId, state, attempt count, next attempt, lease owner/expiration, sanitized result and timestamps.

Uniqueness must prevent duplicate confirmed intentions for the same event, version, transition and idempotency key. Claiming must use a persisted lease/compare-and-swap pattern so two workers cannot execute the same message.

## Non-goals

- No VBCodeProvider, CodeDom, WebForms, Session or HttpContext.Current migration.
- No arbitrary script execution, dynamic code, reflection-based handler invocation from configuration or client-provided assemblies.
- No direct integrations from controller or inside the transition transaction.
- No direct SMTP or legacy notification repository usage.
- No finalization events until the finalization policy/prompt is approved.

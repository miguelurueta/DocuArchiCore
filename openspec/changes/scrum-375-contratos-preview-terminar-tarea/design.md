## Context

- Jira issue key: SCRUM-375
- Jira summary: CONTRATOS-PREVIEW-TERMINAR-TAREA
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-375

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

Prompt 01 — Contratos y preview de terminación de tarea Workflow ROL ESPERADO Actúa como arquitecto y desarrollador backend senior .NET 10. Implementa el primer corte vertical del módulo Workflow / Terminar con código mantenible, auditable y alineado con el patrón multi-repo vigente. Antes de cambiar código, inspecciona las convenciones y proyectos existentes; no inventes proyectos paralelos ni copies el motor legado. OBJETIVO Exponer un endpoint autenticado que entregue el preview de transiciones permitidas para una tarea Workflow activa. El preview es estrictamente de lectura: identifica la tarea activa, resuelve su ruta efectiva y devuelve los conectores dinámicos disponibles para el usuario actual, con sus reglas y requisitos declarativos. Este corte no termina la tarea ni ejecuta scripts, integraciones, correos, eventos ni escrituras en Workflow o Radicación. El diseño es la base contractual del posterior comando de terminación: la transición se resuelve desde la tarea activa, nunca desde la ruta configurada del tipo documental. CONTEXTO LEGACY OBLIGATORIO DE CONSULTA Antes de implementar, contrastar el contrato con la evidencia del repositorio legacy ubicado en D:\\imagenesda\\GestorDocumental\\Desarrollo\\old\\oldanterior\\GestionDocumental-Docuarchi.net\\ . Esta consulta es obligatoria, acotada y de sólo lectura: su propósito es conservar comportamiento funcional verificable, no trasladar código ni dependencias antiguas. Levantar y dejar trazabilidad de los siguientes puntos en la documentación técnica: Cómo el legado identifica una tarea realmente activa, su instancia, ruta efectiva y actividad origen; en particular, los estados/persistencia que evitan inferir la ruta desde el tipo documental. Cómo obtiene conectores dinámicos por Ruta desde actividades_disponibles_envio y por Flujo desde wf_registro_conectores_actividades_envio_flujo_trabajo . Cómo resuelve autorización por usuario, grupo, rol, asignación y usuario fuente, y qué información del contexto web consumía para ello. Qué columnas/configuración representan actividad destino, tipo de conector, prioridad y requisitos funcionales que el preview debe expresar. Qué datos mostraba o necesitaba el WebForm para presentar la transición, diferenciándolos de las validaciones que sólo pueden decidirse en backend. La correspondencia entre esos hallazgos y los contratos nuevos ResolvedTransitionConnector , requisitos declarativos y errores funcionales. Usar como apoyo la exploración existente en Docs/Architecture/Workflow/Terminar/Exploracion/ . Si una regla o campo legacy no tiene dueño funcional, evidencia de uso o equivalencia clara, marcarlo como pendiente y no incorporarlo silenciosamente al contrato. La consulta legacy no autoriza portar ClassWorkflow.vb , Class_actividades_disponibles_envio , WebForms, Page , Session , SQL heredado, scripts PRETERMINARACTIVIDAD / TERMINARACTIVIDAD / FINALIZAR , VBCodeProvider ni cadenas de conexión. El resultado debe ser una especificación y mapeo verificables en .NET 10, no una migración literal. ALCANCE FUNCIONAL Implementa el caso de uso ConsultarTransicionesDisponibles : Recibir el identificador de tarea y el contexto autenticado. Validar formato y existencia de la tarea activa. Resolver la ruta efectiva y actividad actual de la instancia en ejecución. Consultar conectores dinámicos configurados para esa actividad: por ruta: actividades_disponibles_envio ; por flujo: wf_registro_conectores_actividades_envio_flujo_trabajo . Aplicar autorización por usuario, grupo, rol o asignación según los datos disponibles, sin confiar en datos enviados por el cliente. Devolver contratos estables que distingan conector normal, final, automático o reasignación, destino, reglas/requisitos configurados y autorización efectiva. Producir errores funcionales controlados: tarea no encontrada/inactiva, formato inválido y acceso denegado. Fuera de alcance explícito: terminar una tarea, crear una sucesora, cambiar estados, actualizar Radicación ( DA ), ejecutar scripts dinámicos, publicar eventos, escribir outbox, enviar correo, compilar código en tiempo de ejecución o usar componentes del repositorio legado. RUTAS CANONICAS DEL MULTI-REPO Ubica cada artefacto nuevo en la capa que le corresponde. Usa estos paths físicos canónicos y conserva el namespace consistente con la solución: Controller: DocuArchi.Api/Controllers/Workflow/Terminar/ . DTOs HTTP: MiApp.DTOs/DTOs/Workflow/Terminar/ . Modelos de dominio/lectura: MiApp.Models/Models/Workflow/Terminar/ . Servicio o caso de uso: MiApp.Services/Service/Workflow/Terminar/ . Repositorios y acceso a datos: MiApp.Repository/Repositorio/Workflow/Terminar/ . Registro modular de DI: DocuArchi.Api/Infrastructure/DependencyInjection/WorkflowTerminarServiceCollectionExtensions.cs . Pruebas focales: bajo el proyecto de pruebas existente, por ejemplo tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/ ; no crear un proyecto de pruebas duplicado sin justificación. No crear carpetas genéricas como Workflow/ , Services/ , Repositories/ o DTOs/ fuera de esas rutas para este caso de uso. Como convención transversal y verificable del multi-repo, toda API debe declarar además la plantilla canónica DocuArchi.Api/Controllers/<Dominio>/<Componente>/ ; para este corte se materializa como DocuArchi.Api/Controllers/Workflow/Terminar/ . RESTRICCIONES CRITICAS Plataforma: .NET 10, C#, async/await con CancellationToken desde controller hasta repositorio. No usar WebForms, Session , HttpContext.Current , ConfigurationManager , DataTable , dynamic , VBCodeProvider , compilación dinámica, SQL concatenado ni dependencias del repositorio legado. El controller debe llevar [ApiController] y [Authorize] . No SQL, no acceso directo a repositorios; delegar a service/use case. No debe contener reglas de negocio ni llamadas directas a repositorios. Usar el contexto autenticado y claims normalizados para alias y usuario. El DefaultAlias / defaulaliaswf efectivo se toma del contexto confiable de la solicitud, no del body, query string o ruta. La operación es read-only. No debe abrir transacciones de escritura ni modificar tablas de Workflow, Radicación, auditoría, outbox o notificaciones. No revelar información de conectores o tareas a un usuario no autorizado. Si la tarea existe pero el usuario no puede verla, devolver el error funcional definido sin filtrar datos internos. Los conectores son dinámicos: no codificar una lista de botones/transiciones en C# ni asumir que el nombre de un conector determina su comportamiento. El campo de tipo de transición es declarativo y debe soportar Normal , Final , Automatico y Reasignacion . Las reglas se devuelven como requisitos declarativos para el front; su validación autoritativa ocurrirá nuevamente en el comando de terminación posterior. CONTRATO HTTP Y OPENAPI Implementa y documenta con Swagger/OpenAPI el endpoint: GET /api/workflow/tareas/{idTarea}/transiciones El controller debe declarar respuestas documentadas ( ProducesResponseType ) para 200 , 400 , 401 , 403 , 404 y 500 , y retornar siempre AppResponses<T> . Contrato de éxito ( 200 ): {
  "success": true,
  "data": {
    "idTarea": 123,
    "estadoTarea": "Activa",
    "tokenVersion": "opaque-concurrency-token",
    "rutaEfectiva": {
      "idRuta": 10,
      "idActividadActual": 25,
      "nombreActividadActual": "Revisar"
    },
    "transiciones": [
      {
        "idConector": 7,
        "nombre": "Enviar a gestión",
        "idActividadDestino": 31,
        "nombreActividadDestino": "Gestión",
        "tipo": "Normal",
        "permitida": true,
        "requisitos": {
          "respuestaObligatoria": false,
          "anexoObligatorio": true,
          "firmaObligatoria": false,
          "autorizacionObligatoria": false,
          "expedienteObligatorio": false,
          "copiasObligatorias": false
        }
      }
    ]
  },
  "message": null,
  "requestId": "..."
} tokenVersion es un valor opaco de concurrencia asociado a la tarea y al preview resuelto. El cliente sólo puede conservarlo para enviarlo sin transformarlo en el comando posterior; no puede interpretarlo, fabricarlo, registrarlo ni reutilizarlo después de refrescar/cambiar el preview. El comando vuelve a validar tarea, autorización, conector y token. No exponer alias, cadenas de conexión, SQL, estados internos del motor ni campos de administración que el front no necesita. Si la convención de AppResponses<T> ya define envoltura, nombres o meta , reutilízala y adapta el DTO al estándar existente en vez de crear una respuesta competidora. MANEJO DE ERRORES Y SEGURIDAD Integra el patrón existente de ErrorCatalog , ErrorDescriptor , ErrorResponseFactory y Sanitizacion . Toda respuesta de error debe tener Code estable, UserMessage seguro y requestId /meta de correlación. No ex.Message crudo hacia frontend : nunca devolver ex.Message , stack trace, SQL ni detalles de infraestructura; usar un mensaje sanitizado y UserMessage . Define o registra errores equivalentes a: WORKFLOW_TASK_ID_INVALID → 400. WORKFLOW_TASK_NOT_FOUND_OR_INACTIVE → 404, sin detallar datos internos. WORKFLOW_TASK_ACCESS_DENIED → 403. WORKFLOW_PREVIEW_UNEXPECTED_ERROR → 500 con mensaje genérico y trazabilidad interna. Los logs deben estar estructurados e incluir requestId , usuarioId , idTarea sólo si no es sensible, alias lógico permitido, fase/stage, resultado y durationMs . Aplicar Sanitizacion : no registrar tokens, passwords, connection strings, contenido documental ni SQL sensible. Para error controlado incluir errorCode y, cuando aplique, metaStatus ; no registrar el cuerpo completo de la petición ni datos personales innecesarios. DISEÑO INTERNO OBLIGATORIO Define interfaces pequeñas y testeables, por ejemplo: IConsultarTransicionesDisponiblesService o caso de uso equivalente. IWorkflowTaskPreviewRepository para tarea activa, ruta efectiva y actividad actual. IWorkflowConnectorPreviewRepository para conectores/rules dinámicas. IWorkflowAuthorizationService o adaptación explícita al servicio de autorización ya existente. El servicio debe orquestar autenticación/autorización, lectura de tarea, resolución de ruta efectiva, conectores y mapeo de respuesta. El repositorio encapsula MySQL y consultas parametrizadas. Para operaciones CRUD convencionales, usa DapperCrudEngine y QueryOptions conforme a los patrones del repositorio; para la consulta compuesta de preview, usa Dapper parametrizado y explica por qué no corresponde a un CRUD genérico. Nunca construir SQL con interpolación de datos de usuario. Registrar dependencias mediante una extensión modular en DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs ; para este módulo, el archivo concreto es DocuArchi.Api/Infrastructure/DependencyInjection/WorkflowTerminarServiceCollectionExtensions.cs . La extensión expone AddWorkflowTerminar(IServiceCollection services, IConfiguration configuration) . En Program.cs sólo se permite la llamada de alto nivel builder.Services.Add<Modulo>(builder.Configuration) ; en este caso, builder.Services.AddWorkflowTerminar(builder.Configuration) . Las dependencias concretas quedan encapsuladas en la extensión modular; no usar un método RegisterServices monolítico, BuildServiceProvider o service locator. DOCUMENTACION TECNICA Durante la implementación, crear o actualizar la documentación formal en la ruta canónica Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/ ; para este cambio, se materializa como Docs/Workflow/Terminar/Core/SCRUM-000-terminar-tarea-workflow/ . Debe incluir, como mínimo, estos documentos de control del cambio: 01-Resumen.md , 02-Cambios-Tecnicos.md , 03-Funciones.md , 04-Contratos.md , 05-Pruebas.md , 06-Observabilidad.md y 09-Riesgos-Y-Compatibilidad.md . Para el estándar end-to-end, complementar con 02-Modelo-De-Requerimientos.md , 03-Cambios-Tecnicos.md , 04-Funciones.md , 05-Contratos-Api.md , 06-Documento-Tecnico-Frontend.md , 07-Pruebas.md , 08-Observabilidad.md y diagramas en Diagramas/01-Casos-De-Uso.md , Diagramas/02-Secuencia.md , Diagramas/03-Estados.md , Diagramas/04-Clases.md . En 03-Funciones.md documentar por cada función pública parámetros, retorno, errores, autorización, lecturas y ausencia de escrituras. En 05-Contratos-Api.md describir endpoint, DTOs, códigos HTTP, catálogo de errores, ejemplos y compatibilidad. La documentación de observabilidad debe describir logs, requestId , durationMs , errorCode , metaStatus y política de sanitización. PRUEBAS OBLIGATORIAS Agregar pruebas unitarias del caso de uso y pruebas de integración/focales del endpoint o repositorio usando las convenciones existentes. Como mínimo cubrir: Tarea activa con conectores configurados de ruta y de flujo. Resolución desde la ruta efectiva de la tarea, no desde tipo documental. Conector final mostrado como Final , sin crear ni cerrar tareas. Usuario autorizado y usuario sin grupo/rol/asignación. Identificador inválido, tarea inexistente e inactiva. Ausencia de conectores como resultado válido documentado. Inyección SQL: todos los parámetros llegan parametrizados al repositorio. Confirmar que el preview no realiza escrituras ni dispara eventos, correos u outbox. Propagación de CancellationToken y saneamiento del error inesperado. Ejecutar dotnet build sobre la solución o proyectos impactados y dotnet test sobre las pruebas focales y las pruebas afectadas. Reportar los comandos reales, resultado, número de pruebas ejecutadas y cualquier limitación reproducible. CRITERIOS DE ACEPTACION El endpoint autenticado devuelve AppResponses<T> y se publica correctamente en Swagger/OpenAPI. Controller, DTOs, modelos, servicios, repositorios y DI quedan en las rutas canónicas del multi-repo. El preview refleja únicamente la tarea activa y la ruta efectiva; no usa una ruta inferida por tipo documental. Los conectores se obtienen de configuración dinámica y distinguen normal, final, automático y reasignación. La autorización se aplica en backend con el contexto autenticado; no se exponen transiciones no permitidas. La respuesta representa reglas declarativas, sin ejecutar código dinámico ni integrar servicios externos. No hay escrituras ni efectos secundarios en Workflow, Radicación, auditoría, outbox o notificaciones. Los errores siguen ErrorCatalog / ErrorDescriptor / ErrorResponseFactory , son sanitizados y no filtran detalles técnicos. Consultas parametrizadas, DapperCrudEngine / QueryOptions donde aplican, DI modular y CancellationToken están verificados por código y pruebas. Build, tests, documentación técnica, contratos API y observabilidad quedan actualizados. ENTREGABLE FINAL Entrega: Lista de archivos creados/modificados con su ruta física. Contrato HTTP final, DTOs y catálogo de errores con ejemplos sanitizados. Explicación de cómo se resolvió la ruta efectiva, conectores dinámicos, autorización y requisitos. Evidencia de dotnet build y dotnet test , incluyendo resultados y limitaciones si existen. Enlaces a la documentación técnica y diagramas actualizados. Riesgos, supuestos y decisiones pendientes para el Prompt 02, sin implementar todavía el comando de terminación.

## Discovery decisions

- **Scope confirmed:** this first vertical slice is a new authenticated, read-only
  Workflow preview API. Terminating tasks, dynamic-script execution, Workflow or
  Radicacion writes, events, email, and outbox remain out of scope for `SCRUM-375`.
- **Legacy contrast completed:** the legacy implementation identifies active tasks
  from the persisted task state (`ESTADO_TAREA = 0` and no completion date), resolves
  connectors from the route or flow table, and applies group/user/source-user data.
  These observations define the new contract only; no VB, Session, WebForms,
  `DataSet`, concatenated SQL, or legacy executor is reusable implementation code.
- **Classification correction:** `RUTA` and `FLUJO` are connector provenance, not
  functional transition kinds. The legacy read repositories choose one source from
  `FLUJO_TRABAJO_WF` and emit those values as `TipoDecision`/`TipoTransicion`; they
  do not evidence `Normal`, `Final`, `Automatico`, or `Reasignacion`. The new
  contract therefore carries `ConnectorSource = Ruta | Flujo` separately from the
  canonical `TransitionKind` enum.
- **Classification gate:** a returned connector needs a versioned, inventory-backed
  classification with a functional owner. `RUTA`/`FLUJO`, a connector label, a
  missing destination, or `actividad_final=1` are not defaults or inference rules.
  A raw connector whose classification is absent blocks the preview with the safe
  functional error `WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE`; it is not
  returned as `Normal` and is not hidden as an empty successful list.
- **OpenAPI correction:** the copied Jira prompt initially enumerated only
  `200/400/401/403/404/500`. The final preview contract additionally documents
  `409` for `WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE`, because a raw connector
  without approved classification is neither an empty result nor an infrastructure
  failure.
- **Contract-example correction:** the JSON example embedded in the copied Jira
  prompt is illustrative and superseded by the OpenSpec requirement. It omits
  `ConnectorSource` and asserts `anexoObligatorio` without a verified source. The
  final DTO may expose only source-backed rules and priority, and it must never use
  an example value as configuration or a default.
- **Legacy semantic boundaries:** the historical archive operation reaches a global
  `actividad_final=1`, but this is evidence for D-03 and not an explicit terminal
  connector. `Auto_terminar_flujo_documental` resolves a server-managed recipient
  and requests human confirmation, but the observed confirmation call passes `0` as
  positional `id_Tarea` to `Terminar_Tarea_Workflow`, whose first guard returns
  `YES` for that value. This version therefore proves only resolution/confirmation,
  not a successful ordinary termination, and it does not establish
  `TransitionKind.Automatico`. Reassignment is a privileged action with
  `id_conector=0`, owner/balancing exceptions and separate mutation semantics; it
  does not establish a route/flow connector of type `Reasignacion`.
- **Rules provenance:** a preview rule is exposed only with an authoritative source
  and mapping. In particular, the legacy response requirement comes from the
  Radicacion document-type policy, while a generic connector-level mandatory
  attachment has not been evidenced. The legacy has two distinct priority values:
  `Prioridad_Actividad` is persisted on a route connector but no consumption by the
  termination path was found, whereas task `ESTADO_PRIORIDAD` is user-changeable,
  shown in task lists, and copied to a successor. The preview cannot select or merge
  either semantic without an approved mapping and a flow equivalent. Missing mappings
  must not become `false`, synthetic priority, or client-side rules.
- **Repository and route confirmation:** the vertical slice requires canonical
  `Workflow/Terminar` components in `DocuArchi.Api`, `MiApp.DTOs`, `MiApp.Models`,
  `MiApp.Services`, and `MiApp.Repository`; `DocuArchiCore` retains the coordinator,
  technical documentation, and focal test responsibilities. `DocuArchiCore.Web` is
  not part of this backend-only cut.
- **Persistence decision amended:** the preview remains read-only, but its
  `TransitionKind` needs an authoritative existing field or an approved, versioned
  mapping source. No implementation may assume that no mapping/persistence work is
  necessary before this source is identified. If no source is approved, the change
  remains blocked at preview classification rather than compiling a default mapping.
- **Documentation route:** `Docs/Workflow/Terminar/Core/SCRUM-000-terminar-tarea-workflow/`.
- **Workspace safety:** existing satellite primary checkouts contain work for another
  ticket. Any implementation must use isolated `SCRUM-375` worktrees and must not
  modify, reset, or clean those primary checkouts.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-375-contratos-preview-terminar-tarea.

## PR Composition Strategy

Strategy: docs_only

Topology template: none (coordinación documental)

Allowed topology templates:
- none
- dto-service-api-core

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: not_required

Full reconstruct policy: not_required

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | DocuArchiCore | documentation | docs_only | none | OpenSpec validation; no PR |
## Final scope correction: reuse functional policy; no parallel classification table

The legacy connector tables `actividades_disponibles_envio` (Ruta) and
`wf_registro_conectores_actividades_envio_flujo_trabajo` (Flujo) store technical
connectors, source/destination activities and requirements. They do not determine
the functional operation (`Normal`, `Automatico`, `Final` or `Reasignacion`). The
functional policy already exists in legacy Radicacion/Workflow behavior and must be
reproduced through an equivalent backend use case, not duplicated in a new
`wf_transicion_clasificacion` table for this change.

SCRUM-375 receives an explicit operation/capability request and validates it against
the active task, trusted Radicacion policy and matching Ruta/Flujo connector.
Specialized resolvers perform operation-specific queries. The
`wf_transicion_clasificacion` table and SQL seed are outside this change's
implementation scope. `Final` remains future; execution commands and writes remain
out of scope.

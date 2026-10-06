## Context

- Jira issue key: SCRUM-390
- Jira summary: IMPLEMENTACION-PREVIEW
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-390

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

Prompt 10 — Implementación ejecutable del preview de transiciones Workflow Ticket objetivo: nuevo ticket de implementación posterior al SCRUM-375 documental. Resultado esperado: implementar el primer corte técnico real de sólo lectura. No reutilizar: el OpenSpec archivado de SCRUM-375 como si hubiese creado código. ROL ESPERADO Actúa como desarrollador backend senior .NET 10. Implementa el endpoint de preview de Workflow en los repositorios satélite y en el host actual. Trabaja de forma autónoma: primero inspecciona convenciones, tipos de sesión/claims, AppResponses<T> , catálogo de errores, Dapper y DI existentes; usa el equivalente más cercano cuando cambie un nombre físico. No abras preguntas para decisiones ya cerradas en este documento. Si falta una regla, clasificación o fuente funcional necesaria, no la inventes: retorna el error seguro indicado. Detén el trabajo únicamente si falta acceso a un repositorio satélite o no es posible compilar, y entrega la evidencia concreta del bloqueo. CONTEXTO SCRUM-375 fue archivado como cambio documental y no creó una API ejecutable. Este ticket materializa el primer corte técnico de preview sobre el host y los repositorios satélite existentes. Es una API crítica de Workflow: debe preservar confidencialidad, autorización y ausencia absoluta de efectos de escritura. Objetivo y límite estricto Implementar: GET /api/workflow/tareas/{idTarea}/transiciones El resultado es AppResponses<WorkflowTransitionPreview> y sólo realiza lecturas. No crea tareas, no termina estados, no actualiza Radicación, no escribe auditoría, idempotencia u outbox, no ejecuta scripts, no envía correo ni usa el endpoint WebForms legacy. El navegador aporta exclusivamente idTarea en la ruta. Usuario Workflow, grupo, alias lógico, permisos, ruta efectiva, actividad, destino y requisitos se resuelven en backend desde claims normalizados y datos de servidor. No recibirlos por query string, body, header funcional o valores de UI. RESTRICCIONES CRITICAS No SQL, no acceso directo a repositories desde controller; delegar a service/use case. Usar [ApiController] , [Authorize] , AppResponses<T> , Swagger/OpenAPI y CancellationToken de controller hasta repositorio. Aplicar ErrorCatalog , ErrorDescriptor , ErrorResponseFactory y Sanitizacion . No ex.Message crudo hacia frontend: responder sólo Code , UserMessage y requestId seguros; no exponer stack trace, SQL, rutas, secretos o infraestructura. No ex.Message crudo hacia frontend; usar mensaje sanitizado y UserMessage. Logs estructurados por fase/stage incluyen sólo datos autorizados: requestId , usuarioId , durationMs , errorCode y metaStatus . No registrar tokens , passwords , connection strings , contenido documental ni SQL sensible . No introducir Entity Framework, WebForms, Session , HttpContext.Current , DataSet , SQL concatenado, compilación dinámica o dependencias ejecutables legacy. No crear transacciones de escritura, llamadas externas, correo, auditoría, outbox ni eventos desde este corte de preview. Evidencia legacy obligatoria — sólo lectura Consultar D:\\imagenesda\\DocuachiNet\\DocuArchiNet\\ antes de escribir código. Estas referencias describen qué conservar, no código que pueda portarse: Evidencia Comportamiento que debe preservarse en .NET 10 Infrastructure/Repositories/Workflow/MySqlWorkflowPreviewRepositories.vb , MySqlTareaWorkflowRepository.ObtenerTarea La tarea pertenece al usuario Workflow efectivo y está activa sólo con FECHA_SELECCION IS NOT NULL , FECHA_FIN IS NULL y ESTADO_TAREA = 0 . La ruta/actividad se obtienen del estado activo, no del tipo documental. Mismo archivo, lectura de FLUJO_TRABAJO_WF FLUJO_TRABAJO_WF > 0 identifica procedencia técnica Flujo; 0 identifica Ruta. Esto es ConnectorSource , nunca TransitionKind . Mismo archivo, MySqlTransicionRutaRepository.ObtenerDestinos Ruta filtra por grupo origen efectivo, actividad origen, ruta efectiva y destino de la misma ruta; consulta actividades_disponibles_envio . Mismo archivo, MySqlTransicionFlujoRepository.ObtenerDestinos Flujo filtra por flujo, actividad de flujo fuente y usuario Workflow fuente cuando el conector lo restringe; consulta wf_registro_conectores_actividades_envio_flujo_trabajo . workflow/Class_actividades_disponibles_envio.vb Ruta aporta flags técnicos de autorización, firma de autorización, copia de estructura, expediente, firma digital, balanceo y notificación. workflow/Class_wf_registro_conectores_actividades_envio_flujo_trabajo.vb Flujo aporta los flags anteriores y Estado_copia_estructura_total ; su usuario fuente/destino pertenece a la configuración técnica. Services/Workflow/Terminar/ServicioTransicionTarea.vb , Previsualizar Es antecedente de lectura, pero su respuesta TipoDecision = RUTA/FLUJO y su error por lista vacía no son el contrato nuevo. webservice/WebServiceWorkflowModern.asmx.vb , PreviewEnviarTarea Es evidencia de un preview paralelo, pero está prohibido portar WebMethod , EnableSession , WorkflowPreviewSessionContextGate , cadenas de conexión o Session . No portar clases VB, DataSet , SQL concatenado, tablas dinámicas sin allowlist, WebForms, HttpContext.Current , Session , scripts o conexiones del legacy. Decisiones cerradas ConnectorSource sólo puede ser Ruta o Flujo ; describe procedencia técnica. El preview no infiere Normal , Final , Automatico ni Reasignacion desde ConnectorSource , nombre, checkbox o ausencia de destino. wf_transicion_clasificacion y su script SQL no se crean ni se consumen en este ticket. Final , AutoTerminar ejecutable y Reasignación no se anuncian como ejecutables. Prioridad_Actividad y ESTADO_PRIORIDAD no se exponen: no tienen equivalencia confirmada entre Ruta y Flujo. No existe evidencia de un flag genérico de anexo obligatorio. No devolver anexoObligatorio = true ni false por inferencia. Sin conectores autorizados, devolver 200 y colección vacía. Si existe un conector/capacidad/regla necesaria sin fuente funcional aprobada, devolver 409 WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE ; no ocultarlo como lista vacía. El tokenVersion es opaco. Puede derivarse de versión/estado persistido, pero no puede ser el id_Estado crudo ni contener alias, conexión o datos técnicos. Contrato HTTP El controller debe llevar [ApiController] , [Authorize] , CancellationToken y ProducesResponseType para 200 , 400 , 401 , 403 , 404 , 409 y 500 . Contrato de éxito mínimo: {
  "success": true,
  "data": {
    "idTarea": 123,
    "estadoTarea": "Activa",
    "tokenVersion": "opaque-value",
    "rutaEfectiva": {
      "idRuta": 10,
      "idActividadActual": 25,
      "nombreActividadActual": "Revisar"
    },
    "transiciones": [
      {
        "idConector": 7,
        "connectorSource": "Ruta",
        "nombre": "Enviar a gestión",
        "destino": { "nombreActividad": "Gestión" },
        "permitida": true,
        "requisitos": []
      }
    ]
  },
  "message": null,
  "requestId": "..."
} requisitos sólo contiene reglas con fuente comprobada y una procedencia segura para el consumidor; no publicar nombres de tablas, SQL, alias, usuario/grupo de destino, secretos o configuración administrativa. No introducir tipo , TransitionKind , prioridad ni anexoObligatorio en este corte. Errores obligatorios, todos con Code , UserMessage sanitizado y requestId : Código HTTP Condición WORKFLOW_TASK_ID_INVALID 400 idTarea no es positivo. WORKFLOW_TASK_ACCESS_DENIED 403 La tarea existe pero el usuario autenticado no puede verla. WORKFLOW_TASK_NOT_FOUND_OR_INACTIVE 404 No existe, no está seleccionada, está finalizada o no está activa para el contexto. WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE 409 Falta procedencia aprobada de una capacidad o regla necesaria. WORKFLOW_PREVIEW_UNEXPECTED_ERROR 500 Fallo inesperado sin filtrar infraestructura. Implementación por repositorio Implementar en los cinco repositorios que ya referencia DocuArchiCore.csproj : La plantilla física canónica es DocuArchi.Api/Controllers/<Dominio>/<Componente>/ , MiApp.DTOs/DTOs/<Dominio>/<Componente>/ , MiApp.Models/Models/<Dominio>/<Componente>/ , MiApp.Services/Service/<Dominio>/<Componente>/ y MiApp.Repository/Repositorio/<Dominio>/<Componente>/ . Para este ticket, <Dominio>/<Componente> se materializa como Workflow/Terminar . El host físico actual se denomina DocuArchiCore ; si su carpeta de controllers difiere del nombre canónico, documentar el mapeo sin crear una segunda API. Repositorio Responsabilidad DocuArchiCore Controller bajo Controllers/Workflow/Terminar/ , extensión Infrastructure/DependencyInjection/WorkflowTerminarServiceCollectionExtensions.cs y sólo la llamada AddWorkflowTerminar(...) desde Program.cs . MiApp.DTOs DTOs HTTP de WorkflowTransitionPreview , ruta efectiva, conector y requisitos seguros. MiApp.Models Modelos de lectura internos, contexto de tarea activa y contratos de repositorio/servicio. MiApp.Services Caso de uso ConsultarTransicionesDisponibles : valida entrada, obtiene contexto confiable, autoriza, resuelve tarea/ruta/conectores y mapea la respuesta. MiApp.Repository Repositorios Dapper de sólo lectura, con parámetros para todos los valores y allowlist para cualquier identificador de metadato confiable. El controller no contiene SQL, reglas de negocio ni acceso directo a repositorios. El servicio no recibe HttpContext ni valores técnicos no confiables. Los repositorios no crean transacciones de escritura ni llaman servicios externos. Usar DapperCrudEngine y QueryOptions donde sean CRUD convencional; para las lecturas compuestas de preview usar Dapper parametrizado en repositorios especializados y documentar el motivo. La DI usa una extensión modular bajo la plantilla DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs . Para este módulo, crear el equivalente físico WorkflowTerminarServiceCollectionExtensions.cs con AddWorkflowTerminar . En Program.cs sólo se permite la llamada de alto nivel builder.Services.Add<Modulo>(builder.Configuration) —materializada como builder.Services.AddWorkflowTerminar(builder.Configuration) — y se prohíben registros AddScoped , AddTransient o AddSingleton directos en ese archivo. Interfaces mínimas — ajustar el nombre al estándar existente si ya hay equivalente: IConsultarTransicionesDisponiblesService
IWorkflowTaskPreviewRepository
IWorkflowConnectorPreviewRepository
IWorkflowPreviewAuthorizationService Algoritmo obligatorio validar idTarea positivo
  -> obtener usuario, grupo y alias desde claims/contexto confiable
  -> resolver estado activo de la tarea con filtros persistidos
  -> 404 si no está activa; 403 si existe pero no es visible/autorizada
  -> resolver ruta y actividad efectivas de esa tarea
  -> determinar ConnectorSource por FLUJO_TRABAJO_WF
  -> consultar conectores Ruta o Flujo con los filtros legacy comprobados
  -> mapear sólo destino seguro y requisitos con fuente comprobada
  -> bloquear 409 si una capacidad/regla necesaria no es resoluble
  -> emitir tokenVersion opaco y AppResponses<WorkflowTransitionPreview> La autorización no se limita al idTarea : debe mantener el propietario/usuario Workflow de la tarea activa y, al resolver conectores, los filtros de grupo para Ruta y usuario fuente para Flujo. No inventar filtros de rol/asignación si no existe su fuente en la solución; documentar la fuente efectivamente usada. PRUEBAS OBLIGATORIAS Y EVIDENCIA DE CIERRE Agregar pruebas unitarias, de repositorio/servicio, DI y controller para: 400 por identificador inválido. 404 por tarea cerrada/no seleccionada y ruta efectiva distinta de la documental. 403 sin propietario/autorización, sin filtrar conectores. Conector Ruta con grupo/actividad/ruta efectivos. Conector Flujo con actividad fuente y restricción de usuario fuente. Lista vacía autorizada como 200 . 409 por requisito/capacidad sin fuente aprobada. Token opaco, sin prioridad ni anexo inferido. SQL parametrizado frente a entrada maliciosa, propagación de CancellationToken y ausencia comprobada de escrituras, eventos, correo y outbox. Ejecutar dotnet build de los proyectos afectados y dotnet test unitario y focal. Antes de crear o automatizar una prueba de interfaz, ejecutar Tools/e2e-agent con e2e:inventory y registrar la evidencia de exploración E2E, o documentar una justificación formal si no aplica. DOCUMENTACION TECNICA Ubicar documentación existente de Workflow/Terminar y actualizarla. Si no se encuentra la ruta canónica, solicitarla al usuario antes de crear documentación paralela. Documentar en: Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/ Para este ticket, materializarla como Docs/Workflow/Terminar/Core/SCRUM-000-terminar-tarea-workflow/ e incluir o actualizar: 01-Resumen.md
02-Cambios-Tecnicos.md
03-Funciones.md
04-Contratos.md
05-Pruebas.md
06-Observabilidad.md
09-Riesgos-Y-Compatibilidad.md
05-Contratos-Api.md
06-Documento-Tecnico-Frontend.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md Los diagramas usan Mermaid o una representación renderizable. 03-Funciones.md documenta funciones, parámetros, retorno y errores; 05-Contratos-Api.md documenta request, response, Swagger/OpenAPI, códigos HTTP y compatibilidad; 06-Observabilidad.md documenta fase/stage, logs, métricas, sanitización y correlación. CRITERIOS DE ACEPTACION El endpoint autenticado devuelve el preview de sólo lectura con tarea/ruta efectivas, ConnectorSource , destinos seguros y requisitos comprobados. La autorización, filtros de Ruta/Flujo, colección vacía, 400/403/404/409/500 y el token opaco están cubiertos por pruebas. No se infiere TransitionKind , prioridad o anexo; no se modifican datos ni se ejecutan efectos externos. Controller, DTOs, modelos, services, repositories, DI, Swagger/OpenAPI, documentos y diagramas quedan en las rutas canónicas o con mapeo físico documentado. dotnet build , pruebas unitarias/focales, revisión E2E aplicable y evidencia de sanitización/observabilidad se reportan con resultados reales. ENTREGABLE FINAL Entregar lista de archivos por repositorio, contrato HTTP y catálogo de errores, mapeo legacy → consultas/modelos nuevos, resultados de build/pruebas/E2E, enlaces a documentación y diagramas, y riesgos o limitaciones reproducibles. No incluir código de terminación, Reasignación, Final o Radicación en el resultado.

## Decisions

### D-01: Host y frontera HTTP

El endpoint se implementa en el host fisico `DocuArchiCore`, bajo `Controllers/Workflow/Terminar/`, porque es el host nombrado expresamente por SCRUM-390. `DocuArchi.Api` queda como `traceability_only`; no se crea una segunda API. El endpoint depende del principal autenticado que entregue el entorno del host y no introduce un esquema de autenticacion paralelo.

### D-02: Entrada y contexto de identidad

La accion recibe unicamente `idTarea` y `CancellationToken`. `IWorkflowPreviewAuthorizationService` obtiene el identificador de gestion y los alias desde `ICurrentUserService`; `IWorkflowPreviewIdentityRepository` resuelve usuario y grupo Workflow desde `usuario_workflow`. Ningun dato tecnico se enlaza desde HTTP.

### D-03: Estado activo y autorizacion

`IWorkflowTaskPreviewRepository` obtiene como maximo dos estados con los tres predicados legacy de actividad. El caso de uso exige exactamente uno y compara su propietario Workflow efectivo con la identidad autenticada antes de consultar conectores.

### D-04: Fuente tecnica del conector

El repository resuelve el nombre de ruta desde configuracion persistida, valida el identificador con allowlist y lee `FLUJO_TRABAJO_WF` de `DAT_ADIC_TAR{Ruta}`. Cero selecciona Ruta; un valor positivo selecciona Flujo. Ausencia, duplicidad o contradiccion bloquea con configuracion incompleta.

### D-05: Lecturas Ruta y Flujo

Las consultas compuestas usan `DapperCrudEngine` con `QueryOptions`, valores parametrizados y nombres de tabla derivados solo de metadatos allowlisted. Ruta filtra grupo, actividad y ruta efectivos; Flujo filtra flujo, actividad fuente y restriccion de usuario fuente. No existe SQL en controller o service.

### D-06: Contrato publico

Los DTOs viven en `MiApp.DTOs/DTOs/Workflow/Terminar/`. El contrato no publica prioridad, `TransitionKind`, anexo inferido, alias, tablas ni identidades tecnicas de destino. Los requisitos se proyectan solo desde flags legacy comprobados y usan procedencia publica `ConfiguracionWorkflow`.

### D-07: Token opaco

El caso de uso calcula `tokenVersion` como huella SHA-256 de identificadores persistidos normalizados. El valor es estable para el mismo estado, no contiene alias y no equivale al `id_Estado` crudo. Este ticket no implementa su consumo por un comando de escritura.

### D-08: Errores y observabilidad

Un resultado tipado separa exito, validacion, acceso, ausencia, configuracion e infraestructura. `WorkflowPreviewErrorCatalog` y `WorkflowPreviewErrorResponseFactory` generan `AppResponses<T>` sanitizado. Los logs estructurados registran solo `stage`, `requestId`, `usuarioId`, `idTarea`, `durationMs`, `errorCode` y `metaStatus`.

### D-09: Solo lectura

El corte no reutiliza el caso de uso de terminacion ni repositorios de escritura. No abre UoW, no llama correo, eventos, auditoria, outbox, scripts, Radicacion ni WebForms. La ausencia de verbos de escritura se valida en pruebas estructurales.

### D-10: Composicion

Toda DI nueva se registra scoped en `Infrastructure/DependencyInjection/WorkflowTerminarServiceCollectionExtensions.cs`; `Program.cs` recibe una sola llamada `AddWorkflowTerminar(builder.Configuration)`.

### D-11: Pruebas

Las pruebas viven en `tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/` y cubren repositorios mediante el engine abstraido, servicio, factory, controller, contrato y DI. El inventario oficial `Tools/e2e-agent` decide el escenario live aplicable y su evidencia se registra sin convertir bloqueos en exito.

### D-12: Documentacion

Se actualiza la documentacion existente de `Docs/Architecture/Workflow/Terminar/` mediante enlaces y se crea la evidencia formal en `Docs/Workflow/Terminar/Core/SCRUM-390-preview-transiciones-workflow/`, con los nueve documentos y cuatro diagramas requeridos.

### D-13: Secuencia multi-repo

Models y DTOs se publican primero; Repository depende de Models; Services depende de Models, Repository y DTOs; Core integra todo y ejecuta `full_reconstruct`. Cada satelite conserva compatibilidad compilable durante la secuencia.

### D-14: Riesgo de autenticacion del host

SCRUM-390 no autoriza crear un proveedor JWT nuevo. `[Authorize]` y `ICurrentUserService` consumen el principal del host. La configuracion concreta que lo establece en despliegue se documenta como precondicion y riesgo verificable.

## Approach

- Reutilizar modelos y convenciones `Workflow/Terminar` existentes sin invocar el flujo de escritura.
- Implementar de abajo hacia arriba: modelos/DTOs, persistencia parametrizada, autorizacion/caso de uso, controller/DI.
- Probar cada frontera y documentar firmas y consultas reales antes de publicar.
- Validar con OpenSpec estricto, revision arquitectonica, inventario E2E y reconstruccion final multi-repo.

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

Final integration PR: https://github.com/miguelurueta/DocuArchiCore/pull/651

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Models | implementation | repo_build | none | build and focal model contract tests pass |
| 2 | MiApp.DTOs | implementation | repo_build | none | build and JSON contract tests pass |
| 3 | MiApp.Repository | implementation | repo_build | MiApp.Models | build and repository tests pass |
| 4 | MiApp.Services | implementation | repo_build | MiApp.Models, MiApp.DTOs, MiApp.Repository | build and service/error tests pass |
| 5 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Models, MiApp.DTOs, MiApp.Repository, MiApp.Services | immutable manifest, full reconstruction, tests, docs and E2E evidence pass |

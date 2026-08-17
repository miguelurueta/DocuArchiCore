## Context

- Jira issue key: SCRUM-374
- Jira summary: POLITICA-TERMINACION-RADICADO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-374

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

Prompt 00 — Política de terminación de Radicación por tipo de trámite CONTEXTO La pantalla legacy del Radicador no ofrece siempre la misma acción. Determina la interfaz de salida desde la configuración del tipo de trámite y, sólo para el modo Workflow/Ruta, desde el indicador de respuesta obligatoria asociado a la plantilla y al tipo de trámite. La evidencia obligatoria está en el repositorio legacy, que se consulta sólo en lectura: D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\ D:\\imagenesda\\GestorDocumental\\Desarrollo\\old\\oldanterior\\GestionDocumental-Docuarchi.net\\radicador\\Class_tipo_doc_entrante.vb , función Solicita_tipo_modulo_soporte_documental_envio : obtiene util_tipo_modulo_envio de tipo_doc_entrante . D:\\imagenesda\\GestorDocumental\\Desarrollo\\old\\oldanterior\\GestionDocumental-Docuarchi.net\\radicador\\Class_tipo_doc_entrante.vb , función Retorna_tipo_respuesta_tramite_radicado : obtiene requiere_respuesta por plantilla y descripción de trámite. D:\\imagenesda\\GestorDocumental\\Desarrollo\\old\\oldanterior\\GestionDocumental-Docuarchi.net\\radicador\\Class_estados_modulo_radicacion.vb , función Asignar_radicado : decide qué panel mostrar. D:\\imagenesda\\GestorDocumental\\Desarrollo\\old\\oldanterior\\GestionDocumental-Docuarchi.net\\radicador\\WebFormRadicacionEntrante.aspx.vb : muestra que la acción llamada AutoTerminar resuelve un destino, solicita confirmación y después termina una tarea Workflow; la acción Terminar radicado sólo actualiza el estado del registro de Radicación. El nombre legacy "AutoTerminar" es impreciso. No describe una transición automática sin intervención humana ni una nueva clase de conector: el usuario inicia la acción, el servidor resuelve el destino y el usuario confirma antes de completar la tarea. Tampoco se debe confundir "Terminar radicado" con "Terminar tarea Workflow". ROL ESPERADO Actúa como arquitecto y desarrollador backend senior .NET 10. Implementa el caso de uso de sólo lectura que resuelve la política de terminación de un registro de Radicación para el usuario autenticado. Inspecciona primero las convenciones y los modelos reales de la solución; no copies clases, SQL, WebForms ni sesiones del legado. Este prompt es un adaptador de Radicación que consume, cuando corresponde, el módulo reusable Workflow/Terminar. No incorpora dependencias de Radicación dentro del núcleo reusable de Workflow. OBJETIVO Exponer una política declarativa y segura para que el frontend de Radicación represente únicamente la opción que el servidor autoriza: Condición efectiva Modo declarado Acción de interfaz Propietario de la escritura posterior "util_tipo_modulo_envio = 2" y "requiere_respuesta = 1" "WorkflowManagedDestination" "Enviar a gestión", con confirmación Workflow/Terminar; destino resuelto nuevamente en servidor. "util_tipo_modulo_envio = 2" y "requiere_respuesta != 1" "WorkflowConnectorSelection" "Enviar a flujo", con lista de conectores Workflow/Terminar; el usuario selecciona un conector permitido. "util_tipo_modulo_envio = 3" "CloseRadication" "Terminar radicado", con confirmación si la política funcional lo exige Caso de uso separado de Radicación; no usar el endpoint de terminar tarea Workflow. El frontend no consulta "tipo_doc_entrante", no recibe esos campos crudos, no evalúa la matriz anterior y no inventa destinos ni conectores. Sólo consume el modo, etiqueta, requisitos de confirmación y referencias seguras retornadas por el backend. ALCANCE FUNCIONAL Implementar "ConsultarPoliticaTerminacionRadicacion": Recibir "idEstadoRadicado" y obtener el usuario/tenant/alias desde el contexto autenticado confiable. Este valor identifica "ra_rad_estados_modulo_radicacion.id_estado_radicado", que es el registro de estado del Radicador legacy. Consultar el registro de estado y verificar existencia, pertenencia, visibilidad y estado seleccionable antes de resolver cualquier otra configuración. Resolver desde datos de servidor: tipo de trámite efectivo; plantilla de radicación efectiva; "util_tipo_modulo_envio"; "requiere_respuesta" cuando el módulo sea Workflow/Ruta; tarea, instancia, ruta o flujo efectivos cuando el modo requiera Workflow. Normalizar la configuración en "RadicationCompletionPolicy", sin exponer nombres de tablas, SQL, alias físicos, flags internos ni configuración administrativa. Para "WorkflowConnectorSelection", devolver una referencia segura al preview del Prompt 01 y no duplicar en este endpoint la resolución de conectores del Prompt 02. Para "WorkflowManagedDestination", resolver en servidor el destino candidato mediante una política tipada. Devolver sólo una descripción segura para confirmación y un token de preview opaco, de corta vida o versionado según las convenciones existentes. El token no sustituye autorización, concurrencia ni validación: el comando posterior recalcula todo. Para "CloseRadication", devolver una acción declarativa de Radicación. Este prompt no cierra el registro ni reutiliza la terminación de tarea Workflow. Rechazar configuración ausente, contradictoria o no autorizada con errores funcionales sanitizados y sin inferir una opción por defecto. Fuera de alcance: completar, crear o cerrar tareas Workflow; cerrar el registro de Radicación; actualizar estado DA; ejecutar "Auto_terminar_flujo_documental", scripts legacy, eventos, correo u outbox; delegar la decisión en React; exponer "util_tipo_modulo_envio", "requiere_respuesta", destinos técnicos, actividad, grupo, usuario interno, ruta, alias, SQL o detalles de infraestructura. CONTRATO HTTP Y OPENAPI Implementar y documentar el endpoint autenticado: GET /api/radicacion/estados/{idEstadoRadicado}/politica-terminacion El controller usa "[ApiController]", "[Authorize]", "CancellationToken", "ProducesResponseType" y retorna siempre "AppResponses<RadicationCompletionPolicy>". El contrato mínimo es: RadicationCompletionPolicy
{
  policyVersion: string,
  mode: "WorkflowManagedDestination"
      | "WorkflowConnectorSelection"
      | "CloseRadication",
  action: {
    key: "send-to-management"
       | "select-workflow-transition"
       | "close-radication",
    label: string,
    requiresConfirmation: boolean,
    confirmationMessage?: string
  },
  workflow?: {
    taskId: string,
    transitionsPreviewUri?: string,
    managedDestinationPreview?: {
      destinationLabel?: string,
      previewToken: string
    }
  },
  nextAction: {
    operation: "CompleteWorkflowTask"
             | "CloseRadication",
    commandUri: string
  }
} Reglas contractuales: "mode" y "action.key" son enumeraciones estables, documentadas en OpenAPI y consumibles por el frontend; la etiqueta puede localizarse o servirse como clave de recursos según la convención vigente. Para "WorkflowConnectorSelection", "transitionsPreviewUri" apunta al endpoint del Prompt 01. El frontend obtiene allí los conectores y los presenta con "AppTable"; no recibe una lista fija de botones. Para "WorkflowManagedDestination", "commandUri" debe conservar el comando canónico de terminación del Prompt 03. El cliente no envía usuario destino, actividad, ruta, grupo o alias. Si el contrato existente requiere "idConector", el backend debe producir un selector opaco, vinculado a la política y revalidado por el servidor; no crear una ruta pública paralela ni aceptar un destino enviado por cliente. Para "CloseRadication", "commandUri" pertenece a un caso de uso de Radicación separado. Mientras ese comando no exista y esté autorizado, el backend puede devolver la política como lectura, pero no debe ofrecer una URI ejecutable ficticia. Un "previewToken" vencido, alterado o inconsistente se rechaza; nunca se usa como autorización definitiva ni como reemplazo de "tokenVersion" e "Idempotency-Key" del comando Workflow. Documentar respuestas "200", "400", "401", "403", "404", "409" y "500" cuando apliquen. INTEGRACIÓN CON LOS PROMPTS POSTERIORES Este Prompt 00 se ejecuta antes del Prompt 01 para el consumidor Radicación. El Prompt 01 continúa resolviendo transiciones desde la tarea activa y su ruta efectiva. No debe inferir una ruta por tipo documental. El Prompt 02 conserva la resolución dinámica de conectores por Ruta/Flujo. Sólo se invoca cuando la política sea "WorkflowConnectorSelection". El Prompt 03 debe aceptar "WorkflowManagedDestination" como una terminación "Normal" cuyo destino se resuelve en backend. No debe clasificarla como "TransitionKind.Automatico" ni permitir que el cliente elija el destino. "CloseRadication" no se implementa en Workflow/Terminar. Requiere un prompt/caso de uso propio de Radicación que defina autorización, confirmación, auditoría, concurrencia e idempotencia de cierre. RUTAS CANÓNICAS DEL MULTI-REPO Ubicar este adaptador en el dominio Radicación, sin añadir referencias desde los modelos o servicios genéricos de Workflow hacia Radicación: Controller: "DocuArchi.Api/Controllers/Radicacion/Terminar/". DTOs HTTP: "MiApp.DTOs/DTOs/Radicacion/Terminar/". Modelos de lectura/política: "MiApp.Models/Models/Radicacion/Terminar/". Caso de uso/servicio: "MiApp.Services/Service/Radicacion/Terminar/". Repositorios de lectura: "MiApp.Repository/Repositorio/Radicacion/Terminar/". Adaptador de consumo Workflow, si se requiere: en la capa de servicio de Radicación mediante una interfaz del módulo Workflow/Terminar; no referenciar repositorios de Workflow desde el controller. Registro DI: "DocuArchi.Api/Infrastructure/DependencyInjection/RadicacionTerminarServiceCollectionExtensions.cs". Pruebas focales: en el proyecto de pruebas existente, bajo "Radicacion/Terminar/". Si la solución tiene nombres físicos distintos, conservar la misma separación de dominios y justificar el mapeo en la documentación técnica. RESTRICCIONES CRÍTICAS Usar .NET 10, C#, "async/await" y propagar "CancellationToken" desde controller hasta repositorios. Toda consulta es parametrizada. Prohibidos SQL concatenado, "DataTable", "dynamic", WebForms, "Page", "Session", "HttpContext.Current", "ConfigurationManager", clases legacy y estado de sesión como fuente de autorización. El controller no contiene SQL ni reglas de negocio y no accede directamente a repositorios. No confiar en identificadores, tipo de trámite, plantilla, destino, actividad, usuario Workflow, alias, modo, token o flags que lleguen desde el navegador. La política es de sólo lectura: no modifica WF, DA, auditoría, idempotencia, outbox, notificaciones ni configuraciones. "WorkflowManagedDestination" no equivale a "TransitionKind.Automatico"; requiere una acción explícita del usuario y confirmación cuando la política lo indique. "CloseRadication" no equivale a "TransitionKind.Final"; su semántica y escritura pertenecen a Radicación. Ante un modo no reconocido o combinación contradictoria, fallar cerrado. No degradar a "Enviar a flujo", "Enviar a gestión" o "Terminar radicado". Aplicar "ErrorCatalog", "ErrorDescriptor", "ErrorResponseFactory" y "Sanitizacion". Nunca devolver "ex.Message", SQL, stack trace, rutas físicas, secretos o datos no autorizados. ERRORES FUNCIONALES MÍNIMOS Definir códigos estables, con "UserMessage" y "requestId" seguros: "RADICACION_COMPLETION_POLICY_NOT_CONFIGURED". "RADICACION_COMPLETION_POLICY_CONFLICT". "RADICACION_RECORD_NOT_FOUND_OR_NOT_AVAILABLE". "RADICACION_COMPLETION_ACCESS_DENIED". "WORKFLOW_TASK_NOT_ACTIVE". "WORKFLOW_MANAGED_DESTINATION_UNAVAILABLE". "WORKFLOW_COMPLETION_PREVIEW_TOKEN_INVALID". No revelar si existe un registro, tarea, destino o configuración a quien no posee visibilidad autorizada. PRUEBAS OBLIGATORIAS Agregar pruebas unitarias y focales de integración según las convenciones existentes. Cubrir como mínimo: Modo "WorkflowManagedDestination" para "util_tipo_modulo_envio = 2" y "requiere_respuesta = 1": respuesta declarativa, confirmación y ninguna escritura. Modo "WorkflowConnectorSelection" para "util_tipo_modulo_envio = 2" y "requiere_respuesta != 1": referencia al preview Workflow y ninguna lista fija de conectores en la política. Modo "CloseRadication" para "util_tipo_modulo_envio = 3": no expone ni invoca el comando Workflow. Registro no disponible, usuario no autorizado, tarea ausente/inactiva y configuración no encontrada: error sanitizado sin filtrar información. Configuración contradictoria, valores no soportados o plantilla/tipo incompatibles: fallo cerrado. El cliente no puede alterar el modo con parámetros, body, query string, tipo de trámite, plantilla, destino o alias. Token de preview alterado/vencido y cambio de configuración entre preview y comando: el comando posterior debe revalidar y rechazar o devolver conflicto controlado. Ausencia de escritura en WF, DA, auditoría, idempotencia, outbox y notificaciones durante la consulta. Contrato OpenAPI, enumeraciones, "AppResponses<T>", "requestId" y ausencia de datos internos/secretos en respuestas y logs. Ejecutar "dotnet build" y "dotnet test" sobre los proyectos afectados. Reportar comandos reales, resultados, número de pruebas y limitaciones reproducibles. CRITERIOS DE ACEPTACIÓN El frontend recibe una sola política autorizada y no replica la condición legacy. El modo de envío a gestión se diferencia de un conector automático y de un cierre de Radicación. La selección manual de conectores sigue siendo dinámica y se delega al preview del módulo Workflow/Terminar. La terminación directa del registro queda separada del cierre de una tarea Workflow. La política se resuelve desde configuración y contexto confiables, sin sesiones ni componentes legacy. Errores, autorización, OpenAPI, pruebas y observabilidad respetan las convenciones existentes y no exponen información sensible.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-374-politica-terminacion-radicado.

## PR Composition Strategy

Strategy: pending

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

Final integration PR: pending

Full reconstruct policy: pending

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | pending | pending | pending | pending | pending |
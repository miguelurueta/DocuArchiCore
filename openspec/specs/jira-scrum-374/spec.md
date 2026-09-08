# jira-scrum-374 Specification

## Purpose

Define the server-resolved, authorized, read-only termination policy for Radicación, while keeping workflow-dependent capabilities disabled until their required dependencies are available.

## Requirements

### Requirement: RQ-01 — Política autenticada y de sólo lectura

El sistema MUST exponer `GET /api/radicacion/estados/{idEstadoRadicado}/politica-terminacion` con `[ApiController]`, `[Authorize]`, `CancellationToken`, OpenAPI y `AppResponses<RadicationCompletionPolicy>`.

El endpoint MUST obtener `defaulalias`, `usuarioid` y el identificador de correlación únicamente del contexto autenticado. No MUST modificar datos de Workflow, Radicación, auditoría, idempotencia, outbox ni notificaciones.

#### Scenario: Consulta autorizada

- **WHEN** el usuario autenticado consulta un estado de Radicación visible y seleccionable
- **THEN** el sistema devuelve una única política declarativa y no efectúa escrituras.

#### Scenario: Contexto autenticado inválido

- **WHEN** falta o es inválido un claim requerido
- **THEN** el sistema devuelve un error sanitizado con `Code`, `UserMessage` y `requestId`, sin consultar datos ajenos.

### Requirement: RQ-02 — Resolución segura de la política

El sistema MUST resolver desde datos de servidor el estado de Radicación, la relación del usuario de gestión con el usuario radicador, la plantilla, el tipo de trámite y los campos `util_tipo_modulo_envio` y `requiere_respuesta`.

El sistema MUST seleccionar exactamente uno de estos modos:

| Condición efectiva | Modo | Acción |
|---|---|---|
| `util_tipo_modulo_envio = 2` y `requiere_respuesta = 1` | `WorkflowManagedDestination` | `send-to-management` |
| `util_tipo_modulo_envio = 2` y `requiere_respuesta != 1` | `WorkflowConnectorSelection` | `select-workflow-transition` |
| `util_tipo_modulo_envio = 3` | `CloseRadication` | `close-radication` |

#### Scenario: Configuración válida de conector Workflow

- **WHEN** la configuración efectiva corresponde a Workflow sin respuesta obligatoria
- **THEN** la política referencia de forma segura el preview canónico del Prompt 01, sin devolver una lista de conectores.

#### Scenario: Configuración ausente o contradictoria

- **WHEN** no se puede resolver una combinación autorizada de configuración
- **THEN** el sistema falla cerrado con `RADICACION_COMPLETION_POLICY_NOT_CONFIGURED` o `RADICACION_COMPLETION_POLICY_CONFLICT`.

### Requirement: RQ-03 — Separación con Workflow/Terminar

La política de Radicación MUST usar un puerto de servicio para las capacidades Workflow. No MUST calcular en Radicación usuario destino, grupo, actividad, ruta, alias ni conector técnico.

`WorkflowConnectorSelection` MUST referenciar `GET /api/workflow/tareas/{idTarea}/transiciones` cuando el puerto confirme una tarea activa. `WorkflowManagedDestination` MUST requerir una resolución de destino del backend antes de exponer un preview o comando.

#### Scenario: Tarea no disponible

- **WHEN** el modo requiere Workflow y la tarea no está activa, visible o disponible
- **THEN** el sistema devuelve `WORKFLOW_TASK_NOT_ACTIVE` sin revelar datos de la tarea.

#### Scenario: Destino gestionado no disponible

- **WHEN** el modo requiere destino gestionado y el puerto Workflow no puede resolverlo
- **THEN** el sistema devuelve `WORKFLOW_MANAGED_DESTINATION_UNAVAILABLE`; no inventa destino ni URI.

### Requirement: RQ-04 — Contrato público sanitizado

La respuesta MUST exponer únicamente versión de política, modo, acción localizada o localizable, confirmación, identificadores opacos y referencias seguras. No MUST exponer campos crudos de configuración, alias, SQL, rutas físicas, actividad, grupo, usuario interno, secretos ni detalles de infraestructura.

`CloseRadication` MAY devolver una política de lectura sin URI de ejecución mientras su caso de uso independiente no exista; nunca MUST reutilizar el comando Workflow.

#### Scenario: Cliente intenta alterar la decisión

- **WHEN** el cliente agrega query, body o encabezados con tipo de trámite, plantilla, destino, alias o modo
- **THEN** esos valores no cambian la política resultante.

### Requirement: RQ-05 — Gate de activación y dependencias

La capacidad MUST permanecer deshabilitada por defecto mediante una feature flag evaluada en servidor. El frontend no deberá presentarla a usuarios productivos hasta que se demuestre que los Prompts 01, 02 y 03 están desplegados, integrados y probados.

#### Scenario: Feature deshabilitada

- **WHEN** la feature flag está deshabilitada
- **THEN** el endpoint devuelve un error funcional sanitizado y no consulta ni escribe datos de Workflow o Radicación.

### Requirement: RQ-06 — Trazabilidad, pruebas y documentación

El cambio MUST conservar trazabilidad con Jira `SCRUM-374`, aplicar `openspec/context/OPSXJ_BACKEND_RULES.md`, ejecutar pruebas proporcionales y documentar rutas, contrato, errores, ausencia de escrituras, dependencias, gate de activación y riesgos residuales.

#### Scenario: Revisión del cambio

- **WHEN** un revisor inspecciona el OpenSpec y la documentación técnica
- **THEN** puede identificar repos afectados, funciones, parámetros, retornos, errores, verificaciones y el criterio de activación.

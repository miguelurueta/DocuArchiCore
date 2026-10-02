## Why

La terminación de tareas Workflow debe conservar la transición, auditoría e idempotencia ya implementadas y solicitar las notificaciones de correo sin depender de SMTP, secretos o repositorios legacy. El correo es un efecto posterior: su indisponibilidad no puede revertir una tarea confirmada, pero sí debe quedar visible como una alarma trazable.

La exploración del sistema legacy confirmó el contenido funcional de las notificaciones y la selección de destinatarios, pero también confirmó que el envío era SMTP síncrono, no tenía correlación con el estado creado y que la función especial de actividad final no enviaba correo. SCRUM-380 incorpora la notificación final como comportamiento nuevo y explícito.

## What Changes

- Integrar `CompleteWorkflowTaskService` con `IServiceDespachoCorreo` únicamente después del commit de la transición.
- Resolver desde datos confiables el correo del usuario destino o los correos de los integrantes activos del grupo destino.
- Construir asunto, `HtmlBody` y `TextBody` con radicado, trámite, beneficiario/remitente y contexto de usuario o grupo.
- Relacionar el outbox del servicio de correo con `IdTarea` e `IdEstadoNuevo` mediante entidad de negocio, referencia funcional, correlación e idempotencia.
- Devolver la terminación como exitosa y agregar una alarma cuando el correo no pueda registrarse, sea parcial o quede persistido con publicación incierta.
- Validar operativamente por base el proceso `NOTIFICACION_TAREA_WORKFLOW`, `AZURE_ACS`, `NORMAL` y los remitentes activos de cada empresa.
- Cubrir transición normal, actividad final, destinos individuales y grupales, replay, fallos y E2E reales.
- Entregar la integración inicialmente como capacidad instalada y deshabilitada: el modo apagado no resuelve ni invoca el servicio de correo y conserva `NotRequested`.
- Cerrar la implementación local con el E2E real trasladado a un gate operativo obligatorio de habilitación mientras no exista servicio de correo ni ambiente autorizado.

## Out of Scope

- Crear un worker, dispatcher u outbox de correo dentro de Workflow.
- Esperar el envío físico o la entrega al destinatario desde `TerminarTarea`.
- Acceder desde Workflow a `ra_email_configuracion_empresa`, secretos, SMTP o proveedores.
- Crear una tarea sucesora para representar una actividad final.
- Insertar automáticamente catálogos en bases reales sin autorización operativa.
- Declarar aprobada una E2E real mientras el servicio, el esquema y el ambiente autorizado no estén disponibles.
- Habilitar `EmailDispatch:EnableDispatchService` antes de aprobar el gate operativo documentado.
- Eliminar o reemplazar la infraestructura genérica de eventos Workflow existente.

## Capabilities

### New Capabilities

- `workflow-email-notification`: solicitud poscommit, idempotente y no bloqueante de correo para transiciones normales y finalizaciones Workflow.
- `workflow-email-warning`: resultado estructurado que conserva el éxito de la tarea y comunica fallos o aceptación parcial del correo.
- `workflow-email-operational-preflight`: verificación no destructiva de catálogos y remitentes requeridos por empresa.

### Modified Capabilities

- `workflow-task-termination`: expone el resultado de notificación sin cambiar la atomicidad, auditoría ni semántica de terminación existentes.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-380
- OpenSpec change path: `openspec/changes/scrum-380-notificaciones-desacopladas/`
- Repositorios funcionales: `DocuArchi.Api`, `MiApp.DTOs`, `MiApp.Models`, `MiApp.Repository`, `MiApp.Services`.
- Coordinación, pruebas y documentación: `DocuArchiCore`.
- Sin cambio funcional: `DocuArchiCore.Abstractions`, `DocuArchiCore.Web`.
- Backend rules reference: `openspec/context/OPSXJ_BACKEND_RULES.md`.
- Multi-repo reference: `openspec/context/multi-repo-context.md`.
- Backend architecture review standard: `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`.

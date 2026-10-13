# jira-scrum-417 Specification

## Purpose
TBD - created by archiving change scrum-417-terminar-tarea-activa-enviar-gestion. Update Purpose after archive.
## Requirements
### Requirement: RQ-01 — Trazabilidad y alcance multi-repo

El cambio MUST conservar trazabilidad con SCRUM-417 y limitar cambios funcionales a
`MiApp.Models`, `MiApp.Repository`, `MiApp.Services` y `DocuArchi.Api`. El cambio de Repository
MUST limitarse a hacer materializable por Dapper el resultado read-only existente, sin modificar
SQL, filtros ni semántica de la relación tarea–Radicación.

#### Scenario: Revisión del cambio
- **WHEN** se revisan artefactos y diffs
- **THEN** Jira, repositorios propietarios, dependencias y repositorios sin cambio están explícitos

### Requirement: RQ-02 — Contexto interno confiable

Radicación MUST entregar al gateway tarea, estado radicado, plantilla, tipo documental, usuario de
Gestión, aliases confiables, requestId y modo sin aceptar esos valores como autoridad del frontend.

#### Scenario: Construcción del request interno
- **WHEN** la política resuelve una modalidad Workflow
- **THEN** el contexto proviene de claims, configuración allowlisted y persistencia del servidor

### Requirement: RQ-03 — Identidad Workflow única

El gateway MUST resolver de forma única la relación Gestión–Workflow y fallar cerrado ante ausencia,
ambigüedad o identidad incompleta.

#### Scenario: Relación ambigua
- **WHEN** existen cero o múltiples identidades efectivas
- **THEN** no se entrega ninguna acción Workflow y se retorna un error seguro

### Requirement: RQ-04 — Tarea activa, seleccionada y propia

El gateway MUST verificar que la tarea existe una sola vez, está seleccionada, activa y pertenece al
usuario Workflow efectivo.

#### Scenario: Tarea cerrada o de otro usuario
- **WHEN** la tarea no satisface estado o propiedad
- **THEN** retorna `WORKFLOW_TASK_NOT_ACTIVE` o acceso denegado sin filtrar información interna

### Requirement: RQ-05 — Relación tarea–Radicación

El gateway MUST comprobar una relación única entre la tarea y `IdEstadoRadicado` usando consultas
parametrizadas y aliases confiables.

#### Scenario: Relación ausente o duplicada
- **WHEN** la persistencia no devuelve exactamente una relación coherente
- **THEN** la política falla cerrada y no genera URI, token ni destino

### Requirement: RQ-06 — Preview canónico de conectores

Para `WorkflowConnectorSelection`, el gateway MUST devolver la tarea validada y la URI relativa
`/api/workflow/tareas/{idTarea}/transiciones`, sin materializar ni limitar conectores.

#### Scenario: Selección válida
- **WHEN** modo, identidad, tarea y relación son válidos
- **THEN** se devuelve únicamente `TaskId` y `TransitionsPreviewUri`

### Requirement: RQ-07 — Destino gestionado ejecutable o no disponible

Para `WorkflowManagedDestination`, el gateway MUST delegar en una capacidad compartida de preview y
sólo retornar éxito si el token puede revalidarse durante el POST.

#### Scenario: Capacidad complementaria ausente
- **WHEN** no existe preview/comando gestionado ejecutable
- **THEN** retorna `WORKFLOW_MANAGED_DESTINATION_UNAVAILABLE` sin token ficticio ni degradación

### Requirement: RQ-08 — Sin efectos laterales

La consulta de política MUST ser read-only y MUST NOT escribir en Workflow, Radicación, auditoría,
idempotencia, outbox o notificaciones.

#### Scenario: Consulta exitosa o fallida
- **WHEN** el gateway resuelve cualquier modalidad
- **THEN** no se crea, cierra ni modifica ninguna tarea o radicado

### Requirement: RQ-09 — DI productiva modular

`IWorkflowTerminationPolicyGateway` MUST resolver a la implementación real mediante las extensiones
DI modulares y MUST NOT registrarse específicamente en `Program.cs`.

#### Scenario: Construcción del host
- **WHEN** se resuelve la gráfica de Radicación/Terminar
- **THEN** el gateway real y sus dependencias se construyen sin registros duplicados

### Requirement: RQ-10 — Errores y cancelación

El sistema MUST conservar códigos estables, `AppResponses<T>`, `requestId`, `Code`, `UserMessage`
sanitizado y MUST propagar `OperationCanceledException`.

#### Scenario: Falla inesperada
- **WHEN** una dependencia falla técnicamente
- **THEN** el cliente no recibe `ex.Message`, SQL, aliases, rutas físicas ni secretos

### Requirement: RQ-11 — Modos aislados

Módulo 3 MUST continuar como `CloseRadication` sin invocar el gateway; no MUST existir degradación
automática entre destino gestionado y selección de conectores.

#### Scenario: Módulo 3
- **WHEN** la matriz efectiva produce `CloseRadication`
- **THEN** no se consulta Workflow y el contrato existente permanece sin cambios

### Requirement: RQ-12 — Evidencia verificable

El cambio MUST incluir pruebas del gateway, integración con política, DI y regresión de preview y
terminación manual, además de build por repositorio y reconstrucción completa final.

#### Scenario: Publicación
- **WHEN** se intenta publicar el cambio
- **THEN** la evidencia identifica comandos, resultados, omisiones y bloqueos reproducibles


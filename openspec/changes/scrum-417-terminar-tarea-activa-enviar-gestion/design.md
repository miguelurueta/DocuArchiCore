## Context

SCRUM-417 activa el gateway real consumido por
`GET /api/radicacion/estados/{idEstadoRadicado}/politica-terminacion`. El baseline ya valida
propiedad de Radicación, estado seleccionable, coherencia de plantilla, matriz de modalidad e
identificador positivo de tarea. Sin embargo,
`RadicacionTerminarServiceCollectionExtensions` registra
`UnavailableWorkflowTerminationPolicyGateway`, y las pruebas de política usan un mock.

La inspección as-built también confirma que `WorkflowTerminationPolicyRequest` sólo transporta
tarea, usuario de Gestión, alias Workflow, requestId y modo; no contiene todavía el estado de
Radicación ni la plantilla/tipo documental. Workflow ya posee autorización de preview y lectura
parametrizada de tarea seleccionada activa. No se encontró una capacidad compartida completa que
emita y revalide el token de destino gestionado; esa rama debe permanecer cerrada hasta que la
dependencia complementaria sea ejecutable.

## Context Reference

- `openspec/context/OPSXJ_BACKEND_RULES.md`.
- `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`.
- `Docs/Architecture/Workflow/Terminar/Prompt/BackEnd/13-activar-gateway-politica-workflow.md`.
- `Docs/Architecture/Workflow/Terminar/Prompt/BackEnd/14-completar-enviar-a-gestion.md`.
- Evidencia legacy indicada por Jira bajo `D:/imagenesda/DocuachiNet/DocuArchiNet/`, sólo lectura.

## Goals / Non-Goals

**Goals:** activar un gateway autorizado para tareas Workflow, reutilizar la semántica moderna de
tarea activa, entregar la URI canónica de conectores y fallar cerrado en el modo gestionado cuando
su capacidad complementaria no sea ejecutable.

**Non-Goals:** implementar `CloseRadication`, completar por sí solo `Enviar a gestión`, modificar
frontend, crear tareas, cambiar la matriz funcional, portar código VB o ejecutar contra producción.

## Decisions

### D-01 — Contexto interno completo y confiable

`WorkflowTerminationPolicyRequest` incorporará `IdEstadoRadicado`, `IdPlantilla`,
`IdTipoDocEntrante` y `DefaultRadicacionAlias`, además de los campos actuales. Todo se obtiene de
claims, configuración allowlisted y persistencia; no se amplía el request HTTP.

### D-02 — Autorización reutilizada, no duplicada

El gateway reutilizará una capacidad interna de identidad/autorización Workflow y la consulta de
tarea seleccionada activa. La identidad efectiva deberá ser única y la tarea deberá pertenecer al
usuario Workflow resuelto. Controller y gateway no contendrán SQL ni confiarán en datos del
navegador.

### D-03 — Relación tarea–Radicación explícita

Se reutilizará `IWorkflowRadicacionPreparationRepository`, que ya consulta por tarea y estado,
limita a dos filas y clasifica ausencia o ambigüedad. El gateway comparará además el
`RadicacionStateId` resuelto con el solicitado. La E2E real comprobó que el record posicional de
la fila no era materializable de forma fiable con los tipos numéricos del MySQL legacy. Por ello
`MiApp.Repository` conserva SQL, filtros y semántica, pero usa una clase mutable con constructor
vacío para Dapper y constructor compatible para pruebas.

### D-04 — Selección de conectores referencia el preview canónico

Para `WorkflowConnectorSelection`, el gateway no cargará ni limitará conectores. Tras validar la
tarea devolverá `TaskId` y `/api/workflow/tareas/{idTarea}/transiciones` construida en servidor.

### D-05 — Destino gestionado depende de una capacidad ejecutable

Para `WorkflowManagedDestination`, el gateway sólo podrá devolver etiqueta, token y URI si un
servicio compartido de preview produce un token que el POST revalida. Mientras esa dependencia no
exista o no sea ejecutable, responderá `WORKFLOW_MANAGED_DESTINATION_UNAVAILABLE`; no habrá token,
destino parcial ni degradación a selección de conector.

### D-06 — Consulta sin efectos laterales

El gateway y la política serán read-only: no crearán/cerrarán tareas, no escribirán auditoría,
idempotencia, outbox, notificaciones ni Radicación. `CancellationToken` se propagará en toda la
cadena y `OperationCanceledException` no se convertirá en error funcional.

### D-07 — DI modular y fallback explícito

La implementación real será el registro productivo de `IWorkflowTerminationPolicyGateway` dentro
de `RadicacionTerminarServiceCollectionExtensions`, con dependencias registradas en las extensiones
modulares correctas. El adaptador indisponible puede conservarse como fallback explícito, pero no
como predeterminado. `Program.cs` no recibirá registros específicos.

### D-08 — Errores seguros y regresión protegida

Los errores estables distinguirán acceso, tarea no activa y destino gestionado no disponible sin
filtrar existencia ni infraestructura. Se conservarán `AppResponses<T>`, `requestId`, `Code`,
`UserMessage` y sanitización. Módulo 3 y terminación manual existente no cambiarán.

## Risks / Trade-offs

- La capacidad completa de destino gestionado puede pertenecer a otro ticket: se mantiene falla
  cerrada y se documenta la dependencia, sin simular cumplimiento.
- Reutilizar autorización basada en `ICurrentUserService` desde un contrato que ya recibe contexto
  exige comprobar coherencia y evitar dos fuentes de autoridad divergentes.
- La relación tarea–Radicación puede variar entre motores: Repository debe usar el dialecto y las
  abstracciones existentes, con pruebas focales por motor soportado.
- Cambiar `MiApp.Models` obliga a integrar satélites en orden compatible antes del PR final.

## Migration Plan

1. Integrar el contrato interno en `MiApp.Models`.
2. Integrar la compatibilidad de materialización Dapper en `MiApp.Repository`.
3. Integrar gateway, errores y pruebas en `MiApp.Services`.
4. Cambiar DI y validar el host en `DocuArchi.Api`.
5. Actualizar documentación y ejecutar reconstrucción completa en `DocuArchiCore`.
6. Si cualquier capa rompe autorización, modo 3 o terminación manual, detener publicación y
   revertir el PR de esa capa; no existe migración de datos.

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

Final integration PR: DocuArchiCore PR #690

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Models | implementation | repo_build | none | Contrato interno compila y no cambia contrato HTTP |
| 2 | MiApp.Repository | implementation | repo_build | none | Fila read-only materializable por Dapper/MySQL sin cambio de consulta |
| 3 | MiApp.Services | implementation | repo_build | MiApp.Models y MiApp.Repository merged | Gateway, errores y regresiones focales aprobados |
| 4 | DocuArchi.Api | implementation | architecture_guard | MiApp.Services merged | DI resuelve gateway real y host conserva contratos existentes |
| 5 | DocuArchiCore | final_integration | full_reconstruct | PRs satélite merged | OpenSpec estricto, documentación y reconstrucción completa aprobados |

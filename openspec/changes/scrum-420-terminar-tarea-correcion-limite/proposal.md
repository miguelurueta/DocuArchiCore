## Why

La ejecucion autoritativa de `Terminar tarea` recupera como maximo dos conectores de Ruta o Flujo. Ese tope no es una regla del dominio y puede rechazar un `idConector` valido situado despues de los dos primeros, aunque pertenezca a la tarea y cumpla los filtros vigentes.

## What Changes

- Retirar exclusivamente `QueryOptions.Limit = 2` de `TransitionConnectorRepository.GetRouteConnectorsAsync` y `GetFlowConnectorsAsync`, sin sustituirlo por otro limite.
- Conservar filtros, columnas, alias y parametro `WorkflowUserId`; conservar tambien la revalidacion autoritativa, deduplicacion y orden del resolvedor.
- Proteger Ruta y Flujo con pruebas de repositorio y colecciones de cuatro conectores, incluida la seleccion del cuarto durante la preparacion/terminacion.
- Mantener intactos los `Limit = 2` que funcionan como centinelas de unicidad en otras consultas.
- Actualizar la documentacion existente de `Workflow/Terminar` para distinguir limite de coleccion de limite de deteccion de duplicidad.

## Capabilities

### New Capabilities

- `jira-scrum-420`: resolucion completa y autoritativa de conectores configurados para terminar una tarea.

### Modified Capabilities

- None.

## Impact

- Jira: `SCRUM-420` — `TERMINAR-TAREA-CORRECION-LIMITE`.
- `MiApp.Repository`: cambio funcional minimo en `Repositorio/Workflow/Terminar/TransitionConnectorRepository.cs`.
- `DocuArchiCore`: pruebas focales, documentacion y coordinacion OpenSpec.
- Sin cambios funcionales en API, DTOs, Models, frontend ni contratos HTTP.
- Estrategia: `multi_repo_compatible_sequence`; primero Repository y despues el PR coordinador Core con pruebas/documentacion.
- Referencias: `openspec/context/multi-repo-context.md`, `openspec/context/OPSXJ_BACKEND_RULES.md` y `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`.

# SCRUM-215 - Metadata

## Identificación
- Ticket: `SCRUM-215`
- Tema: Implementacion API eliminar documento (fase boundary)
- Fecha base: `2026-05-24`

## Repos impactados
- `DocuArchi.Api`
- `MiApp.Services`
- `MiApp.Models`
- `DocuArchiCore` (OpenSpec + tests + docs)

## Artefactos OpenSpec
- `openspec/changes/scrum-215-implementacion-api-eliminar/proposal.md`
- `openspec/changes/scrum-215-implementacion-api-eliminar/design.md`
- `openspec/changes/scrum-215-implementacion-api-eliminar/specs/jira-scrum-215/spec.md`
- `openspec/changes/scrum-215-implementacion-api-eliminar/tasks.md`
- `openspec/changes/scrum-215-implementacion-api-eliminar/sync.md`

## Estado funcional de la fase
- Contrato API: implementado.
- Validación claims/runtime: implementada.
- Feature toggle: implementado (`DELETE_STORAGE_ENGINE_V2`).
- Ejecución delete DB/FS: no implementada en este ticket.

## Evidencia técnica
- Build solución: OK.
- Tests focales boundary: OK (9/9).
- OpenSpec strict validation: OK.

## Pendientes funcionales
- Restriction pipeline.
- Snapshot técnico.
- Atomicidad DB.
- Delete físico.
- Compensación post-commit.

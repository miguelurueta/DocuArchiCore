# SCRUM-319 - API estado radicado activo contexto

## Objetivo

Implementar `GET /api/radicacion/pendientes/estado-activo` para que el frontend de `src/modules/radicacion` detecte si el usuario autenticado ya tiene un tramite documental activo (`estado = 0`) y pueda restaurar el contexto directo al panel Documentos.

## Alcance

- Consulta solamente.
- No cambia estados.
- No toma pendientes.
- No envia pendientes.
- No crea workflow.
- Retorna `AppResponses<RadicacionPendienteEstadoActivoDto>`.

## Repos Impactados

| Repo | Alcance |
|---|---|
| DocuArchi.Api | Controller y DI modular |
| MiApp.DTOs | DTO publico de respuesta |
| MiApp.Models | Proyeccion read-only |
| MiApp.Repository | Consulta parametrizada con QueryOptions |
| MiApp.Services | Orquestacion de usuario, plantilla, reentrada y errores |
| DocuArchiCore | Tests, E2E, docs y OpenSpec |

## Evidencia

- Build: `dotnet build DocuArchiCore.sln --configuration Debug --no-restore` PASS.
- Tests focales: 11 PASS.
- E2E real: `Tools/e2e-agent/reports/scrum-319-estado-activo-radicacion-live/summary.json`.

## Continuidad

SCRUM-365 amplía este contrato al separar la ruta efectiva de la tarea Workflow de la
ruta configurada en el tipo documental. El campo canónico pasa a ser
`data.IdRutaWorkflow`, junto a `IdTareaWorkflow`; la configuración permanece en
`data.ContextoDocumental.IdRutaWorkflowConfigurada` y el campo anidado
`ContextoDocumental.IdRutaWorkflow` queda como alias legado temporal.

La evidencia, contrato, pruebas, riesgos y estado de publicación de esa continuación se
documentan en
[`SCRUM-365-correccion-estado-activo-ruta-workflow`](../SCRUM-365-correccion-estado-activo-ruta-workflow/01-Resumen.md).

**Estado de continuidad, corte 2026-08-07:** la ampliación SCRUM-365 está validada en
workspaces locales, pero aún no tiene commit, PR, push ni merge. Esta documentación no
debe interpretarse como que el contrato extendido ya está desplegado.

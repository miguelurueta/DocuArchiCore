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

SCRUM-365 corrige el contexto devuelto por este endpoint al diferenciar la ruta efectiva
de la tarea Workflow de la ruta configurada en el tipo documental. La evidencia, contrato
y riesgos puntuales se documentan en
[`SCRUM-365-correccion-estado-activo-ruta-workflow`](../SCRUM-365-correccion-estado-activo-ruta-workflow/01-Resumen.md).

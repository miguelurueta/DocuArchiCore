# Resumen

SCRUM: SCRUM-320
Modulo: Radicacion / Tramite
Objetivo: exponer un contador liviano de radicados pendientes para que el frontend consulte el total sin cargar el listado `DynamicUiTableDto`.

## Alcance

Se implementa `GET /api/radicacion/pendientes/contador`.

El endpoint:

- Lee `defaulalias` y `usuarioid` desde JWT.
- Resuelve usuario radicador relacionado al usuario de gestion.
- Resuelve plantilla default de radicacion.
- Cuenta directamente registros `ra_rad_estados_modulo_radicacion.estado = 1`.
- Retorna `AppResponses<RadicacionPendientesContadorDto>`.
- No cambia estados, no toma pendientes, no crea workflow y no carga filas del listado.

## Repos Impactados

| Repo | Alcance |
|---|---|
| DocuArchi.Api | Endpoint y DI modular |
| MiApp.DTOs | DTO publico de respuesta |
| MiApp.Services | Orquestacion usuario/plantilla/contador |
| MiApp.Repository | Conteo directo parametrizado |
| DocuArchiCore | OpenSpec, documentacion, pruebas y E2E |

`MiApp.Models` no cambia porque el conteo proyecta directamente a `RadicacionPendientesContadorDto` y el repository retorna un entero.

## Documentacion Existente Revisada

Se tomo como contexto la documentacion y prompts relacionados de pendientes de radicacion:

- `Docs/Architecture/Radicacion/Core/PROMPT-01-BE-LISTADO-PENDIENTES-APPTABLE.md`
- `Docs/Radicacion/Tramite/Core/SCRUM-318-actualiza-api-pendientes-radicacion/`
- `Docs/Radicacion/Tramite/Core/SCRUM-319-api-estado-radicado-activo-contexto/`

## Evidencia E2E Real

E2E real ejecutado el 2026-07-06 contra `http://localhost:5022`:

- Endpoint: `GET /api/radicacion/pendientes/contador`
- HTTP: `200`
- `success=true`
- `message=YES`
- `totalPendientes=58`
- `requestId=0HNMRLS792Q8T:00000002`

Evidencia: `Tools/e2e-agent/reports/scrum-320-contador-pendientes-radicacion-live/summary.json`.

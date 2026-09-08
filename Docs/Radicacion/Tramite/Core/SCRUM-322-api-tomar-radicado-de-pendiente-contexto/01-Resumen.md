# SCRUM-322 - API tomar radicado pendiente de contexto

## Objetivo

Implementar `POST /api/radicacion/pendientes/{idEstadoRadicado}/tomar` para tomar un radicado en `estado = 1` y dejarlo activo en `estado = 0` para gestion documental.

## Alcance

- Transicion estricta `1 -> 0`.
- Bloqueo si el usuario ya tiene otro radicado activo `estado = 0`.
- Reutilizacion de `id_tarea_workflow` cuando viene en la fila o request.
- Provisionamiento backend de workflow cuando no exista tarea y existan datos minimos.
- Response compatible con `GET /api/radicacion/pendientes/estado-activo`.

## Repos Impactados

| Repo | Alcance |
|---|---|
| DocuArchi.Api | Endpoint y DI modular. |
| MiApp.DTOs | DTO request/response. |
| MiApp.Repository | Consulta y update parametrizado. |
| MiApp.Services | Caso de uso y provisioner workflow. |
| DocuArchiCore | Tests, E2E, OpenSpec y documentacion. |

## Documentacion Relacionada

Se revisaron documentos y prompts relacionados de pendientes, estado activo y enviar a pendiente. No se reemplaza la documentacion de SCRUM-318, SCRUM-319, SCRUM-320 ni SCRUM-321; este SCRUM documenta solo la transicion inversa `1 -> 0`.

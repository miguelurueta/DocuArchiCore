# SCRUM-418 — terminar tarea y completar gestión

## SCRUM

`SCRUM-418`, módulo Workflow/Terminar con integración de Radicación.

## Objetivo

Permitir que una respuesta completa cierre la tarea actual y cree una asignación normal al responsable interno calculado por el backend. La fuente autoritativa es `ra_respuesta_radicado.ID_REMIT_DEST_INT`; para los casos reales verificados corresponde a `carolina.cruz`, Secretaría General.

## Repos impactados

`MiApp.Models`, `MiApp.DTOs`, `MiApp.Repository`, `MiApp.Services`, `DocuArchi.Api` y `DocuArchiCore` (pruebas, E2E, documentación y OpenSpec).

## Endpoint

- `GET /api/radicacion/estados/{idEstadoRadicado}/politica-terminacion`: preview gestionado.
- `POST /api/workflow/tareas/{idTarea}/terminaciones`: confirmación atómica e idempotente.

La rama manual por conector conserva su contrato. El frontend no envía usuario, grupo ni actividad destino.

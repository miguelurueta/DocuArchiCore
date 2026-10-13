# SCRUM-417 — Gateway de política Workflow

SCRUM: SCRUM-417  
Módulo: Radicación / Terminar  
Objetivo: activar el gateway interno que autoriza una tarea Workflow y entrega la referencia al
preview de conectores sin escribir datos.  
Repos impactados: `MiApp.Models`, `MiApp.Services`, `DocuArchi.Api`, `DocuArchiCore`.  
Contrato público: sin cambios de ruta, verbo, body, wrapper o DTO.  
Persistencia: sólo lecturas existentes; `MiApp.Repository` no cambia.  
Endpoint: `GET /api/radicacion/estados/{idEstadoRadicado}/politica-terminacion`.

La arquitectura canónica continúa en
`Docs/Radicacion/Terminar/Core/SCRUM-374-politica-terminacion-radicado/` y
`Docs/Workflow/Terminar/Core/SCRUM-390-preview-transiciones-workflow/`. Este documento registra
únicamente el incremento diferencial SCRUM-417.

`WorkflowConnectorSelection` revalida identidad, tarea activa, propietario y relación
tarea–Radicación antes de publicar la URI canónica. `WorkflowManagedDestination` permanece en
falla cerrada mientras no exista un resolvedor compartido con token revalidable.

Fuera de alcance: frontend, `CloseRadication`, comandos de terminación, creación/cierre de tareas,
esquema, notificaciones y escritura de auditoría.

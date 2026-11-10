# SCRUM-418 — terminar tarea y completar gestión

Continuidad posterior: [SCRUM-499](../SCRUM-499-continuidad-autorizacion-gestion-preparacion/01-Resumen.md) corrige el lector de Preparación para el responsable operativo conservando al propietario del alta. Sus cambios y evidencias se mantienen en carpeta propia; no modifica la terminación de este antecedente.

## Alcance verificado

SCRUM-418 implementa la modalidad `WorkflowManagedDestination` para cerrar una tarea Workflow y crear su estado sucesor con un destino calculado por el servidor. La revisión se hizo contra los commits fijados por `openspec/changes/scrum-418-terminar-tarea-completar-gestion/sync.md`:

| Repositorio | Módulo revisado | Alcance |
|---|---|---|
| `DocuArchi.Api` | `Controllers/Radicacion/Terminar`, `Controllers/Workflow/Terminar`, DI | Endpoints, autenticación, claims y traducción HTTP |
| `MiApp.Services` | `Service/Radicacion/Terminar`, `Service/Workflow/Terminar` | Política, resolución, token, preparación y orquestación |
| `MiApp.Repository` | `Repositorio/Radicacion/Terminar`, `Repositorio/Workflow/Terminar`, alta inicial de Radicación | Consultas confiables, UoW, idempotencia y escrituras |
| `MiApp.Models` | `Models/Radicacion/Terminar`, `Models/Workflow/Terminar` | Comandos, resoluciones y planes internos |
| `MiApp.DTOs` | `DTOs/Radicacion/Terminar`, `DTOs/Workflow/Terminar` | Contratos HTTP |
| `DocuArchiCore` | pruebas, E2E, documentación y OpenSpec | Verificación y trazabilidad |

No se modificó ni se revisó como implementación propia de SCRUM-418 el frontend, `CloseRadication`, correo, conectores Ruta/Flujo, módulos de envío 2/3 ni los scripts legacy.

## Comportamiento implementado

1. `GET /api/radicacion/estados/{idEstadoRadicado}/politica-terminacion` valida el feature flag, los claims y la propiedad del radicado; resuelve el responsable interno desde `ra_respuesta_radicado.ID_REMIT_DEST_INT`; devuelve etiqueta, versiones y token opaco.
2. `POST /api/workflow/tareas/{idTarea}/terminaciones` valida una única modalidad, claims e idempotencia; recalcula la resolución actual y compara el fingerprint del preview.
3. La transacción reserva idempotencia, bloquea y cierra el estado activo, crea el sucesor, cambia Radicación `0 -> 2`, registra auditoría y completa la idempotencia.
4. Un replay con la misma intención devuelve el resultado comprometido; una clave reutilizada con otro payload falla con conflicto.

La modalidad gestionada no recibe IDs de usuario, grupo o actividad desde HTTP, no inventa un conector y no crea evento/outbox. La rama `ManualConnector` conserva el comportamiento preexistente.

## Índice técnico

- [Modelo de requerimientos y casos de uso](02-Modelo-De-Requerimientos.md)
- [Cambios técnicos y persistencia](03-Cambios-Tecnicos.md)
- [Funciones y firmas](04-Funciones.md)
- [Contratos API](05-Contratos-Api.md)
- [Documento técnico frontend](06-Documento-Tecnico-Frontend.md)
- [Pruebas](07-Pruebas.md)
- [Observabilidad](08-Observabilidad.md)
- [Riesgos y pendientes](09-Riesgos-Y-Compatibilidad.md)
- [Inventario técnico](10-Inventario-Tecnico.md)
- [Diagramas y contrato estructural](Diagramas/diagram-contract.json)

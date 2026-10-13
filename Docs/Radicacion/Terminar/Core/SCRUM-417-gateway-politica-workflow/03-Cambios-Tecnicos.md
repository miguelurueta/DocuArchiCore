# Cambios técnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| MiApp.Models | `Models/Radicacion/Terminar` | Modelo interno | Transportar contexto confiable | IDs y alias backend | request tipado | No es DTO HTTP |
| MiApp.Services | `Service/Radicacion/Terminar` | Service/gateway | Revalidar Workflow y Radicación | contexto interno | resolución tipada | Sólo lectura |
| DocuArchi.Api | `Infrastructure/DependencyInjection` | DI | Componer gateway real y fallback | registros modulares | grafo scoped | Sin `Program.cs` |
| DocuArchiCore | `tests`, `Docs`, `openspec` | pruebas/evidencia | Proteger contrato y regresiones | código integrado | pass/fail | Sin código productivo |

## Controller y contrato HTTP

El controller existente no cambia: conserva `[ApiController]`, `[Authorize]`, ruta y
`ActionResult<AppResponses<RadicationCompletionPolicyDto>>`. No recibe alias, propietario ni
contexto Workflow desde el request.

## DTO y modelo interno

El DTO público permanece intacto. `WorkflowTerminationPolicyRequest` incorpora estado Radicación,
plantilla, tipo documental y alias ya resueltos por backend para impedir autoridad del cliente.

## Service

`WorkflowTerminationPolicyGateway` coordina autorización, tarea activa, propietario y relación
Radicación–Workflow. `RadicationCompletionPolicyService` le entrega el contexto confiable.

## Repository

No existe diff en `MiApp.Repository`. Se reutilizan interfaces read-only existentes con Dapper y
`QueryOptions`; el gateway no contiene SQL ni depende de stores o unidades de trabajo de escritura.

## DI

`AddRadicacionTerminar` registra el gateway scoped y usa `TryAddScoped` para el fallback gestionado,
sin registros específicos en `Program.cs`.

## Alcance excluido

No cambian DTOs públicos, Repository, Abstractions, frontend, esquema, `CloseRadication` ni el
motor de terminación Workflow.

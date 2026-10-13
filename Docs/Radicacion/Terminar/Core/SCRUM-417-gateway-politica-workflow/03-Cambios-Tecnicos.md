# Cambios técnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| MiApp.Models | `Models/Radicacion/Terminar` | Modelo interno | Transportar contexto confiable | IDs y alias backend | request tipado | No es DTO HTTP |
| MiApp.Repository | `Repositorio/Workflow/Terminar` | Mapper read-only | Materializar fila Radicación en Dapper/MySQL | columnas numéricas legacy | fila tipada | Sin cambio de SQL |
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

La E2E real detectó que Dapper/MySQL no materializaba de forma fiable el record posicional de
`WorkflowRadicacionPreparationRow`. Se sustituyó únicamente esa forma por una clase mutable con
constructor vacío para Dapper y constructor compatible para pruebas. Se conservan exactamente
`DapperCrudEngine`, `QueryOptions`, SQL, filtros, límite y comportamiento read-only.

## DI

`AddRadicacionTerminar` registra el gateway scoped y usa `TryAddScoped` para el fallback gestionado,
sin registros específicos en `Program.cs`.

## Alcance excluido

No cambian DTOs públicos, Abstractions, frontend, esquema, `CloseRadication`, consultas Repository
ni el motor de terminación Workflow.

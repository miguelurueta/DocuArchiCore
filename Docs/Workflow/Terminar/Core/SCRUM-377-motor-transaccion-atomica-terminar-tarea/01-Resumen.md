# SCRUM-377 — Motor de terminación atómica de tarea Workflow

## Objetivo

El módulo define la escritura de una transición `Normal`: cierra una tarea activa,
crea una sucesora y, cuando un plan confiable lo ordena, actualiza Radicación dentro
de la misma conexión y transacción del motor declarado. Auditoría e idempotencia se confirman o se
revocan junto con esos cambios.

## Endpoint

`POST /api/workflow/tareas/{idTarea}/terminaciones` inicia exclusivamente una
transición `Normal` y exige autenticación, el claim `IdUsuarioWorkflow` y el header
`Idempotency-Key`. El endpoint se mantiene fail-closed: mientras falte la preparación
servidor-a-servidor no abre la UoW ni modifica Workflow o Radicación.

## Límites de activación

`AtomicRequired` no tiene fallback eventual, doble commit ni compensación manual. La
escritura queda bloqueada antes de la UoW si falta G-01, G-04 o la preparación
server-side de tarea/ruta/permisos/sucesora. La composición actual responde
`WORKFLOW_TERMINATION_PREPARATION_UNAVAILABLE` (503) para este último caso.

Final, automático no gestionado, reasignación, scripts, eventos, correo, outbox y
cierre directo de Radicación están fuera de este corte.

## Repositorios y responsabilidad

| Capa | Responsabilidad |
|---|---|
| `MiApp.DTOs` | Contrato HTTP allowlisted de request/response. |
| `MiApp.Models` | Comando server-bound, idempotencia, topología y resultado. |
| `MiApp.Services` | Orquestación, reglas, errores sanitizados y mappings. |
| `MiApp.Repository` | UoW y dialectos MySQL/SQL Server, compuerta, CAS, DA, auditoría e idempotencia. |
| `DocuArchi.Api` | Controller autenticado y DI modular. |

La matriz y los límites efectivos de activación están en
[`11-Matriz-Multi-Motor.md`](11-Matriz-Multi-Motor.md). Ningún motor está habilitado
para escritura productiva hasta aprobar sus fixtures G-01/G-04.

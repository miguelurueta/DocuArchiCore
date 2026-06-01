## Why

SCRUM-235 implementa la optimizacion transaccional derivada de la evidencia de SCRUM-233 para el flujo:

```text
POST /api/gestor-documental/almacenamiento
```

La observabilidad real mostro que el cuello de botella no esta en filesystem, XML ni conteo de paginas, sino en la reserva de identidad:

| Carga | Resultado | `POST almacenamiento` p95 | `transaction.identityReserve` p95 | `transaction.lockSystem1` p95 |
|---|---:|---:|---:|---:|
| 20 usuarios x 3 iteraciones | 300/300 OK | 940 ms | 538 ms | 535 ms |
| 50 usuarios x 3 iteraciones | 750/750 OK | 1845 ms | 1362 ms | 1354 ms |

El flujo actual bloquea la fila `system1` del gabinete con `FOR UPDATE` al inicio de una transaccion amplia y la retiene hasta despues de inserts/updates documentales. En cargas concurrentes sobre el mismo gabinete, esa fila actua como recurso caliente.

## What Changes

- Separar la reserva de identidad `system1`/`disco_detalle` en una transaccion corta.
- Mantener `PROXID` monotonicamente creciente y no reversible ante fallos posteriores a la reserva.
- Evitar que `system1` permanezca bloqueado durante insercion de gabinete, inventario, expediente/unidad, indice electronico, workflow, filesystem o XML.
- Eliminar el doble lock/update innecesario de `disco_detalle` si la reserva corta ya deja el uso actualizado.
- Adaptar `StorageTransactionCoordinator` para persistir documentos usando una identidad previamente reservada.
- Ajustar compensacion post-reserva sin reutilizar `PROXID`.
- Mantener contrato API/frontend, `AppResponses`, feature flag y reglas legacy.
- Extender observabilidad `StoragePerf` para comparar baseline vs resultado final.
- Actualizar documentacion tecnica existente y registrar evidencia E2E 20/50 usuarios antes/despues.

## Capabilities

### New Capabilities

- `jira-scrum-235`: Optimizacion transaccional de reserva de identidad para almacenamiento documental.

### Modified Capabilities

- `jira-scrum-233`: La evidencia de observabilidad queda como baseline para validar la mejora.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-235
- Prompt base: `Docs/Architecture/Almacenamiento/Tiket/PROMPT-25.md`
- Baseline: `Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/SCRUM-233-Observabilidad-Performance-Almacenamiento.md`
- OpenSpec change path: `openspec/changes/scrum-235-implementacion-optimizacion-transsaccion/`
- Backend rules reference: `openspec/context/OPSXJ_BACKEND_RULES.md`

Repos con impacto esperado:

- `MiApp.Services`: implementacion de coordinador de reserva corta, adaptacion del orquestador/transaccion/compensacion y observabilidad.
- `MiApp.Repository`: ajustes de repositorios si se requiere mover o consolidar update de `disco_detalle`/`system1` usando `DapperCrudEngine` y `QueryOptions`.
- `DocuArchi.Api`: DI/Program.cs si se agregan servicios nuevos al contenedor.
- `DocuArchiCore`: OpenSpec, documentacion tecnica, pruebas y evidencia.

Repos sin cambio esperado salvo evidencia contraria:

- `MiApp.DTOs`: no debe cambiar request/response.
- `MiApp.Models`: no crear modelos persistentes si pueden reutilizarse modelos actuales.
- `DocuArchiCore.Web`: no cambia frontend.

## Out Of Scope

- Reescritura completa del StorageEngine.
- Cambio de contrato API/frontend.
- Colas/background jobs.
- Tabla nueva de secuencias, salvo que la reserva corta no alcance y exista decision arquitectonica posterior.
- Revertir o reutilizar `PROXID`.
- Mover filesystem/XML dentro de transacciones DB.
- Cambios funcionales a inventario, expediente, indice electronico o workflow.

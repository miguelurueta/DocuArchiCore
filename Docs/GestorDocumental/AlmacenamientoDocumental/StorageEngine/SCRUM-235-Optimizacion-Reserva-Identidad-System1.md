# SCRUM-235 - Optimizacion transaccional de reserva de identidad

## Objetivo

Reducir la contencion detectada en SCRUM-233 sobre `system1` durante almacenamiento documental concurrente, sin cambiar contrato API, payload, respuesta, frontend ni reglas funcionales del flujo.

## Hallazgo base

SCRUM-233 confirmó que el flujo soporta carga, pero la latencia crece cuando varias peticiones usan el mismo `nombreGabinete`.

| Escenario | Resultado | Hallazgo |
|---|---:|---|
| 20 usuarios x 3 iteraciones | 300/300 OK | `transaction.lockSystem1` p95 aprox. 535 ms |
| 50 usuarios x 3 iteraciones | 750/750 OK | `transaction.lockSystem1` p95 aprox. 1354 ms |

El cuello está en la fila caliente de `system1` por gabinete. Antes de SCRUM-235, el lock se tomaba al inicio de una transacción documental `Serializable` y se retenía hasta después de inventario, expediente, índice electrónico y workflow.

## Matriz de documentación existente

| Documento | Existe | Tema | Debe actualizarse | Cambio requerido | Estado |
|---|---|---|---|---|---|
| `Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/SCRUM-233-Observabilidad-Performance-Almacenamiento.md` | Si | Baseline E2E/performance | Si | Enlazar SCRUM-235 como optimización derivada | Pendiente |
| `Docs/Architecture/Almacenamiento/Tiket/PROMPT-25.md` | Si | Prompt técnico base | No | Usado como fuente de restricciones | Referenciado |
| `Docs/Architecture/AgentePruebasE2E/04-PROMPT-Observabilidad-Performance-Almacenamiento.md` | Si | Pruebas E2E/concurrencia | Si | Registrar comandos/evidencia post-cambio cuando se ejecute E2E | Pendiente |
| `Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/` | Si | Arquitectura almacenamiento | Si | Agregar este complemento SCRUM-235 | Hecho |
| `openspec/changes/scrum-235-implementacion-optimizacion-transsaccion/` | Si | Change formal | Si | Mantener tareas/sync/spec alineados | En progreso |
| `openspec/changes/archive/` | Si | Historial de cambios cerrados | Si | Archivar al cierre | Pendiente |

## Diseño implementado

Se separó la reserva de identidad en una transacción corta:

```mermaid
sequenceDiagram
    participant O as DocumentStorageOrchestrator
    participant R as StorageIdentityReservationCoordinator
    participant A as StorageIdentityAllocator
    participant T as StorageTransactionCoordinator
    participant P as PhysicalPhase

    O->>O: Validation + metadata
    O->>R: ReserveAsync(context)
    R->>R: Begin ReadCommitted
    R->>A: ReserveAsync(context, connection, tx)
    A->>A: lock system1
    A->>A: calculate identity
    A->>A: lock/update disco_detalle
    A->>A: update system1
    R->>R: Commit inmediato
    R-->>O: StorageIdentityReservationResult
    O->>T: ExecuteAsync(context, reservation)
    T->>T: Transacción documental
    T-->>O: StorageTransactionResult
    O->>P: Escritura física/XML
```

## Componentes

| Componente | Cambio |
|---|---|
| `IStorageIdentityReservationCoordinator` | Nuevo contrato para reserva corta. |
| `StorageIdentityReservationCoordinator` | Abre conexión, inicia transacción `ReadCommitted`, invoca allocator, confirma o revierte localmente. |
| `StorageIdentityAllocator` | Ahora concentra lock/update de `system1` y lock/update de `disco_detalle`. |
| `StorageTransactionCoordinator` | Recibe `StorageIdentityReservationResult`; no reserva identidad ni vuelve a bloquear `system1`/`disco_detalle`. |
| `DocumentStorageOrchestrator` | Ejecuta reserva antes de la transacción documental y compensa si falla después de reservar. |
| `DocuArchi.Api/Program.cs` | Registra el nuevo coordinador en DI. |

## Politica `PROXID`

`PROXID` queda como secuencia monotónicamente creciente.

- Si falla antes del commit de reserva, se revierte localmente.
- Si falla después del commit de reserva, no se reutiliza `PROXID`.
- Puede haber saltos auditables por `requestId`.
- La compensación puede revertir `disco_detalle` si es seguro, pero no decrementa `system1.PROXID`.

## Compensación

| Caso | Acción |
|---|---|
| Falla antes de confirmar reserva | rollback de reserva. |
| Falla transacción documental después de reserva | rollback documental + compensación DB con `IdRegistroProduccionDocumental = null`. |
| Falla física post-DB | compensación existente usando `StorageTransactionResult`. |
| Compensación falla | error controlado con `StorageCompensationStatus = FAILED`. |

## Observabilidad

Stages agregados:

| Stage | Descripción |
|---|---|
| `orchestrator.identityReservation` | Tiempo visto por el orquestador para reservar identidad. |
| `identityReservation.total` | Tiempo total de reserva corta. |
| `identityReservation.openConnection` | Apertura de conexión. |
| `identityReservation.begin` | Inicio de transacción corta. |
| `identityReservation.reserve` | Ejecución del allocator. |
| `identityReservation.lockSystem1` | Lock puntual de `system1`. |
| `identityReservation.lockDiskQuota` | Lock puntual de `disco_detalle`. |
| `identityReservation.updateSystem1` | Actualización de `system1`. |
| `identityReservation.updateDiskQuota` | Actualización de `disco_detalle`. |
| `identityReservation.commit` | Commit inmediato de reserva. |
| `identityReservation.rollback` | Rollback local si falla la reserva. |

Los logs conservan `requestId`, `nombreGabinete`, `usuarioId`, `idAlmacen`, `idExpediente`, `disco` y `carpeta`.

## Riesgos residuales

| Riesgo | Mitigación |
|---|---|
| Saltos de `PROXID` ante fallas posteriores | Política documentada: no reutilizar. |
| Compensación de `disco_detalle` no segura si hubo reservas posteriores | La compensación existente solo revierte cuando el estado coincide con la reserva. |
| Latencia aún alta si `system1` sigue siendo fila caliente | Medir E2E post-cambio; siguiente alternativa sería secuencia dedicada o shard por gabinete. |

## Validación actual

Pruebas focalizadas ejecutadas:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~StorageIdentityReservationCoordinatorTests|FullyQualifiedName~StorageIdentityAllocatorTests|FullyQualifiedName~StorageTransactionCoordinatorTests|FullyQualifiedName~AlmacenarDocumentoUseCaseTests|FullyQualifiedName~StorageTransactionCoordinatorIntegrationTests"
```

Resultado: 23/23 pruebas superadas.

Advertencias: existentes de nulabilidad/plataforma y `NU1900` por consulta de vulnerabilidades NuGet sin red.

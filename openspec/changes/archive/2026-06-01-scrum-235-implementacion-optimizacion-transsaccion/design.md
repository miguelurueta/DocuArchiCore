## Context

- Jira issue key: SCRUM-235
- Jira summary: IMPLEMENTACION-OPTIMIZACION-TRANSSACCIONAL-ALMACENAMIENTO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-235
- Prompt base: `Docs/Architecture/Almacenamiento/Tiket/PROMPT-25.md`
- Baseline SCRUM-233: `Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/SCRUM-233-Observabilidad-Performance-Almacenamiento.md`
- Backend rules: `openspec/context/OPSXJ_BACKEND_RULES.md`

## Problem Statement

El almacenamiento documental funciona correctamente bajo carga, pero la latencia escala cuando varias peticiones usan el mismo `nombreGabinete`.

El flujo actual abre una transaccion `Serializable`, reserva identidad al inicio y mantiene el lock de `system1` hasta el commit final:

```text
TransactionCoordinator
  -> BeginTransaction(IsolationLevel.Serializable)
  -> IdentityAllocator
      -> SELECT system1 WHERE nombre = @gabinete FOR UPDATE
      -> calcular PROXID/DISCO/NUMCARP/NUMPAG_CARP
      -> SELECT disco_detalle FOR UPDATE
      -> UPDATE system1
  -> SELECT disco_detalle FOR UPDATE
  -> UPDATE disco_detalle
  -> INSERT gabinete dinamico
  -> INSERT inventario
  -> UPDATE expediente/unidad
  -> INSERT indice electronico
  -> INSERT workflow log
  -> COMMIT
```

Problemas:

- `system1` se bloquea por gabinete.
- El lock se retiene durante toda la transaccion documental.
- `disco_detalle` se bloquea en dos puntos.
- `PROXID` depende de una fila caliente.
- El cuello confirmado por SCRUM-233 es `transaction.identityReserve` / `transaction.lockSystem1`.

## Goals

- Reducir la duracion del lock sobre `system1`.
- Mantener paridad legacy de `PROXID`, `DISCO`, `NUMCARP`, `NUMPAG_CARP`.
- Mantener contrato API/frontend sin cambios.
- Mantener todas las operaciones funcionales obligatorias.
- Mantener compensacion y trazabilidad por `requestId`.
- Medir antes/despues con E2E 20/50 usuarios.

## Non-Goals

- No cambiar payload ni response.
- No cambiar frontend.
- No introducir colas/background jobs.
- No introducir tabla nueva de secuencias en este alcance.
- No revertir ni reutilizar `PROXID`.
- No mover filesystem/XML dentro de DB transaction.

## Target Architecture

Separar reserva de identidad en transaccion corta:

```text
Controller
  -> UseCase
    -> Orchestrator
      -> Validation
      -> Metadata
      -> IdentityReservationCoordinator
          -> open connection
          -> begin short transaction
          -> lock system1 by gabinete
          -> calculate identity
          -> lock/update disco_detalle
          -> update system1
          -> commit immediate
      -> StorageTransactionCoordinator
          -> begin document transaction
          -> insert gabinete dinamico with reserved identity
          -> insert inventario
          -> update expediente/unidad
          -> insert indice electronico
          -> insert workflow log
          -> commit
      -> PhysicalPhase
      -> XML expediente
      -> Compensation if required
```

El E2E real con todos los requests apuntando al mismo expediente confirmó que, al retirar la serialización larga de `system1`, quedan dos recursos compartidos por `idExpediente`: la actualización de expediente/unidad en DB y el XML índice del expediente. El diseño final serializa en memoria el tramo `StorageTransactionCoordinator -> PhysicalPhase/XML` por `idExpediente` y serializa la escritura del mismo archivo XML por ruta. Esto estabiliza la prueba sin volver a retener `system1` durante toda la operación.

## Main Design Decisions

### `PROXID` Policy

`PROXID` debe quedar como secuencia monotonicamente creciente.

Reglas:

- No se reutiliza ante fallo posterior a la reserva.
- Pueden existir saltos si una reserva fue confirmada y luego falla la transaccion documental o fase fisica.
- Saltos no significan perdida documental.
- Todo fallo debe quedar trazable por `requestId` y, si existe, `idAlmacen`.

### Identity Reservation Coordinator

Crear:

```text
IStorageIdentityReservationCoordinator
StorageIdentityReservationCoordinator
```

Responsabilidades:

- abrir conexion con `IDbConnectionFactory`;
- abrir transaccion corta;
- invocar `IStorageIdentityAllocator.ReserveAsync`;
- confirmar inmediatamente;
- registrar `StoragePerf`;
- manejar rollback local;
- devolver `StorageIdentityReservationResult`.

Stages:

```text
identityReservation.total
identityReservation.openConnection
identityReservation.begin
identityReservation.reserve
identityReservation.commit
identityReservation.rollback
```

### Storage Identity Allocator

Mantener la politica de calculo existente y mover al allocator/reservation coordinator toda la responsabilidad de:

- lock `system1`;
- calculo de identidad;
- lock/update `disco_detalle`;
- update `system1`;
- validacion de capacidad.

No debe insertar registros documentales.

### Storage Transaction Coordinator

Debe recibir una identidad ya reservada.

No debe:

- invocar reserva;
- bloquear `system1`;
- actualizar `system1`;
- volver a bloquear `disco_detalle` para la misma reserva.

Debe mantener:

- insert gabinete dinamico;
- inventario;
- expediente/unidad;
- indice electronico;
- workflow;
- rollback documental.

### Expediente/XML Contention Guard

El orquestador debe tomar un lock local por `idExpediente` antes de ejecutar la transacción documental y liberarlo después de la fase física/XML. El writer XML debe tomar un lock local por ruta absoluta del archivo.

Propósito:

- evitar deadlocks en actualización concurrente del mismo expediente;
- evitar colisiones sobre archivos `.tmp`/`.bak` del XML índice;
- mantener 0 HTTP 500/timeouts en carga 20/50 usuarios.

Limitación conocida: el lock es local al proceso. En un despliegue multi-instancia, se debe usar lock distribuido/DB o robustecer la estrategia de retry porque dos instancias podrían escribir el mismo XML simultáneamente.

### Compensation

Casos:

| Caso | Resultado esperado |
|---|---|
| Falla antes del commit de reserva | rollback local, sin `idAlmacen` oficial |
| Falla despues de reservar y antes de crear documentos | `PROXID` queda reservado; documentar salto; compensar `disco_detalle` solo si es seguro |
| Falla transaccion documental | rollback documental; no reutilizar `PROXID`; auditoria |
| Falla fase fisica post-DB | usar compensacion existente; no reutilizar `PROXID` |
| Falla compensacion | error controlado; runbook soporte manual |

### DapperCrudEngine / QueryOptions

Todo acceso DB nuevo debe usar `DapperCrudEngine` y `QueryOptions`.

Si hace falta una operacion atomica no soportada, primero se debe evaluar extension reusable del engine. No se permite SQL ad hoc disperso en services.

### Isolation Level

Reserva corta:

- evaluar `ReadCommitted + FOR UPDATE` como primera opcion;
- mantener `Serializable` solo si las pruebas de concurrencia demuestran necesidad.

Transaccion documental:

- mantener aislamiento actual si reduce riesgo;
- no cambiar ambas fases simultaneamente sin evidencia.

## Documentation Requirement

Antes de crear documentos nuevos, identificar documentacion existente y registrar matriz:

```text
Documento | Existe | Tema | Debe actualizarse | Cambio requerido | Estado
```

Rutas minimas:

- `Docs/GestorDocumental/AlmacenamientoDocumental/`
- `Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/`
- `Docs/Architecture/Almacenamiento/`
- `Docs/Architecture/Almacenamiento/Tiket/`
- `Docs/Architecture/Almacenamiento/DeudaTecnica/`
- `Docs/Architecture/AgentePruebasE2E/`
- `openspec/changes/archive/`

Documentos conocidos:

- `Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/SCRUM-233-Observabilidad-Performance-Almacenamiento.md`
- `Docs/Architecture/AgentePruebasE2E/04-PROMPT-Observabilidad-Performance-Almacenamiento.md`
- `Docs/Architecture/Almacenamiento/Tiket/PROMPT-25.md`

## Test Strategy

- Unitarias para calculo de identidad, rotacion, rollback y logs.
- Unitarias/focalizadas para que `StorageTransactionCoordinator` no reserve identidad.
- Integracion o simulacion controlada para concurrencia de reservas sin IDs duplicados.
- E2E con agente:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:load -- --target almacenamiento --input-file reports\...\inputs.json --users 20 --iterations 3 --allow-mutations
```

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:load -- --target almacenamiento --input-file reports\...\inputs.json --users 50 --iterations 3 --allow-mutations --force
```

## Acceptance Summary

- Contrato API intacto.
- `PROXID` sin duplicados y no reversible.
- `system1` no queda bloqueado durante inserciones documentales.
- `disco_detalle` no se bloquea dos veces para la misma reserva.
- Cero HTTP 500/timeouts en E2E 20/50 usuarios.
- p95 de reserva mejora frente al baseline SCRUM-233.
- Documentacion, ADR, runbook y evidencia quedan actualizados.

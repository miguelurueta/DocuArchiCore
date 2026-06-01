# PROMPT ARQUITECTONICO - OPTIMIZACION TRANSACCIONAL STORAGE ENGINE
# PROMPT 25 - Reserva corta de identidad + reduccion de contencion system1
# (ENTERPRISE FINAL - Concurrencia + Paridad Legacy + Compensacion + E2E)

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
## ROL
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Actua como Arquitecto Backend .NET + Maintainer Senior especialista en:

- Clean Architecture
- StorageEngineV2
- Concurrencia transaccional
- MySQL/InnoDB
- DapperCrudEngine
- QueryOptions
- FOR UPDATE / row locking
- Isolation levels
- Sistemas ECM/documentales criticos
- Migracion legacy VB -> C#
- Paridad funcional legacy
- Compensacion post-commit
- Observabilidad enterprise
- Pruebas E2E y carga ligera
- Documentacion tecnica audit-ready

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
## OBJETIVO GENERAL
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Optimizar el flujo:

```text
POST /api/gestor-documental/almacenamiento
```

reduciendo la contencion transaccional detectada en:

```text
transaction.identityReserve
transaction.lockSystem1
```

sin romper:

- reglas legacy de almacenamiento;
- asignacion de `PROXID`;
- calculo de `DISCO`;
- calculo de `NUMCARP`;
- calculo de `NUMPAG_CARP`;
- insercion en gabinete dinamico;
- inventario documental;
- expediente/unidad;
- indice electronico;
- workflow log;
- compensacion;
- contrato API;
- contrato frontend.

El objetivo no es quitar operaciones funcionales.

El objetivo es reducir el tiempo durante el cual la fila caliente de `system1` permanece bloqueada.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
## DIAGNOSTICO BASE
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Pruebas reales ejecutadas con el agente E2E sobre almacenamiento documental mostraron:

### Carga 20 usuarios

```text
users=20
iterations=3
requests=300
passed=300
failed=0
timeouts=0
```

Hallazgos:

```text
POST /api/gestor-documental/almacenamiento p95 = 940 ms
transaction.identityReserve p95 = 538 ms
transaction.lockSystem1 p95 = 535 ms
orchestrator.physical p95 = 47 ms
xmlIndice.total p95 = 39 ms
```

### Carga 50 usuarios

```text
users=50
iterations=3
requests=750
passed=750
failed=0
timeouts=0
```

Hallazgos:

```text
POST /api/gestor-documental/almacenamiento p95 = 1845 ms
transaction.identityReserve p95 = 1362 ms
transaction.lockSystem1 p95 = 1354 ms
orchestrator.physical p95 = 54 ms
xmlIndice.total p95 = 39 ms
```

Conclusion:

- La API es funcionalmente estable.
- El cuello no esta en filesystem.
- El cuello no esta en XML.
- El cuello no esta en conteo PDF.
- El cuello dominante esta en la reserva transaccional de identidad.
- La fila `system1` del gabinete se comporta como fila caliente.
- El lock sobre `system1` escala mal bajo concurrencia sobre el mismo gabinete.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
## CONTEXTO TECNICO ACTUAL
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Tabla involucrada:

```sql
CREATE TABLE `system1` (
  `IDENTI` varchar(100) DEFAULT '0',
  `DISCO` int(11) DEFAULT '0',
  `PROXID` int(11) DEFAULT '0',
  `NOMBRE` varchar(128) NOT NULL DEFAULT '',
  `FECHA` varchar(100) NOT NULL DEFAULT '0000-00-00',
  `PAG` int(11) NOT NULL DEFAULT '0',
  `TAMDISC` varchar(100) NOT NULL DEFAULT '',
  `RUTBUSCA` varchar(100) DEFAULT '',
  `RUTALMA` varchar(100) DEFAULT '',
  `NUMCARP` int(11) NOT NULL DEFAULT '0',
  `TIPOGABINETE` varchar(100) DEFAULT NULL,
  `NUMPAG_CARP` int(11) NOT NULL DEFAULT '1',
  `INVENTARIO_DOCUMENTAL` int(11) NOT NULL DEFAULT '0',
  `APLICA_TRD` int(11) NOT NULL DEFAULT '0',
  `ASIGNA_UNIDAD` int(11) NOT NULL DEFAULT '0',
  `id_gabinete` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `UTIL_MIGRA_DOCUMENTO` int(11) NOT NULL DEFAULT '0',
  PRIMARY KEY (`id_gabinete`),
  UNIQUE KEY `NOMBRE` (`NOMBRE`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;
```

Archivos actuales relevantes:

```text
MiApp.Services\Service\GestorDocumental\AlmacenamientoDocumental\Transaction\StorageTransactionCoordinator.cs
MiApp.Services\Service\GestorDocumental\AlmacenamientoDocumental\Identity\StorageIdentityAllocator.cs
MiApp.Services\Service\GestorDocumental\AlmacenamientoDocumental\Identity\StorageIdentityPolicy.cs
MiApp.Repository\Repositorio\GestorDocumental\AlmacenamientoDocumental\SystemStorage\SystemStorageRepository.cs
MiApp.Repository\Repositorio\GestorDocumental\AlmacenamientoDocumental\Disk\StorageDiskQuotaRepository.cs
MiApp.Services\Service\GestorDocumental\AlmacenamientoDocumental\DocumentStorageOrchestrator.cs
MiApp.Services\Service\GestorDocumental\AlmacenamientoDocumental\Compensation\IStorageDbCompensationService.cs
MiApp.Repository\Repositorio\GestorDocumental\AlmacenamientoDocumental\Compensation\IStorageDbCompensationRepository.cs
```

Flujo actual simplificado:

```text
Controller
  -> UseCase
    -> Orchestrator
      -> Validation
      -> Metadata
      -> TransactionCoordinator
          -> BeginTransaction(IsolationLevel.Serializable)
          -> IdentityAllocator
              -> SELECT system1 WHERE nombre = @gabinete FOR UPDATE
              -> calcular identidad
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
      -> PhysicalPhase
      -> XML expediente
      -> Compensation si falla fisico post-commit
```

Problemas detectados:

1. `system1` se bloquea con `FOR UPDATE` al inicio de la transaccion.
2. La transaccion completa usa `IsolationLevel.Serializable`.
3. El lock de `system1` queda retenido hasta el `COMMIT`.
4. Despues de reservar identidad se ejecutan muchas operaciones dentro de la misma transaccion.
5. `disco_detalle` se bloquea dos veces:
   - una dentro de `StorageIdentityAllocator`;
   - otra dentro de `StorageTransactionCoordinator`.
6. La latencia crece proporcionalmente cuando varias peticiones usan el mismo `nombreGabinete`.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
## PRINCIPIO ARQUITECTONICO
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Separar la reserva de identidad en una transaccion corta.

La fila caliente `system1` debe permanecer bloqueada solo durante:

```text
leer estado actual -> calcular reserva -> actualizar system1/disco_detalle -> commit
```

No debe permanecer bloqueada durante:

- insert del gabinete dinamico;
- inventario documental;
- expediente/unidad;
- indice electronico;
- workflow log;
- fase fisica;
- XML;
- compensacion.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
## ARQUITECTURA OBJETIVO
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Nuevo flujo esperado:

```text
Controller
  -> UseCase
    -> Orchestrator
      -> Validation
      -> Metadata
      -> IdentityReservationCoordinator
          -> Begin short transaction
          -> Lock system1 by gabinete
          -> Calculate PROXID/DISCO/NUMCARP/NUMPAG_CARP
          -> Lock/update disco_detalle
          -> Update system1
          -> Commit immediate
      -> TransactionCoordinator
          -> Begin document transaction
          -> Insert gabinete dinamico using reserved identity
          -> Insert inventario
          -> Update expediente/unidad
          -> Insert indice electronico
          -> Insert workflow log
          -> Commit
      -> PhysicalPhase
      -> XML expediente
      -> Compensation si falla fase documental/fisica
```

Componentes sugeridos:

```text
IStorageIdentityReservationCoordinator
StorageIdentityReservationCoordinator
IStorageIdentityAllocator
StorageIdentityAllocator
ISystemStorageRepository
SystemStorageRepository
IStorageDiskQuotaRepository
StorageDiskQuotaRepository
StorageTransactionCoordinator
DocumentStorageOrchestrator
StorageDbCompensationService
```

Responsabilidades:

### `StorageIdentityReservationCoordinator`

- abrir conexion;
- abrir transaccion corta;
- invocar `StorageIdentityAllocator`;
- confirmar reserva;
- devolver `StorageIdentityReservationResult`;
- medir `identityReservation.total`;
- controlar errores de concurrencia;
- no insertar gabinete;
- no insertar inventario;
- no tocar filesystem;
- no tocar XML.

### `StorageIdentityAllocator`

- mantener calculo legacy;
- bloquear `system1`;
- calcular `PROXID`;
- calcular `NUMCARP`;
- calcular `NUMPAG_CARP`;
- validar capacidad de disco;
- actualizar `system1`;
- actualizar `disco_detalle`;
- no duplicar lock de `disco_detalle` fuera de esta reserva.

### `StorageTransactionCoordinator`

- recibir una identidad ya reservada;
- no volver a reservar `PROXID`;
- no volver a bloquear `system1`;
- no volver a bloquear `disco_detalle` para la misma actualizacion;
- persistir datos documentales;
- manejar rollback de sus propias operaciones.

### `StorageDbCompensationService`

- compensar fallos posteriores a reserva;
- eliminar/inactivar registros documentales si aplica;
- revertir impacto en `disco_detalle` solo si la politica lo permite y es seguro;
- NO decrementar `PROXID` salvo decision explicita y probada.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
## POLITICA OFICIAL DE PROXID
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Definir y documentar explicitamente:

```text
PROXID es monotonicamente creciente.
PROXID no se revierte ante fallo posterior a la reserva.
Pueden existir saltos si falla una operacion despues de reservar identidad.
```

Justificacion:

- evita reuso de identificadores;
- reduce riesgo de colision;
- simplifica concurrencia;
- alinea con sistemas de secuencia;
- permite transaccion corta de identidad.

Requisito obligatorio:

- documentar impacto operativo;
- documentar que saltos no implican perdida documental;
- documentar como auditar por `requestId`;
- documentar como identificar reservas compensadas.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
## RESTRICCIONES OBLIGATORIAS
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

NO romper:

- endpoint actual;
- request actual;
- response actual;
- `AppResponses`;
- `meta.status`;
- frontend;
- feature flag `StorageEngineV2`;
- reglas legacy;
- flujo de compensacion;
- logs actuales `StoragePerf`;
- pruebas E2E existentes;
- scripts del agente E2E.

PROHIBIDO:

- SQL concatenado inseguro;
- bypass de `DapperCrudEngine` salvo aprobacion documentada;
- reuso de `PROXID` ante rollback posterior;
- filesystem dentro de transaccion DB;
- XML dentro de transaccion DB;
- duplicar repositorios sin razon;
- quitar reglas funcionales para mejorar performance;
- exponer rutas fisicas;
- exponer SQL interno en response;
- exponer stacktrace en response;
- reducir aislamiento sin pruebas de concurrencia.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
## USO DE DAPPERCRUDENGINE / QUERYOPTIONS
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Todo acceso DB nuevo debe usar:

- `DapperCrudEngine`;
- `QueryOptions`;
- transacciones explicitas cuando aplique.

Si se requiere una operacion atomica que `DapperCrudEngine` no soporta de forma segura, se debe:

1. documentar limitacion tecnica;
2. proponer extension reusable del engine;
3. agregar pruebas del engine;
4. evitar SQL ad hoc disperso.

Ejemplo de mejora permitida si se implementa en el engine:

```text
UpdateReturning / AtomicIncrement
```

para casos controlados como:

```text
PROXID = PROXID + 1
```

No implementarla directamente en servicios sin abstraccion.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
## AISLAMIENTO TRANSACCIONAL
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Analizar y justificar el aislamiento de cada fase:

### Reserva de identidad

Opciones:

- `ReadCommitted` + `FOR UPDATE`;
- `RepeatableRead` + `FOR UPDATE`;
- mantener `Serializable` solo si se demuestra necesario.

Debe validarse:

- no duplicar `PROXID`;
- no duplicar `ID`;
- no corromper `NUMCARP`;
- no corromper `NUMPAG_CARP`;
- no perder incremento de `disco_detalle`;
- no deadlocks recurrentes.

### Persistencia documental

Puede mantener aislamiento actual inicialmente si reduce riesgo.

No cambiar todo al mismo tiempo si no es necesario.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
## REQUERIMIENTO 1 - RESERVA CORTA DE IDENTIDAD
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Implementar:

```text
IStorageIdentityReservationCoordinator
StorageIdentityReservationCoordinator
```

Debe:

- abrir conexion con `IDbConnectionFactory`;
- abrir transaccion corta;
- llamar a `IStorageIdentityAllocator.ReserveAsync`;
- confirmar inmediatamente;
- retornar `StorageIdentityReservationResult`;
- registrar logs `StoragePerf`;
- manejar rollback local si falla;
- propagar error controlado.

Stages obligatorios:

```text
identityReservation.total
identityReservation.openConnection
identityReservation.begin
identityReservation.reserve
identityReservation.commit
identityReservation.rollback
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
## REQUERIMIENTO 2 - ELIMINAR DOBLE LOCK DE DISCO_DETALLE
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Actualmente:

- `StorageIdentityAllocator` bloquea `disco_detalle`;
- `StorageTransactionCoordinator` vuelve a bloquear `disco_detalle`;
- luego actualiza uso.

Objetivo:

- dejar el lock/update de `disco_detalle` en una sola fase;
- preferiblemente dentro de la reserva corta;
- eliminar repeticion del segundo lock si ya no aplica.

Validar:

- `NUMERO_IMAGENES`;
- `NUMPAG_CARP`;
- capacidad del disco;
- rotacion de carpeta;
- rollback ante error en reserva.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
## REQUERIMIENTO 3 - ADAPTAR TRANSACTION COORDINATOR
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Modificar `StorageTransactionCoordinator` para operar con identidad reservada.

Debe:

- recibir `StorageIdentityReservationResult`;
- no invocar `IStorageIdentityAllocator.ReserveAsync`;
- no bloquear `system1`;
- no actualizar `system1`;
- no volver a bloquear `disco_detalle` para la misma reserva;
- mantener inserciones documentales;
- mantener rollback de fase documental;
- mantener resultado `StorageTransactionResult`.

No debe:

- cambiar contrato API;
- mover filesystem dentro de DB;
- mover XML dentro de DB;
- perder trazabilidad de `idAlmacen`.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
## REQUERIMIENTO 4 - COMPENSACION POST-RESERVA
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Si falla despues de reservar identidad:

- no reutilizar `PROXID`;
- compensar registros documentales creados si existen;
- revertir `disco_detalle` solo si es seguro y no pisa operaciones posteriores;
- registrar auditoria;
- retornar error normalizado existente.

Casos:

1. Falla reserva antes de commit:
   - rollback reserva;
   - no hay `idAlmacen` oficial.

2. Falla transaccion documental despues de reserva:
   - `PROXID` queda reservado;
   - registros documentales deben quedar rollback;
   - revisar si `disco_detalle` debe compensarse.

3. Falla fase fisica despues de DB:
   - usar compensacion existente;
   - no revertir `PROXID`;
   - registrar estado tecnico.

4. Falla compensacion:
   - error controlado;
   - auditoria;
   - soporte manual por `requestId`.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
## REQUERIMIENTO 5 - OBSERVABILIDAD
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Mantener y extender logs `StoragePerf`.

Campos obligatorios:

- `requestId`
- `stage`
- `durationMs`
- `nombreGabinete`
- `usuarioId`
- `idAlmacen`
- `idExpediente`
- `disco`
- `carpeta`

Stages nuevos:

```text
identityReservation.total
identityReservation.openConnection
identityReservation.begin
identityReservation.lockSystem1
identityReservation.lockDiskQuota
identityReservation.updateSystem1
identityReservation.updateDiskQuota
identityReservation.commit
documentTransaction.total
documentTransaction.insertGabinete
documentTransaction.insertInventario
documentTransaction.expedienteUnidad
documentTransaction.indiceElectronico
documentTransaction.workflowLog
```

Mantener compatibilidad con stages anteriores o documentar renombre.

Debe poder compararse:

```text
antes:
transaction.lockSystem1 p95 = 1354 ms

despues:
identityReservation.total p95 esperado < 300 ms
```

El umbral exacto debe definirse con evidencia, no hardcodearse como criterio absoluto.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
## REQUERIMIENTO 6 - PRUEBAS UNITARIAS
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Cubrir:

1. reserva exitosa;
2. `system1` inexistente;
3. `PROXID` invalido;
4. `DISCO` invalido;
5. `NUMCARP` invalido;
6. `NUMPAG_CARP` invalido;
7. rotacion de carpeta;
8. sin rotacion de carpeta;
9. capacidad disco insuficiente;
10. rollback si falla update `system1`;
11. rollback si falla update `disco_detalle`;
12. no reusar `PROXID`;
13. `StorageTransactionCoordinator` no invoca reserva;
14. compensacion no decrementa `PROXID`;
15. logs incluyen `requestId`.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
## REQUERIMIENTO 7 - PRUEBAS DE INTEGRACION
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Con base real o Testcontainers/MySQL si aplica:

1. dos reservas concurrentes mismo gabinete generan IDs distintos;
2. diez reservas concurrentes mismo gabinete generan secuencia sin duplicados;
3. cincuenta reservas concurrentes mismo gabinete generan secuencia sin duplicados;
4. `NUMCARP` rota correctamente;
5. `NUMPAG_CARP` queda consistente;
6. `disco_detalle.NUMERO_IMAGENES` queda consistente;
7. rollback de reserva no deja cambios parciales;
8. fallo post-reserva no reutiliza `PROXID`;
9. fallo post-reserva deja auditoria/compensacion;
10. no hay deadlocks recurrentes.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
## REQUERIMIENTO 8 - PRUEBAS E2E / CONCURRENCIA
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Ejecutar antes y despues:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:load -- --target almacenamiento --input-file reports\...\inputs.json --users 20 --iterations 3 --allow-mutations
```

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:load -- --target almacenamiento --input-file reports\...\inputs.json --users 50 --iterations 3 --allow-mutations --force
```

Validar:

- `0` HTTP 500;
- `0` timeouts;
- `0` IDs duplicados;
- `0` inconsistencias de carpeta;
- `0` inconsistencias de paginas;
- `0` errores de compensacion no controlados;
- mejora p95 en `POST /api/gestor-documental/almacenamiento`;
- mejora p95 en `lockSystem1` o nuevo stage equivalente.

No exigir mejora artificial si el entorno local esta contaminado por otros procesos.

Debe reportarse:

- baseline anterior;
- resultado posterior;
- diferencia absoluta;
- diferencia porcentual;
- riesgos residuales.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
## REQUERIMIENTO 9 - DOCUMENTACION TECNICA
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Antes de crear documentación nueva, identificar la documentación técnica existente relacionada con almacenamiento documental, StorageEngineV2, observabilidad, performance, concurrencia, compensación, arquitectura final y runbooks.

Esta identificación es obligatoria y debe quedar registrada como parte del entregable.

Rutas mínimas a revisar:

```text
Docs/GestorDocumental/AlmacenamientoDocumental/
Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/
Docs/Architecture/Almacenamiento/
Docs/Architecture/Almacenamiento/Tiket/
Docs/Architecture/Almacenamiento/DeudaTecnica/
Docs/Architecture/AgentePruebasE2E/
openspec/changes/
openspec/changes/archive/
```

Archivos técnicos conocidos que deben evaluarse si existen:

```text
Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/SCRUM-233-Observabilidad-Performance-Almacenamiento.md
Docs/Architecture/AgentePruebasE2E/04-PROMPT-Observabilidad-Performance-Almacenamiento.md
Docs/Architecture/Almacenamiento/Tiket/PROMPT-11.md
Docs/Architecture/Almacenamiento/Tiket/PROMPT-12.md
Docs/Architecture/Almacenamiento/Tiket/PROMPT-13.md
Docs/Architecture/Almacenamiento/Tiket/PROMPT-14.md
Docs/Architecture/Almacenamiento/Tiket/PROMPT-15.md
Docs/Architecture/Almacenamiento/Tiket/PROMPT-16.md
Docs/Architecture/Almacenamiento/Tiket/PROMPT-17.md
Docs/Architecture/Almacenamiento/Tiket/PROMPT-18.md
Docs/Architecture/Almacenamiento/Tiket/PROMPT-19.md
Docs/Architecture/Almacenamiento/Tiket/PROMPT-20.md
Docs/Architecture/Almacenamiento/Tiket/PROMPT-21.md
Docs/Architecture/Almacenamiento/Tiket/PROMPT-22.md
Docs/Architecture/Almacenamiento/Tiket/PROMPT-23.md
Docs/Architecture/Almacenamiento/Tiket/PROMPT-24.md
```

Debe generarse una matriz de documentación revisada:

```text
Documento | Existe | Tema | Debe actualizarse | Cambio requerido | Estado
```

Reglas:

- actualizar documentos existentes cuando correspondan al mismo tema;
- evitar duplicar información en documentos nuevos si ya existe una fuente técnica vigente;
- si se crea un documento nuevo, enlazarlo desde los documentos existentes relacionados;
- si un documento queda obsoleto, marcarlo como reemplazado o complementado, no borrarlo sin aprobación;
- mantener trazabilidad con el SCRUM nuevo;
- conservar evidencia E2E previa y posterior;
- actualizar diagramas Mermaid si el flujo transaccional cambia;
- actualizar runbook si cambia la operación o diagnóstico;
- actualizar ADR si cambia una decisión arquitectónica;
- actualizar documentación del agente E2E si cambian comandos, métricas o criterios de carga.

Crear o actualizar documentación en:

```text
Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/
```

Archivos sugeridos:

```text
SCRUM-[ID]-Optimizacion-Reserva-Identidad-System1.md
SCRUM-[ID]-ADR-Politica-Proxid-No-Reversible.md
SCRUM-[ID]-Pruebas-Concurrencia-Reserva-Identidad.md
SCRUM-[ID]-Runbook-Contencion-System1.md
```

Contenido obligatorio:

- matriz de documentación existente revisada;
- diagnostico inicial;
- tablas de p95 antes/despues;
- diagrama flujo actual;
- diagrama flujo objetivo;
- politica `PROXID`;
- impacto en compensacion;
- impacto operativo de saltos de consecutivo;
- riesgos de concurrencia;
- rollback plan;
- queries/tablas involucradas;
- como auditar por `requestId`;
- como leer logs `StoragePerf`;
- criterios Go/No-Go.

Diagramas Mermaid obligatorios:

1. secuencia actual;
2. secuencia objetivo;
3. transacciones separadas;
4. estados ante fallo;
5. compensacion post-reserva.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
## REQUERIMIENTO 10 - OPEN SPEC / SCRUM
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear cambio OpenSpec:

```text
scrum-[ID]-optimizacion-reserva-identidad-system1
```

Debe incluir:

- `proposal.md`
- `design.md`
- `tasks.md`
- `specs/jira-scrum-[ID]/spec.md`
- `sync.md`

`tasks.md` debe separar:

1. diagnostico y baseline;
2. diseño transaccional;
3. implementacion reserva corta;
4. adaptacion coordinator;
5. compensacion;
6. observabilidad;
7. pruebas unitarias;
8. pruebas integracion;
9. pruebas E2E;
10. documentacion;
11. validacion final.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
## CRITERIOS DE ACEPTACION
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Aceptacion funcional:

- almacenamiento sigue exitoso;
- no cambia request;
- no cambia response;
- no cambia frontend;
- no cambia `AppResponses`;
- no se duplican IDs;
- no se corrompe `system1`;
- no se corrompe `disco_detalle`;
- no se rompe inventario;
- no se rompe expediente/unidad;
- no se rompe indice electronico;
- no se rompe workflow.

Aceptacion tecnica:

- reserva de identidad ocurre en transaccion corta;
- `system1` no queda bloqueado durante inserciones documentales;
- no hay doble lock innecesario de `disco_detalle`;
- aislamiento justificado;
- logs `StoragePerf` completos;
- compensacion documentada;
- `PROXID` no reversible documentado.

Aceptacion performance:

- prueba 20 usuarios sin errores;
- prueba 50 usuarios sin errores;
- p95 de etapa de reserva mejora frente al baseline;
- p95 del endpoint final no empeora;
- no aparecen deadlocks recurrentes.

Aceptacion documental:

- ADR creado;
- runbook creado;
- evidencia E2E registrada;
- riesgos residuales documentados.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
## RIESGOS A CONTROLAR
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Riesgos:

- saltos de `PROXID` sean interpretados como perdida documental;
- compensacion incompleta despues de reserva;
- reduccion de aislamiento genere duplicados;
- cambio rompa paridad legacy;
- tests locales no reproduzcan carga productiva;
- `DapperCrudEngine` no soporte una operacion atomica requerida.

Mitigaciones:

- ADR explicita de `PROXID`;
- pruebas concurrentes;
- validacion de unicidad;
- logs por `requestId`;
- feature flag si se introduce ruta nueva;
- rollback documentado;
- mantener ruta anterior disponible durante validacion si aplica.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
## BUILD / TEST OBLIGATORIO
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Ejecutar:

```powershell
dotnet build
```

Ejecutar pruebas focalizadas:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "Storage|Almacenamiento|Identity|Transaction|Compensation" -nologo
```

Ejecutar E2E:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:load -- --target almacenamiento --input-file reports\...\inputs.json --users 20 --iterations 3 --allow-mutations
```

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:load -- --target almacenamiento --input-file reports\...\inputs.json --users 50 --iterations 3 --allow-mutations --force
```

Reportar:

- passed;
- failed;
- skipped;
- warnings relevantes;
- p95 antes/despues;
- riesgos residuales.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
## ENTREGABLES
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Codigo:

- nuevo coordinador de reserva corta;
- adaptacion de `StorageTransactionCoordinator`;
- eliminacion de doble lock `disco_detalle`;
- observabilidad actualizada;
- compensacion ajustada si aplica;
- DI actualizado;
- pruebas unitarias;
- pruebas integracion;
- pruebas E2E.

Documentacion:

- diseño final;
- ADR `PROXID`;
- runbook;
- evidencia E2E;
- matriz de riesgos;
- comparativo antes/despues.

Reporte final:

- archivos modificados;
- comandos ejecutados;
- resultados build/test;
- resultados E2E;
- tabla performance;
- decision Go/No-Go;
- riesgos residuales.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
## FUERA DE ALCANCE
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

No implementar en este ticket:

- colas/background workers;
- reescritura completa del StorageEngine;
- cambio de contrato frontend;
- cambio de payload;
- cambio de tabla `system1` salvo indice/ajuste menor justificado;
- tabla nueva de secuencias si la reserva corta resuelve el problema;
- OpenTelemetry obligatorio;
- cache distribuido;
- procesamiento asíncrono de documentos.

Tabla nueva de secuencias solo se evaluara si:

- la reserva corta no reduce suficiente la contencion;
- el negocio acepta migracion controlada;
- existe plan de paridad legacy.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
## INSTRUCCION FINAL
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Implementar una optimizacion transaccional segura para almacenamiento documental, basada en evidencia real de concurrencia, garantizando:

- reserva corta de identidad;
- menor contencion sobre `system1`;
- paridad legacy;
- `PROXID` monotonicamente creciente;
- no duplicidad de IDs;
- compensacion controlada;
- observabilidad completa;
- pruebas unitarias;
- pruebas integracion;
- pruebas E2E 20/50 usuarios;
- documentacion audit-ready;
- contrato API/frontend intacto.

No cerrar el SCRUM si no existe evidencia comparativa antes/despues.

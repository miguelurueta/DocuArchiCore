# SCRUM-422: pruebas y prerrequisitos

Estado vigente al 2026-10-21: POST de cierre implementado localmente en ramas satélite, con pruebas focales ejecutadas. G-07 está aprobado según `openspec/changes/scrum-422-implementacion-cerrar-radicado/g07-approval.md`. Las secciones previas a la implementación se conservan como evidencia histórica.

## Implementación y pruebas actuales

Se implementaron contratos, matriz de política compartida, gate de topología, persistencia transaccional, servicio, catálogo de errores, controlador y DI modular. El motor transaccional conserva la causa en una propiedad interna sin ampliar su JSON público. El GET solo añade CommandUri a CloseRadication y conserva sus ramas Workflow.

Corrida vigente `scrum422-verified.trx`: **27 aprobadas, 0 fallidas, 0 omitidas**. Evidencia portable: [implementation-tests.json](evidencias/implementation-tests.json). Incluye regresión de política, OpenAPI/DI, HTTP serializado en Production, validaciones, sanitización y correlación; también el gate de esquema y permisos en la base configurada, con consultas de lectura y rollback sin escrituras.

MySQL 5.7 desechable comprueba cierre, replay, intención incompatible, acceso denegado, concurrencia, bloqueo de configuración, usuario SQL con permisos insuficientes y rechazo de MyISAM. La prueba de desconexión real del proveedor después del UPDATE recorre repositorio, servicio y HTTP: conserva la causa principal y el diagnóstico de rollback fallido; comprueba posteriormente que no quedaron cierre, reserva ni auditoría. Las pruebas HTTP de contrato que usan un doble de persistencia están identificadas en el código. Estos resultados no equivalen a cerrar un radicado real de negocio mediante login.

Runner agregado: `npm.cmd --prefix Tools/e2e-agent run e2e:scrum422`. Su archivo pasó `node --check` y el E2E real terminó con **1 aprobada, 0 fallidas, 0 omitidas** para el radicado **2600576700077**, estado **252**, cuenta **LUZ.AGUILERA** (Gestión 141 → Radicación 27). Reutiliza login, config, HTTP y consultas MySQL existentes; no crea clones ni borra registros. Requiere opt-in `RUN_SCRUM422_LIVE_E2E=1`, `SCRUM422_STATE_ID`, `SCRUM422_AUTHORIZED_USER_ID`, `SCRUM422_AUTHORIZED_BASE_URL`, `SCRUM422_AUTHORIZED_ALIAS`, `SCRUM422_AUTHORIZED_DATABASE` y `E2E_CONFIG`. Verifica huella de todas las columnas del estado excepto estado, auditoría, COMPLETED, replay y conflicto de una nueva intención, conservando el resultado para revisión.

Evidencia E2E: [live-e2e-radicado-2600576700077.json](evidencias/live-e2e-radicado-2600576700077.json). Se verificaron HTTP 401 sin autenticación, GET 200 con CloseRadication, cierre 200, replay 200 y nueva intención 409. Persistencia final: estado 2, una intención COMPLETED y una auditoría (AuditId 1); RequestId de auditoría coincide con la respuesta y los logs. La huella de las demás columnas permaneció idéntica. Se conservaron los registros y se detuvo la instancia local de prueba. Duración del test: 140.6 segundos. Esta corrida usa la API real en Development y MySQL configurado; las pruebas independientes anteriores acreditan HTTP de errores en Production. No se probó React ni se certifica MySQL 5.1.

Revisión ERR-01..08 aprobada y satélites publicados/mergeados con CI aprobado. Pendientes la integración final del coordinador y el archivo; ver 10-Integracion.md.

## Estado vigente: alineación real ejecutada

El 2026-10-21 a las 15:25 UTC, tras la instrucción explícita del usuario «ejecuta los cambios en mysql», se aplicaron los dos ALTER sobre la misma base de Radicación inspeccionada. Resultado: **passed**. Se eliminaron `fecha_expiracion`, `IX_ra_cierre_idem_expiracion` y `detalle`. Las dos tablas tenían 0 filas antes y después. Se compararon todas las columnas e índices antes/después, excluyendo únicamente los objetos retirados, y se comprobó que la FK se conservó exactamente.

Evidencia: [schema-alignment-execution.json](evidencias/schema-alignment-execution.json). Respaldo local de los dos `SHOW CREATE TABLE`: `.tmp/scrum422-schema-backup-20261021-102454/`; hashes registrados en la evidencia. Se comprobaron tablas vacías bajo LOCK TABLES y no se detectaron triggers dependientes ni eventos visibles que referenciaran las tablas de cierre. No se modificaron radicados.

La diferencia de esquema documentada más abajo queda resuelta; `schema-observed.json` conserva la observación **anterior** para trazabilidad. No volver a ejecutar los ALTER sobre esta base ya alineada. La implementación y las pruebas runtime indicadas arriba ya se ejecutaron; la alineación no constituye aprobación E2E.

## Ejecuciones comprobadas

| Alcance | Resultado | Límite de la evidencia |
|---|---|---|
| Línea base `RadicationCompletionPolicy` | 17 aprobadas, 0 fallidas, 0 omitidas | Comportamiento existente antes de agregar el POST. |
| DDL aprobado en MySQL 5.7 desechable | 1 aprobada, 0 fallidas, 0 omitidas | Doble ejecución, InnoDB, unicidad de intención/auditoría, rechazo de auditoría huérfana y rollback de ambas tablas nuevas. No prueba la transacción del comando ni el esquema de una instalación. |
| OpenSpec estricto | Válido | Valida artefactos, no implementación. |

Resultados sanitizados: [preimplementation-tests.json](evidencias/preimplementation-tests.json). Los hashes corresponden a los TRX locales indicados en los comandos. La compilación del proyecto y dependencias ocurrió al ejecutar las pruebas; existen advertencias previas de compilación/analyzers. No se declara compilación de una API de cierre todavía inexistente.

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~RadicationCompletionPolicy" --logger "trx;LogFileName=scrum422-baseline.trx" --results-directory .tmp/scrum422-baseline
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~CloseRadicationSchemaMySqlTests" --logger "trx;LogFileName=scrum422-schema.trx" --results-directory .tmp/scrum422-schema
openspec.cmd validate scrum-422-implementacion-cerrar-radicado --strict
```

## Infraestructura reutilizada

Inventario ejecutado mediante `npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope scrum-422 --format json`; salida local `.tmp/scrum422-e2e-inventory.json`.

- Proyecto existente `tests/TramiteDiasVencimiento.Tests`, Dapper, MySql.Data y Testcontainers.MySql. Se reutilizó DockerRequiredFact; la ejecución comprobada no fue omitida.
- El DDL se enlaza desde su fuente aprobada en el csproj; no se mantiene una segunda copia divergente.
- Runner vivo de referencia: `Tools/e2e-agent/test/scrum417RadicationWorkflowPolicy.live.e2e.test.js`. Sus módulos de autenticación, HTTP, configuración y consulta MySQL son reutilizables; su escenario de Workflow no demuestra cierre de Radicación.
- Decisión: pruebas MySQL aisladas para persistencia y concurrencia; escenario HTTP específico de cierre sobre la infraestructura existente para GET/POST/replay/autorización. No ejecutar automáticamente otros flujos Workflow ni pruebas de carga.

## Pendientes antes de modificar código funcional

### Exploración adicional solicitada: reutilización de E2E con registros reales

Revisión estática del repositorio y reportes existentes, 2026-10-21. No se ejecutaron cierres ni se consultó la base viva durante esta exploración.

| Fuente existente | Evidencia y utilidad | Adaptación a SCRUM-422 |
|---|---|---|
| `Tools/e2e-agent/test/scrum427ExpedienteLifecycle.live.e2e.test.js` | HTTP autenticado, comprobación SQL de registros persistidos, vínculo entre cuenta/alias/base autorizados, IDs creados y snapshots. El reporte local `SCRUM427-1792527972160-60837e/summary.json` registra passed, 9 IDs creados y 84 solicitudes HTTP. Es evidencia histórica, no reverificación actual de esos registros. | Reutilizar autenticación, controles de ambiente y comprobación SQL; sustituir las aserciones de expedientes por estado, idempotencia y auditoría de Radicación. Conservar IDs/resultados revisables. |
| `Tools/e2e-agent/test/scrum417RadicationWorkflowPolicy.live.e2e.test.js` | Consulta real de política; obtiene relación Gestion/Radicacion y selecciona candidatos desde persistencia. | Reutilizar la consulta de propietario y GET. Su selección es módulo 2 y exige Workflow; para cierre corresponde módulo 3 sin dependencia Workflow. No reutilizar el fallback de clonación y limpieza. |
| `Tools/e2e-agent/test/scrum418ManagedDestinationCompletion.live.e2e.test.js`, caso `E2E real destructiva` | Recibe un radicado de prueba explícito; ejecuta el flujo HTTP y comprueba persistencia/replay. La documentación distingue corridas válidas de una corrida invalidada por preparar estados mediante SQL. | Reutilizar el patrón de registro real indicado y verificaciones posteriores. No ejecutar su cierre Workflow ni trasladar sus modificaciones de negocio. |
| `Tools/e2e-agent/src/workflowLiveFixtures.js` y escenarios SCRUM-421 | Helpers de conexión por alias, consultas y HTTP; escenarios de concurrencia/fallos con MySQL real. | Reutilizar primitivas pertinentes. Las funciones de clonación, DML, limpieza y cambios de identidad/grupos no corresponden al recorrido revisable de un radicado real. Las pruebas destructivas de fallos requieren datos separados. |

Infraestructura común ya disponible: `src/auth.js`, `src/config.js`, `src/httpClient.js`, `src/utils.js`, `src/masking.js` y `src/mysqlQuery.ps1`. No es necesario construir otro cliente HTTP ni otro mecanismo de login. `queryRows` por sí solo no restringe SQL a lectura; conservar el control SELECT del runner SCRUM-427 y filtrar evidencia para evitar datos sensibles.

Recorrido de aceptación requerido por el usuario: seleccionar un radicado real de prueba módulo 3, verificar propietario/estado/configuración y tomar snapshot; consultar GET; ejecutar POST de cierre; volver a consultar por API disponible y SQL; comprobar estado 2, auditoría única e idempotencia COMPLETED; repetir la misma petición y comprobar replay sin nuevas escrituras. Registrar ID de estado, identificador de radicado, AuditId, RequestId y resultados de aserciones sanitizados para revisión manual. Conservar el cierre, auditoría e idempotencia; no reabrir ni limpiar esos registros para simular reversibilidad.

El número visible de radicado no sustituye `idEstadoRadicado`: resolver y comprobar la relación exacta antes del POST. No seleccionar automáticamente cualquier pendiente para cerrarlo. Si no hay un registro de prueba adecuado, reportar la precondición faltante; no convertir silenciosamente la prueba en una clonación SQL.

Conclusión: existen runners reutilizables con HTTP/MySQL reales y evidencia histórica de persistencia. No se encontró un E2E específico del nuevo POST `/cierre`; debe adaptarse el escenario usando la infraestructura anterior. Los reportes anteriores no acreditan SCRUM-422 ni autorizan reutilizar cuentas/registros de otros tickets para nuevas mutaciones.

Actualización posterior: se reutilizó la conexión de Radicación del appsettings Development de la API y `workflowLiveFixtures`/`mysqlQuery.ps1` para consultar exclusivamente metadatos. Evidencia: [schema-observed.json](evidencias/schema-observed.json). No se efectuó login, cierre, creación de registros ni DDL en la base real.

Las cinco tablas inspeccionadas son InnoDB. Se observaron las PK e índices aprobados y la FK auditoría → idempotencia. Sin embargo, hay tres incompatibilidades expresas con el prompt:

| Objeto observado | Diferencia | Consecuencia |
|---|---|---|
| Idempotencia `fecha_expiracion DATETIME NOT NULL`, sin default | El contrato no contiene expiración. | El INSERT canónico no proporciona esa columna; es incompatible y puede fallar bajo modo estricto. No inventar una fecha para sortear el problema. |
| `IX_ra_cierre_idem_expiracion (estado, fecha_expiracion)` | Índice de expiración excluido por el contrato. | Requiere revisar dependencias y alinear el esquema; su existencia no demuestra que haya un proceso de limpieza activo. |
| Auditoría `detalle LONGTEXT NULL` | El contrato prohíbe campos libres de auditoría. | Requiere alineación explícita; no registrar payload ni diagnósticos arbitrarios allí. |

El chequeo reutilizable `node Tools/e2e-agent/src/scrum422SchemaPreflight.js` requiere `SCRUM422_RADICACION_ALIAS` en el proceso y devuelve estado `blocked` con exit 1 ante estas diferencias; no imprime conexión, alias o contenido documental. No es el topology gate runtime ni una prueba E2E. Exit 2 significa fallo de la inspección, y ausencia de esos hallazgos no acredita todos los permisos/locks.

Estado histórico previo a la autorización: propuesta [02-Alineacion-Esquema-Pendiente.sql](02-Alineacion-Esquema-Pendiente.sql), posteriormente ejecutada según la evidencia vigente de arriba. Incluye las eliminaciones de las dos columnas y del índice sobrante, con prerrequisitos de respaldo, preservación, revisión de dependencias y autorización del ambiente. MySQL hace commit implícito del DDL: no prometer rollback. El prompt aprobado exige compatibilidad antes de modificar código funcional; este es ahora el bloqueo concreto, en lugar de falta de exploración del esquema.

Verificación adicional: consultas `COUNT(*)` reales devolvieron **0 filas en idempotencia y 0 en auditoría**. Es una observación puntual, no una garantía contra escrituras posteriores; repetir el conteo bajo la ventana de cambio autorizada. No se leyó contenido de filas.

La propuesta se ejecutó únicamente en MySQL 5.7 desechable, reproduciendo primero las tres diferencias observadas. La prueba comprobó eliminación de columnas sobrantes, inserción canónica sin expiración, inserción de auditoría y rechazo de intención duplicada: **1 aprobada, 0 fallidas, 0 omitidas**. Resultado y hashes: [alignment-test.json](evidencias/alignment-test.json). Comando: `dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~CloseRadicationSchemaMySqlTests" --logger "trx;LogFileName=scrum422-alignment.trx" --results-directory .tmp/scrum422-alignment`.

Tablas identificadas en código: `ra_rad_estados_modulo_radicacion`, `tipo_doc_entrante`, `remit_dest_interno`, `ra_cierre_radicacion_idempotencia` y `ra_cierre_radicacion_auditoria`. La revisión final debe confirmar cualquier dependencia adicional. Verificar motores, claves, tipos, nulabilidad, permisos efectivos y capacidad de bloqueo hasta commit. No inventar sus tipos a partir de modelos C# ni convertir MyISAM automáticamente.

La prueba ejecutada usa MySQL 5.7, disponible localmente. No acredita ejecución en MySQL 5.1: esa compatibilidad sigue pendiente de validación en el motor objetivo.

## Lista histórica de aceptación del comando

- Cierre 0 a 2, sin dependencia de IdTareaWorkflow y con una auditoría durable.
- Replay autorizado después del cierre, hash incompatible y estado 2 sin replay.
- Concurrencia entre dos solicitudes y cambios concurrentes de propietario/configuración.
- Rechazo previo a escritura ante tablas no transaccionales o topología incompatible.
- Fallo posterior al UPDATE y rollback completo, incluida reserva; preservar causa principal ante rollback fallido.
- HTTP serializado en Production, diagnósticos sanitizados y correlación con logs; ERR-01..08 con evidencia real.
- OpenAPI real, resolución completa de DI y regresión del GET/consumidor.
- E2E HTTP autenticado en ambiente local/QA con cuenta y radicados de prueba identificados. La pregunta al usuario sobre ese ambiente y fixtures permanece pendiente; no usar registros productivos.

No se acredita integración habilitada, E2E aprobada, revisión arquitectónica final, publicación ni cierre del SCRUM con estos resultados previos.

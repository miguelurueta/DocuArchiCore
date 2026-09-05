# Pruebas y evidencia

Las pruebas unitarias focales cubren mapeo server-bound, servicio, catálogo de errores,
controller, DI, topología, UoW, idempotencia, CAS, sucesora, actualización DA y auditoría.
La ejecución focal más reciente aprobó 52 pruebas sin fallos; el merge temporal y sólo de
lectura de SCRUM-376 usado para compilar los conectores se abortó siempre al final.

## G-01

Confirmado físicamente el 2026-09-05: WF y Radicación usaron dos esquemas descartables
del mismo endpoint mediante una sola `MySqlConnection`. Un fallo inducido después de la
actualización de Radicación ejecutó `ROLLBACK` y las lecturas posteriores comprobaron cero
efectos en tarea, sucesora, Radicación, auditoría e idempotencia.

## G-04

La fixture verificó reserva, hash, resultado canónico, replay sin segunda transición y
concurrencia con dos claves distintas dejando exactamente una transición confirmada.

## Fixture MySQL descartable preparada

### Smoke SQL Server 2022

El smoke fixture `WorkflowTerminationSqlServerSmokeTests.SqlServer2022ContainerAcceptsConnection`
se ejecutó el 2026-09-02 contra `mcr.microsoft.com/mssql/server:2022-latest` usando
`Microsoft.Data.SqlClient`. Resultado: 1 aprobada, 0 fallidas, 0 omitidas. Validó
arranque del contenedor, apertura de conexión y `SELECT 1`; no constituye todavía
evidencia G-01/G-04 del flujo de terminación.

### Evidencia física SQL Server 2022 — 2026-09-05

`WorkflowTerminationSqlServerIntegrationTests` creó una base descartable con namespaces
`wf` y `da` y ejecutó los stores productivos DapperCrud dentro de una sola
`SqlConnection`/`SqlTransaction`. La prueba integral aprobó commit, replay, rollback
inducido posterior a Radicación y concurrencia con una sola transición confirmada.
Resultado: 1 aprobada, 0 fallidas y 0 omitidas.

La batería conjunta MySQL/SQL Server aprobó 4/4. Evidencia:
`TestResults/SCRUM-377-MultiEngine/scrum377-multiengine.trx`.

`tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/WorkflowTerminationMySqlIntegrationTests.cs`
crea mediante Testcontainers un MySQL 8 aislado con los esquemas efímeros
`scrum377_wf` y `scrum377_da`. No lee aliases, cadenas ni tablas del ambiente de la
aplicación. El fixture contiene DDL mínima y datos sintéticos para ejecutar:

- commit conjunto de cierre WF, sucesora, DA, auditoría e idempotencia;
- replay de la misma intención sin una segunda transición;
- fallo inducido después de actualizar WF y DA, seguido de `ROLLBACK` con aserciones en
  ambas bases;
- carrera de dos claves distintas con una sola transición confirmada.

El archivo compiló el 2026-09-02 dentro de la reconstrucción temporal con SCRUM-376.
Con autorización explícita se ejecutó:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-build --filter "FullyQualifiedName~WorkflowTerminationMySqlIntegrationTests"
```

La ejecución histórica del 2026-09-02 quedó omitida porque el daemon no estaba disponible.
La repetición del 2026-09-05 sí creó la fixture y su resultado vigente se registra abajo.

## Inventario E2E seguro

Se ejecutó `npm.cmd --prefix Tools/e2e-agent/ run e2e:inventory -- --scope scrum-377
--format json` en modo local de sólo lectura, sin login ni escrituras. El inventario
encontró seis documentos relacionados y ninguna cobertura E2E específica para SCRUM-377;
por ello no se inició un runner ni se simuló una terminación de tarea. La cobertura real
de commit, rollback, replay y concurrencia queda cubierta por la fixture MySQL descartable;
el E2E HTTP completo continúa separado de esta evidencia de persistencia.

# Evidencia física MySQL — 2026-09-05

Se ejecutó la fixture descartable `WorkflowTerminationMySqlIntegrationTests` sobre
Docker 28.5.1. Resultado: 3 aprobadas, 0 fallidas y 0 omitidas. Se comprobaron commit y
replay canónico, rollback después de actualizar Radicación, y concurrencia con dos claves
distintas dejando una sola transición confirmada. La evidencia TRX local está en
`TestResults/SCRUM-377-MySql/scrum377-mysql-fixed.trx` y no contiene secretos ni datos de
negocio.

La ejecución inicial reveló que `information_schema.table_privileges` no representa por
sí sola grants globales o de esquema. El lector de metadata fue corregido para combinar
`table_privileges`, `schema_privileges` y `user_privileges`; la repetición aprobó 3/3.

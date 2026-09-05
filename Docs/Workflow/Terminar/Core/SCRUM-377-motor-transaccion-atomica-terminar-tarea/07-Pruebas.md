# Pruebas end-to-end y de integración

## Matriz de verificación

| Escenario | Nivel | Resultado / estado |
|---|---|---|
| Request y mapeo ligados a servidor | Unitario | Aprobado: no acepta usuario, ruta, destino ni decisión de consistencia del cliente. |
| Rechazos funcionales | Unitario | Aprobado: 400, 403, 404, 409, 422, 500 y 503 no invocan escrituras no permitidas. |
| Una conexión y rollback | Unitario de UoW | Aprobado con dobles de prueba: todos los stores reciben la misma conexión y transacción. |
| CAS, sucesora, DA, auditoría e idempotencia | Unitario de repositorio | Aprobado para éxito, conteo inesperado y rollback. |
| HTTP y composición DI | Contract/DI | Aprobado: `AppResponses<T>`, header obligatorio y `AddWorkflowTerminar`. |
| Inventario E2E | Lectura local | Ejecutado sin login ni escritura; no encontró cobertura específica de SCRUM-377. |
| Commit, replay y concurrencia reales | Fixture MySQL | Pendiente de una fixture descartable autorizada; no ejecutar sobre datos de negocio. |

## Comando focal ejecutado

La batería focal más reciente aprobó 52 pruebas, sin fallos, con
`dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore`
y filtro de terminación. El prerequisito de conectores SCRUM-376 se integró de forma
temporal para compilar y se revirtió antes de terminar la ejecución.

La compilación reproducible del mismo proyecto de pruebas (`dotnet build ... --no-restore`)
construyó Abstractions, DTOs, Models, Repository, Services, API y el proyecto de pruebas
en 5,72 s, con 0 errores. Se conservaron las 72 advertencias preexistentes de nulabilidad
y la alerta `NU1903` del paquete `Microsoft.OpenApi` 2.3.0; no se ocultaron ni se
convirtieron en una aprobación de remediación de dependencias ajenas a SCRUM-377.

## Evidencia

La ejecución temporal de SCRUM-376 se abortó tanto después del build como después de las
pruebas; el repositorio volvió a `scrum-377-motor-transaccion-atomica` sin archivos
pendientes. El inventario E2E se ejecutó con
`npm.cmd --prefix Tools/e2e-agent/ run e2e:inventory -- --scope scrum-377 --format json`:
modo local de sólo lectura, seis documentos hallados y cero escenario específico. No se
simuló login ni se escribieron filas.

Después de incorporar el filtro de tarea seleccionada al lock/CAS, la prueba focal de
`WorkflowTaskTransitionRepositoryTests` y `CompleteWorkflowTaskServiceTests` aprobó
10/10. Compiló con el prerrequisito SCRUM-376 temporal, que se abortó al finalizar; la
validación física de una tarea no seleccionada queda incluida en la fixture pendiente.

## G-01 y G-04

La validación real pendiente requiere una sola `MySqlConnection` contra una fixture
aislada con esquemas WF y DA, filas desechables, `ROLLBACK` y consultas posteriores que
demuestren cero efectos. También debe probar reintento compatible y conflicto concurrente
de `workflow_terminaciones_idempotencia`. La metadata y la DDL no sustituyen esta prueba.

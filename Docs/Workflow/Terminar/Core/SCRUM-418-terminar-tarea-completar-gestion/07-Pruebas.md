# Pruebas

## Build

Comando: `dotnet build` en orden Models → DTOs → Repository → Services → Api → Core tests. Resultado: exit code 0 en todos los proyectos; warnings NU1900/NU1510 no bloqueantes.

## Unitarias y regresión

Comando: `dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore -p:SatelliteRoot=... --filter "FullyQualifiedName~ManagedDestination|FullyQualifiedName~CompleteWorkflowTask|FullyQualifiedName~WorkflowTerminationPreparation|FullyQualifiedName~RegistrarRadicacionEntrante|FullyQualifiedName~ValidaDimensionCampos"`.

Resultado: 184 aprobadas, 0 fallidas, 0 omitidas.

## E2E real

Ruta del agente E2E: `Tools/e2e-agent/test/scrum418ManagedDestinationCompletion.live.e2e.test.js`.

Comando: definir `RUN_SCRUM418_REAL_RADICADO_E2E=1`, `E2E_BASE_URL=http://localhost:5022`, `E2E_SCRUM418_RADICADO=2600466700070` y ejecutar `npm.cmd --prefix Tools/e2e-agent run e2e:scrum418`.

Escenario/datos: tarea `1008`, respuesta `726`, responsable interno `136`; preview, commit, replay y persistencia MySQL real.

Resultado obtenido: 1 aprobada, 0 fallidas; sucesora `2636`, Workflow `139`, actividad `116`, grupo `63`, Radicación `2`, auditoría `158` y una asignación operacional.

Evidencia: `Evidencias/e2e-real.json` y `01-Evidencia-Y-Operacion.md`.

### Corrección forense posterior

La comparación con 49 transiciones legacy equivalentes detectó que la ejecución anterior dejó
`ESTADO_ACTIVIDA_MODULO_RAD = 1` en el estado origen cerrado; el histórico normaliza ese campo a
`0`. Se corrigió `DapperCrudWorkflowTaskTransitionStore.CloseAsync` para incluir la normalización
en el mismo `UPDATE` transaccional de cierre.

Validación ejecutada después de la corrección:

- Store focal: 6 aprobadas, 0 fallidas.
- Integración MySQL sobre esquemas desechables reales: 6 aprobadas, 0 fallidas; cubre commit,
  rollback, replay y concurrencia partiendo de marcador `1`.
- Regresión `Workflow.Terminar` sin las clases que requieren contenedor SQL Server: 331 aprobadas,
  0 fallidas.
- Contratos SQL Server sin contenedor: 7 aprobadas, 0 fallidas.
- Contrato del runner E2E: 1 aprobado; demuestra que marcador `1` hace fallar la evidencia.
- Integración SQL Server y smoke: no ejecutables porque Docker no está disponible.

El artefacto `Evidencias/e2e-real.json` corresponde a la ejecución previa al hallazgo y no demuestra
esta nueva invariante. Una nueva ejecución real requiere otro radicado abierto; `2600466700070` ya
está cerrado y su replay idempotente no vuelve a ejecutar la transición.

## Pruebas no ejecutadas y motivo

La consulta HTTP autenticada como `carolina.cruz` no se ejecutó porque su contraseña no está almacenada. Con `E2E_SCRUM418_DESTINATION_PASSWORD` el runner la exige; la cobertura alternativa obligatoria valida estado, usuario, actividad y fila operacional directamente en MySQL.

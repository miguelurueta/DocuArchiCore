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

## Pruebas no ejecutadas y motivo

La consulta HTTP autenticada como `carolina.cruz` no se ejecutó porque su contraseña no está almacenada. Con `E2E_SCRUM418_DESTINATION_PASSWORD` el runner la exige; la cobertura alternativa obligatoria valida estado, usuario, actividad y fila operacional directamente en MySQL.

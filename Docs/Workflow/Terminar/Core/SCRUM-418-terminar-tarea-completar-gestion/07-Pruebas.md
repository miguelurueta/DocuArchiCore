# Pruebas

## Build

Comando: `dotnet build` en orden Models → DTOs → Repository → Services → Api → Core tests. Resultado: exit code 0 en todos los proyectos; warnings NU1900/NU1510 no bloqueantes.

## Unitarias y regresión

Comando: `dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore -p:SatelliteRoot=... --filter "FullyQualifiedName~ManagedDestination|FullyQualifiedName~CompleteWorkflowTask|FullyQualifiedName~WorkflowTerminationPreparation|FullyQualifiedName~RegistrarRadicacionEntrante|FullyQualifiedName~ValidaDimensionCampos"`.

Resultado: 184 aprobadas, 0 fallidas, 0 omitidas.

## E2E real

Ruta del agente E2E: `Tools/e2e-agent/test/scrum418ManagedDestinationCompletion.live.e2e.test.js`.

Comando: definir `RUN_SCRUM418_REAL_RADICADO_E2E=1`, `FeatureFlags__RADICACION_TERMINATION_POLICY=true`, `E2E_BASE_URL=http://localhost:5023`, `E2E_SCRUM418_RADICADO=<RADICADO_NUEVO_INTACTO>` y ejecutar `npm.cmd --prefix Tools/e2e-agent run e2e:scrum418`.

La ejecución `2600466700071` fue invalidada: preparó por SQL la asignación y una respuesta ficticia,
por lo que no prueba el flujo productivo. El artefacto se conserva únicamente como evidencia forense.
La E2E válida está pendiente de un radicado nuevo e intacto.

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

La comparación integral vigente usa el radicado legacy funcional `2600466700072`. Esta reveló y
motivó las correcciones de vínculo ruta/tarea, propiedad de respuesta, hora local, duración inicial
y metadatos sin flujo. La regresión corregida aprobó 396 casos, con 0 fallos y 9 omisiones de
integraciones que requieren contenedor. El contrato del runner aprobó 2 casos y omitió las 2
ejecuciones live por no haberse suministrado un nuevo radicado.

## Pruebas no ejecutadas y motivo

La consulta HTTP autenticada como `carolina.cruz` no se ejecutó porque su contraseña no está almacenada. Con `E2E_SCRUM418_DESTINATION_PASSWORD` el runner la exige; la cobertura alternativa obligatoria valida estado, usuario, actividad y fila operacional directamente en MySQL.

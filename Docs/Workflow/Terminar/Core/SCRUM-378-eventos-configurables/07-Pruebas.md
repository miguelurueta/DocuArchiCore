# Pruebas

## Automatizadas ejecutadas

Comando focal:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~CompleteWorkflowTaskServiceTests|FullyQualifiedName~WorkflowEvent"
```

Resultado inicial: 33/33 pruebas correctas.

Revalidación focal posterior a aclarar que `Estado_evia_correo` representa notificación por correo y no requisito `response`:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~TransitionConnectorResolutionServiceTests|FullyQualifiedName~CompleteWorkflowTaskServiceTests|FullyQualifiedName~WorkflowEvent" --disable-build-servers -p:OutDir="D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\.tmp\scrum378-tests\"
```

Resultado: 38/38 pruebas correctas. Warnings preexistentes.

Revalidación focal posterior a corregir paridad legacy de transición normal para crear estado sucesor en la misma tarea:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~CompleteWorkflowTaskServiceTests|FullyQualifiedName~WorkflowTaskTransitionRepositoryTests|FullyQualifiedName~WorkflowSuccessorTaskRepositoryTests|FullyQualifiedName~WorkflowTerminationPreparationResolverTests|FullyQualifiedName~WorkflowTerminationMySqlIntegrationTests|FullyQualifiedName~WorkflowTerminationSqlServerIntegrationTests" --disable-build-servers -p:OutDir="D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\.tmp\scrum378-state-tests\"
```

Resultado: 27 pruebas correctas, 4 omitidas por integración real, 0 fallos. Warnings preexistentes.

Cobertura agregada:

- catálogo aprueba/rechaza por plugin/capacidad;
- `BeforeTransition` permite, veta, cancela y no abre transacción cuando veta;
- payload posterior mínimo sin secretos/conexiones;
- persistencia de intent posterior antes de completar idempotencia/commit;
- dispatcher marca éxito, retry sanitizado, dead-letter y propaga cancelación sin marcar el mensaje.
- cierre de estado actual con duraciones legacy e inserción del estado sucesor bajo el mismo `Inicio_Tareas_Workflow_id_Tarea`.
- documentación técnica SCRUM-378: existencia de diagramas requeridos, bloques PlantUML y referencias estructurales a clases/métodos/firmas reales mediante reflexión.

Prueba documental agregada:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~WorkflowTerminationDocumentationDiagramsTests"
```

Resultado ejecutado con salida aislada por bloqueo de binarios en `DocuArchi.Api/bin`:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~WorkflowTerminationDocumentationDiagramsTests" --disable-build-servers -p:OutDir="D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\.tmp\scrum378-doc-tests\"
```

Resultado: 1/1 prueba correcta. Warnings preexistentes, incluyendo `NU1903` de `Microsoft.OpenApi`.

Esta prueba valida existencia y correspondencia estructural de diagramas/referencias contra assemblies compilados. No demuestra por sí sola la fidelidad completa del comportamiento ni la cobertura de todos los casos de uso; esa fidelidad se revisa con inspección arquitectónica, pruebas focales y E2E.

## Pendientes técnicos

- Prueba de lease concurrente con persistencia real.
- Prueba de deduplicación persistente por evento, transición, versión e idempotency key.

## Inventario E2E y estado de E2E real

Comando:

```powershell
npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope SCRUM-378 --format json
```

Resultado: inventario correcto en modo `local_read_only`, 12 hallazgos documentales, `specificCoverageFound=false`.

Intento de planeación E2E real:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:dry -- --target terminaciones
```

Resultado: no ejecutado; el agente requiere variables de login (`E2E_INSTRUMENTOS_MANAGER_USER`) antes de consultar/planear el flujo.

## E2E específico construido para SCRUM-378

Se agregó una prueba viva específica:

```powershell
npm.cmd --prefix Tools/e2e-agent run e2e:scrum378
```

Resultado de validación local sin variables live: el test carga correctamente y queda omitido por seguridad hasta configurar `RUN_SCRUM378_EVENTOS_LIVE_E2E=1`.

Para ejecutar el escenario real seguro, que autentica contra API/BD reales, descubre una tarea terminable y valida que el contrato HTTP rechace campos de evento no permitidos sin escrituras:

```powershell
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Tools\e2e-agent\run-scrum378-real.ps1 -TaskId 733 -User yalile.mojica -PromptPassword -NoMutation
```

Resultado ejecutado: `passed_without_mutation`.

Evidencia: `Tools/e2e-agent/reports/scrum-378-eventos-configurables-workflow-live/summary.json`.

Detalle de la ejecución:

- API aislada: `http://localhost:5008`.
- Login: GESTOR DOCUMENTAL (`IdEmpresa=2`, `IdModulo=12`).
- Usuario Workflow: `171`.
- Fixture: tarea `733`, `tokenVersion=1881`, conector `12`.
- Escenario aprobado: payload con campos de evento no permitidos (`handlerKey`, `phase`, `assembly`, `payload`) retorna HTTP `400` y conserva el estado de la tarea sin escrituras.
- Escenario mutante: omitido por diseño en esta ejecución.

Para ejecutar además el escenario mutante completo, que cierra una tarea Workflow real de la BD de prueba, verifica `workflow_terminaciones_idempotencia` y valida replay idempotente:

```powershell
$env:RUN_SCRUM378_EVENTOS_LIVE_E2E='1'
$env:RUN_SCRUM378_MUTATING_E2E='1'
npm.cmd --prefix Tools/e2e-agent run e2e:scrum378
```

Variables requeridas: `E2E_USER`, `E2E_PASSWORD` y `E2E_BASE_URL` si `config.local.json` no apunta a la API correcta. Opcionalmente `E2E_WORKFLOW_TASK_ID` fuerza una tarea específica.

El escenario mutante ahora exige que el identificador devuelto como sucesor corresponda a un nuevo `id_Estado` activo dentro de la misma tarea original, y que la fila cerrada tenga `FECHA_FIN`, `Duracion_Seleccion_Fin` y `TOTAL_DURACION_ACTIVIDAD`.

Ejecuciones reales posteriores:

- Mutación normal con tarea `630` y usuario `yalile.mojica`: aprobada; cerró estado activo y creó sucesor activo bajo la misma tarea.
- Flujo de trabajo ordinario con tarea `708` y usuario `yalile.mojica`: aprobada; conservó contexto de flujo en el sucesor.
- Diagnóstico de flujo con usuario responsable con tarea `677` y usuario `melbaa`: aprobado como comportamiento actual protegido; retornó `409 WORKFLOW_MANAGED_DESTINATION_UNAVAILABLE` sin mutación.

Estado QA: E2E real de contrato seguro aprobado sin mutación, mutación normal aprobada y flujo ordinario aprobado. Durante la revisión del fixture se aclaró que `Estado_evia_correo=1` representa notificación por correo, no requisito de respuesta; por tanto no debe bloquear la terminación como regla `response`. Los destinos virtuales de flujo `USUARIORESPONSABLE` y `USUARIORESPONSABLERADICADOR` quedan documentados como alcance pendiente en Prompt 11, no como funcionalidad completada en SCRUM-378.

## OpenSpec

```powershell
openspec.cmd validate scrum-378-eventos-configurables --strict
```

Resultado: válido.

# SCRUM-421 — Lectura seleccionada compartida (4.3)

MiApp.Repository incorpora WorkflowSelectedTaskQuery como constructor interno de QueryOptions. WorkflowTaskPreviewRepository.FindSelectedActiveAsync y WorkflowTerminationPreparationTaskRepository.FindSelectedActiveAsync consumen la misma consulta y el mismo lector con control de cancelación y errores. Se conservan sus interfaces y proyecciones; no se introduce un tercer modelo de tarea.

La consulta exige tarea solicitada por parámetro, FECHA_SELECCION no nula, FECHA_FIN nula y ESTADO_TAREA cero. Proyecta desde etw los mismos StateId, TaskId, RouteId, ActivityId, propietario y campos FlowId/FlowActivityId/FlowWorkflowUserId. Añade los nombres de ruta/actividad y metadatos de preparación sin cambiar su significado. WorkflowTerminationPreparationTask incorpora RouteName conservando su constructor existente.

La consulta común reúne los joins antes separados: ruta y actividad de la misma ruta del preview, e inicio de tarea y ruta de la preparación. Ambas lecturas seleccionadas exigen ahora esas relaciones, evitando que una acepte un contexto que la otra excluye. Conserva Limit=2 y devuelve todas las filas obtenidas, sin elegir arbitrariamente la primera: cero y multiplicidad siguen disponibles para los rechazos de los consumidores.

FindActiveAsync conserva el recorrido vigente de la modalidad gestionada, sin exigir FECHA_SELECCION. No se modifican tablas, datos ni transacciones.

## Verificación

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~WorkflowPreview|FullyQualifiedName~TransitionConnector|FullyQualifiedName~WorkflowTerminationPreparation|FullyQualifiedName~WorkflowSelectedTaskParity" --logger "trx;LogFileName=scrum421-selected-task.trx" --results-directory .tmp/scrum421-selected-task
```

Resultado: **85 aprobadas, 0 fallidas, 0 omitidas**, exit code 0; dependencias compiladas con advertencias preexistentes. Evidencia local en `.tmp/scrum421-selected-task/scrum421-selected-task.trx` y `.tmp/scrum421-selected-task.log`.

Cinco casos nuevos verifican igualdad de QueryOptions y conservación de cardinalidad 0/1/2, campos comunes y relaciones de ruta, lectura gestionada sin selección, y propagación del fallo de lectura. Son pruebas del repositorio contra IDapperCrudEngine simulado, no ejecución SQL contra una base real; no se atribuye validación de materialización de NULL ni E2E a esta corrida.

La consistencia de FLUJO_TRABAJO_WF con el estado y la pertenencia de la actividad de flujo siguen pendientes en 4.4. Tampoco se declara terminada la integración de consumidores ni la paridad completa de conectores. No se publicó ni fusionó ningún PR en este paso.

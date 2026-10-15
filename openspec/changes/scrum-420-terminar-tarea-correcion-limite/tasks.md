## 1. Baseline y alcance

- [x] 1.1 [S] Inventariar todos los `Limit = 2` de `Workflow/Terminar` y clasificar coleccion frente a centinela de unicidad. Area/archivos: `MiApp.Repository/Repositorio/Workflow/Terminar/`. Origen: D-03, RQ-04. Verificacion: guardar salida focal de `rg -n "Limit\s*=\s*2"` y justificar cada ocurrencia no modificada.
- [x] 1.2 [S] Confirmar el baseline de filtros y parametrizacion de las dos consultas de conectores. Area/archivos: `MiApp.Repository/Repositorio/Workflow/Terminar/TransitionConnectorRepository.cs`. Origen: D-02, RQ-01, RQ-02. Verificacion: registrar filtros, columnas, alias, `RawConditions` y `RawParameters` antes del cambio.

## 2. Implementacion Repository

- [x] 2.1 [S] Eliminar la asignacion `Limit = 2` de `GetRouteConnectorsAsync` sin alterar ningun otro miembro de `QueryOptions`. Area/archivos: `MiApp.Repository/Repositorio/Workflow/Terminar/TransitionConnectorRepository.cs`. Origen: D-01, D-02, RQ-01. Verificacion: prueba captura `QueryOptions` y afirma limite ausente y filtros Ruta intactos.
- [x] 2.2 [S] Eliminar la asignacion `Limit = 2` de `GetFlowConnectorsAsync` sin introducir otro tope. Area/archivos: `MiApp.Repository/Repositorio/Workflow/Terminar/TransitionConnectorRepository.cs`. Origen: D-01, D-02, RQ-02. Verificacion: prueba afirma limite ausente, filtros de Flujo intactos y `WorkflowUserId` parametrizado.

## 3. Regresiones automatizadas

- [x] 3.1 [M] Agregar pruebas de construccion de consultas Ruta y Flujo capturando el `QueryOptions` enviado a `IDapperCrudEngine`. Area/archivos: `tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/TransitionConnectorRepositoryTests.cs`. Origen: D-01, D-02, RQ-01, RQ-02. Verificacion: ambas pruebas pasan y no aceptan limite alternativo ni SQL con usuario concatenado.
- [x] 3.2 [M] Cubrir resolucion de cuatro conectores Ruta, conservando deduplicacion, orden y aislamiento de fuente. Area/archivos: `tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/TransitionConnectorResolutionServiceTests.cs`. Origen: D-02, D-04, RQ-01, RQ-03. Verificacion: los cuatro ids distintos sobreviven, duplicados exactos se colapsan y Flujo no se consulta.
- [x] 3.3 [M] Cubrir resolucion de cuatro conectores Flujo, conservando deduplicacion, orden y aislamiento de fuente. Area/archivos: `tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/TransitionConnectorResolutionServiceTests.cs`. Origen: D-02, D-04, RQ-02, RQ-03. Verificacion: los cuatro ids distintos sobreviven, duplicados exactos se colapsan y Ruta no se consulta.
- [x] 3.4 [M] Agregar regresion de preparacion/terminacion que seleccione el cuarto conector autorizado. Area/archivos: pruebas focales de `WorkflowTerminationPreparationResolver` o `CompleteWorkflowTaskService` bajo `tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/`. Origen: D-02, D-04, RQ-03. Verificacion: el cuarto conector continua por el recorrido existente y un conector ajeno sigue rechazado.

## 4. Evidencia de no regresion

- [x] 4.1 [S] Demostrar que solo se retiraron los dos topes de coleccion y que permanecen los centinelas de unicidad. Area/archivos: diff de `MiApp.Repository/Repositorio/Workflow/Terminar/`. Origen: D-03, RQ-04. Verificacion: `git diff` y `rg` no muestran cambios en otros `Limit = 2`.
- [x] 4.2 [M] Ejecutar build y pruebas focales de conectores y preparacion. Area/archivos: `MiApp.Repository` y `tests/TramiteDiasVencimiento.Tests`. Origen: D-04, D-05, RQ-01, RQ-02, RQ-03. Verificacion: `dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~TransitionConnector"` mas el filtro real de la regresion de terminacion, reportando aprobadas/fallidas/omitidas.

## 5. Documentacion e integracion

- [x] 5.1 [S] Documentar ausencia de maximo funcional, limites de unicidad preservados, revalidacion autoritativa y deudas excluidas. Area/archivos: `Docs/Workflow/Terminar/Core/SCRUM-376-conectores-regla-terminar-tarea/` y referencias existentes aplicables. Origen: D-03, D-04, RQ-04, RQ-05. Verificacion: revision documental distingue coleccion, unicidad, Preview y `tokenVersion`.
- [x] 5.2 [S] Reconstruir y validar el workspace con el SHA de `MiApp.Repository`. Area/archivos: manifiesto/orquestacion SCRUM-420. Origen: D-05, RQ-05. Verificacion: `opsxj:workspace:reconstruct` resuelve Repository antes de Core y `openspec validate scrum-420-terminar-tarea-correcion-limite --strict` pasa.
- [x] 5.3 [S] Registrar revision arquitectonica y evidencia final antes de publicar. Area/archivos: `architecture-review.json`, `validation-evidence.json` y PR coordinador. Origen: D-05, RQ-05. Verificacion: revision ligada a HEAD, checks verdes y listado exacto de archivos/pruebas/riesgos.

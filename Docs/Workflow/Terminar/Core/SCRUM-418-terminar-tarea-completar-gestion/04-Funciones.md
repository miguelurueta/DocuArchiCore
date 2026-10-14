# Funciones relevantes

Cada ficha documenta Ruta, Firma, Responsabilidad, Parametros, Retorno, Errores, Dependencias, Observabilidad y Pruebas.

## `WorkflowManagedDestinationResolver.ResolveAsync`

- Ruta: `MiApp.Services/Service/Workflow/Terminar/WorkflowManagedDestinationResolver.cs`.
- Firma: `Task<WorkflowManagedDestinationResolution> ResolveAsync(WorkflowManagedDestinationContext, CancellationToken)`.
- Responsabilidad: calcular la resolución completa desde persistencia confiable.
- Parámetros: contexto autenticado/tarea y cancelación.
- Retorno: estado tipado Ready o fallo funcional.
- Errores: respuesta ausente/ambigua/incompleta, aprobación pendiente o destino inválido.
- Dependencias: repository, evaluador y fingerprint.
- Observabilidad: fase/código sin PII innecesaria.
- Pruebas: `WorkflowManagedDestinationResolverTests`.

## `WorkflowManagedDestinationRepository.ResolveDestinationAsync`

- Ruta: `MiApp.Repository/Repositorio/Workflow/Terminar/WorkflowManagedDestinationRepository.cs`.
- Firma: `Task<WorkflowManagedRepositoryResult<WorkflowManagedDestinationRow>> ResolveDestinationAsync(int internalResponsibleId, int routeId, CancellationToken)`.
- Responsabilidad: resolver la cadena Gestión→Workflow con cardinalidad exacta.
- Parámetros: responsable interno validado, ruta y cancelación.
- Retorno: destino Missing/Ambiguous/Ready.
- Errores: IDs no positivos, usuario inactivo o ruta incompatible.
- Dependencias: `DapperCrudEngine`, `QueryOptions` y alias confiables.
- Observabilidad: no registra SQL ni datos de conexión.
- Pruebas: `WorkflowManagedDestinationRepositoryTests`.

## `WorkflowTerminationPreparationResolver.ResolveAsync`

- Ruta: `MiApp.Services/Service/Workflow/Terminar/WorkflowTerminationPreparationResolver.cs`.
- Firma: `Task<TrustedWorkflowTerminationPreparation> ResolveAsync(...)`.
- Responsabilidad: discriminar modalidad, validar preview y construir plan server-side.
- Parámetros: tarea, actor, request, idempotencia y cancelación.
- Retorno: preparación confiable.
- Errores: token inválido/vencido o fingerprint cambiado.
- Dependencias: token service, resolvedores y repositories de preparación.
- Observabilidad: códigos funcionales sanitizados.
- Pruebas: `WorkflowTerminationPreparationResolverTests`.

## `RegistroPlantillaBuilder.Build`

- Ruta: `MiApp.Repository/Repositorio/Radicador/Tramite/RegistroPlantillaBuilder.cs`.
- Firma: `RegistroPlantillaBuildResult Build(...)`.
- Responsabilidad: construir columnas/parámetros respetando nombres físicos legacy.
- Parámetros: plantilla y valores semánticos de radicación.
- Retorno: columnas y parámetros Dapper.
- Errores: configuración/campos inválidos.
- Dependencias: metadata de plantilla.
- Observabilidad: excepción contextual sin secretos.
- Pruebas: `RegistrarRadicacionEntranteRepositoryTransactionTests` y `ValidaDimensionCamposServiceTests`.

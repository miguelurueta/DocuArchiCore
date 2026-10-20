# SCRUM-421 — Cierre de decisiones y contratos internos

## Decisiones cerradas

El usuario confirmó la eliminación previa del conector también para cambiar el grupo responsable. Se formalizó RQ-08 y se cerró 3.5 sin token adicional, modificación de tablas ni frontend. La garantía corresponde al procedimiento administrativo y no a una restricción física de la base.

La composición de PR se alineó en design.md, sync.md y orchestration-state.json: Models → Repository → Services → API → Core. Se conservaron las entradas existentes de dependencyResolution sin inventar evidencia de integración o publicación. Los PR satélite aún no están publicados.

## Implementación de 4.1

En ramas locales `scrum-421-terminar-tarea-unificar-resolucion-ruta` de MiApp.Models y MiApp.Services:

- TransitionResolutionContext conserva el constructor existente y agrega StateId/RouteName como propiedades init.
- ResolvedTransitionConnector agrega DestinationActivityName sin reinterpretar Name.
- TransitionConnectorSelectionResult distingue Success, AccessDenied, ConfigurationIncomplete y UnexpectedFailure.
- ITransitionConnectorResolver expone ResolveSelectionAsync; ResolveAsync delega en esa operación y no habilita conectores ante rechazo.
- Las excepciones técnicas se convierten en resultado interno sanitizado; OperationCanceledException se propaga.

Esta entrega establece el contrato; **no completa la política canónica**. Permanecen pendientes identidad/propietario, lectura consistente, filtros compartidos y normalización D-04, y conectar el resultado detallado a GET/preparación. El orden y deduplicación anteriores permanecen hasta 4.8. No declarar 4.7 ni paridad completa por el solo hecho de que exista el adaptador.

## Verificación

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~WorkflowPreview|FullyQualifiedName~TransitionConnector|FullyQualifiedName~WorkflowTerminationPreparation" --logger "trx;LogFileName=scrum421-contracts.trx" --results-directory .tmp/scrum421-contracts
```

Resultado: **69 aprobadas, 0 fallidas, 0 omitidas**, exit code 0. Incluye las 65 pruebas focales anteriores y cuatro pruebas nuevas: éxito con colección vacía, flujo incompleto sin fallback, excepción de repositorio y cancelación. Los proyectos dependientes compilaron; permanecen advertencias preexistentes. Evidencia local: `.tmp/scrum421-contracts/scrum421-contracts.trx` y `.tmp/scrum421-contracts.log`.

OpenSpec estricto y git diff --check aprobaron. Cambios locales sin commit, publicación ni merge. Siguiente tarea: 4.2, identidad vigente y propietario en la selección compartida.

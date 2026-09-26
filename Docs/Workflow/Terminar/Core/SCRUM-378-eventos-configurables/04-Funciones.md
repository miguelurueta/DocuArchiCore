# Funciones públicas internas

## IWorkflowEventCatalog.ResolveAsync

- Parámetros: `WorkflowEventContext`, fase, capacidad requerida, `CancellationToken`.
- Retorno: `WorkflowEventCatalogResolution`.
- Lecturas: catálogo/configuración de eventos.
- Escrituras: ninguna.
- Errores: `WORKFLOW_EVENT_NOT_APPROVED`, `WORKFLOW_EVENT_CONFIGURATION_INVALID`.

## IWorkflowBeforeTransitionPipeline.ValidateAsync

- Parámetros: contexto, entradas de catálogo aprobadas, `CancellationToken`.
- Retorno: `BeforeTransitionResult`.
- Fase: antes de mutación durable.
- Escrituras: ninguna.
- Reintentos: no aplica; el usuario puede corregir y reintentar la transición.

## IWorkflowOutboxIntentFactory.CreatePosteriorIntents

- Parámetros: contexto, eventos posteriores aprobados, timestamp.
- Retorno: lista de `WorkflowOutboxIntent`.
- Escrituras: ninguna; sólo construye payload mínimo.

## IWorkflowOutboxRepository.PersistAsync

- Parámetros: intents, `WorkflowTransitionScope`, `CancellationToken`.
- Retorno: `Task`.
- Escrituras: outbox dentro de la transacción de terminación.
- Reintentos: por idempotencia; no debe duplicar intención confirmada.

## IWorkflowOutboxDispatcher.DispatchNextAsync

- Parámetros: `leaseOwner`, `CancellationToken`.
- Retorno: `WorkflowEventDispatchResult?`.
- Escrituras: lease, estado, intentos y resultado sanitizado.
- Reintentos: retry con backoff; dead-letter cuando no es recuperable.


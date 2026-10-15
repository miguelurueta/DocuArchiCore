# Funciones públicas

`GetRouteConnectorsAsync(int routeId, int sourceActivityId, CancellationToken cancellationToken)` retorna `IReadOnlyList<RouteTransitionConnectorRecord>`; `GetFlowConnectorsAsync(int workflowId, int sourceActivityId, int userId, CancellationToken cancellationToken)` retorna `IReadOnlyList<FlowTransitionConnectorRecord>`. Ambas lecturas son parametrizadas.

`ITransitionConnectorResolver.ResolveAsync(TransitionResolutionContext context, CancellationToken cancellationToken)` retorna conectores, combina Ruta y Flujo, elimina duplicados por
`(source,id)` y ordena por prioridad, origen e identificador estable.

`ITransitionRuleValidator.ValidateAsync(ResolvedTransitionConnector connector, IReadOnlySet<string> satisfiedRules, CancellationToken cancellationToken)` retorna `ConnectorRuleValidationResult` y evalúa requisitos declarativos contra el conjunto
de requisitos satisfechos y devuelve violaciones estructuradas; nunca escribe en base de datos.

Desde SCRUM-420, ambas lecturas carecen de tope funcional: devuelven todos los
registros coincidentes. El resolver conserva la deduplicación por identidad exacta y
el orden determinista; no trunca la colección antes de la validación autoritativa.

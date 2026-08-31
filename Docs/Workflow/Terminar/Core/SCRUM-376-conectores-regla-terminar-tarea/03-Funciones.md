# Funciones públicas

`ITransitionConnectorRepository` expone lecturas por ruta/actividad y flujo/actividad/usuario,
siempre con alias y `CancellationToken`.

`ITransitionConnectorResolver.ResolveAsync` combina Ruta y Flujo, elimina duplicados por
`(source,id)` y ordena por prioridad, origen e identificador estable.

`ITransitionRuleValidator.ValidateAsync` evalúa requisitos declarativos contra el conjunto
de requisitos satisfechos y devuelve violaciones estructuradas; nunca escribe en base de datos.

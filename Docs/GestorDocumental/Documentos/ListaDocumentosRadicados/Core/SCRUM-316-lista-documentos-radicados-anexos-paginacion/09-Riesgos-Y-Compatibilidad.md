# Riesgos Y Compatibilidad

## Compatibilidad

- Endpoint publico sin cambios.
- Envelope `AppResponses<object>` sin cambios.
- Default `DocumentRelationScope=documentsOnly` evita mezclar anexos por accidente.
- No se modifica almacenamiento ni escritura de anexos.

## Riesgos Residuales

- El conteo real con paginacion ejecuta una consulta adicional sin `Limit/Offset`; puede ser costosa para gabinetes muy grandes.
- `DapperCrudEngine` sigue usando `RawConditions`; el cambio agrega `RawParameters` para evitar interpolar valores.
- La prueba de integracion real MySQL sigue omitida si no hay Docker/Testcontainers.
- La primera base probada en `http://localhost:5000` no correspondia al caso funcional. La evidencia valida se tomo contra `https://localhost:7101` con radicado `2200466700018`.

## Mitigaciones

- Filtros y sort usan whitelist.
- `NombreGabinete` usa regex antes de ser tabla dinamica.
- Scope usa allowlist.
- Tests focales validan que los parametros de anexos viajen en `RawParameters`.

# Observabilidad

- `requestId` correlaciona la llamada entre controller, Service y Repository.
- La fase de resolución registra tipo, resultado y conteos; no registra IDs ni
  valores visibles.
- Un error técnico usa el manejo centralizado existente y la respuesta
  sanitizada de la API.
- El log no incluye SQL, alias, tokens, rutas físicas ni datos personales.

La E2E produce un artefacto de evidencia independiente de los logs de la API.

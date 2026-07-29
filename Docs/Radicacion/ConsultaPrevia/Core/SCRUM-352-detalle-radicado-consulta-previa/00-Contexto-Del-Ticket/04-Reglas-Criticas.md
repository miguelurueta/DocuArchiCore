# Reglas Criticas

- `campos[]` nunca debe ser null.
- Solo se exponen campos visibles/consultables.
- Campos ocultos de `detalle_plantilla_radicado.Estado_Campo=0` no aparecen.
- El repository usa `DapperCrudEngine` y `QueryOptions`.
- `radicado`, `idPlantilla` y `tipo` se parametrizan.
- No se aceptan tabla, columna, alias, SQL, where ni order by desde request.
- La respuesta no contiene documentos ni ejecuta mutaciones.
- Errores publicos incluyen `requestId`, `Code`, `UserMessage` y `meta.Status`.


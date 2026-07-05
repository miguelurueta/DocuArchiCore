# SCRUM-212 Implementacion Detallada

## Objetivo

Eliminar fallback silencioso en `ListaDocumentosRadicados/query` y reforzar validacion temprana para evitar consultas amplias inseguras.

## Cambios Aplicados

- Service `ListaDocumentosRadicadoService`:
  - Valida request, claims de entrada de servicio (`idUsuarioGestion`, `defaultDbAlias`), `ViewMode`, `Page`, `PageSize`, `StructuredFilters`.
  - Valida `NombreGabinete` (`requerido` + regex `^[A-Za-z0-9_]+$`).
  - Valida `CampoRadicado` (`requerido` + whitelist `RADICADO|ENLASE`).
  - Valida `Radicado` (`requerido`, no whitespace).
  - Bloquea ejecucion y retorno `validation` antes de repository cuando falla cualquier regla.

- Repository `ListaDocumentosRadicadosRepository`:
  - Elimina fallback de `CampoRadicado` a `ENLASE`.
  - Elimina fallback de `Radicado` a `Search`.
  - Exige `CampoRadicado` y `Radicado` validos antes de construir `QueryOptions`.
  - Mantiene acceso con `QueryOptions` + `DapperCrudEngine` y filtros parametrizados.

## Contrato

- Endpoint y DTOs se mantienen sin cambios.
- Envelope de respuesta (`AppResponses`) se mantiene.
- Mensajes de validacion aplicados:
  - `CampoRadicado requerido`
  - `CampoRadicado invalido`
  - `Radicado requerido`
  - `NombreGabinete requerido`
  - `NombreGabinete invalido`

## Actualizacion SCRUM-316

El contrato fue extendido de forma compatible con `DocumentRelationScope` para controlar anexos de respuesta y se corrigio `EnablePagination=false`.

- Documentacion tecnica nueva: `Core/SCRUM-316-lista-documentos-radicados-anexos-paginacion/`
- Default compatible: `DocumentRelationScope = documentsOnly`
- `EnablePagination=false` ya no aplica `Limit` ni `Offset`.
- `meta.Total` y `Pagination.Total` usan el total real filtrado cuando aplica paginacion.

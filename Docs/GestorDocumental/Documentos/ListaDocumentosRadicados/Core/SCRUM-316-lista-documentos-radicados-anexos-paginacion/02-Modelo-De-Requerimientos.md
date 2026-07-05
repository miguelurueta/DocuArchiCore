# Modelo De Requerimientos

## Objetivo Funcional

El listado debe devolver todos los documentos filtrados cuando `EnablePagination=false` y debe controlar explicitamente la relacion con anexos de respuesta mediante `DocumentRelationScope`.

## Actores

- Frontend React que consume la tabla/arbol dinamico.
- Backend Gestor Documental.
- Repository sobre gabinete documental dinamico.
- Tabla `ra_anexos_respuesta` como fuente de relacion de anexos.

## Reglas De Negocio

- `DocumentRelationScope` default: `documentsOnly`.
- `documentsOnly` excluye filas del gabinete con relacion en `ra_anexos_respuesta`.
- `includeResponseAttachments` no aplica filtro adicional por anexos.
- `responseAttachmentsOnly` incluye solo filas con relacion en `ra_anexos_respuesta`.
- `EnablePagination=false` no aplica `Limit` ni `Offset`.
- `EnablePagination=true` aplica `Limit/Offset` y calcula total real filtrado.

## Validaciones

- `NombreGabinete`: requerido y regex `^[A-Za-z0-9_]+$`.
- `CampoRadicado`: `RADICADO` o `ENLASE`.
- `Radicado`: requerido.
- `DocumentRelationScope`: allowlist de tres valores.
- Structured filters fuera de whitelist son ignorados.
- Sort fuera de whitelist vuelve a `ID`.

## Criterios De Aceptacion

- ID `9964` puede aparecer con `EnablePagination=false` y `includeResponseAttachments`.
- ID `9964` no aparece en `documentsOnly` si existe relacion en `ra_anexos_respuesta`.
- `meta.Total` representa total real filtrado.
- `Pagination.Total` representa total real cuando hay paginacion.
- No se introduce SQL con valores dinamicos concatenados.

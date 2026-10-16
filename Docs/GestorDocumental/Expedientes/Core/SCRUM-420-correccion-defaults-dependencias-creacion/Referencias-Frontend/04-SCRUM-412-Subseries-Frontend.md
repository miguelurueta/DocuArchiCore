# Documento técnico para frontend

> Procedencia SCRUM-424 — Fuente: `SCRUM-412-instrumentos-subseries/06-Documento-Tecnico-Frontend.md`; prompt `PROMPT-11`; API subseries; actualización 2026-10-16.

## Contrato vigente desde SCRUM-424

Usar `GET /api/instrumentos-archivisticos/{idInstrumento}/series/{idSerie}/subseries` solo con la serie vigente. Cada respuesta conserva la tupla `idInstrumento + idSerie + idSubSerie`. Serie ajena, no visible o fuera de alcance responde `404` contextual con `RequestId`, sin revelar datos. Cambiar instrumento, área o serie limpia la subserie.

## Objetivo

Cuando requiereUnidadConservacion=true, create-model y edit-model entregan data.unidadesConservacion. Cada opción tiene idTipoUnidadConservacion, nombre, descripcion y activoParaExpediente. El mismo catálogo también está disponible en GET /api/archivo/unidades-conservacion, sin parámetros. El valor idTipoUnidadConservacion se envía en el payload con el nombre idUnidadConservacion. Aunque los nombres difieren, el contrato actual espera la misma clave tipo_unidad_conservacion.ID_TIPO_UNIDAD; no es el ID de una caja física en unidad_conservacion.

Las subseries no vienen embebidas en create-model ni edit-model. Al seleccionar instrumento y serie, consumir:

GET /api/instrumentos-archivisticos/{idInstrumento}/series/{idSerie}/subseries

Usar idSubSerie como value, mostrar código/nombre y deshabilitar elementos con seleccionable=false. Una lista vacía es válida.

En edición, edit-model devuelve `idSubSerie`, `idUnidadConservacion` y el snapshot textual opcional del responsable. La unidad se carga seleccionando la opción cuyo `idTipoUnidadConservacion` coincida; el responsable no es una relación seleccionable.

## Seguridad

Enviar Bearer JWT. No enviar alias, usuario, empresa ni área y no registrar el token.

## Tabla de flujo

| Paso | Request | Response | Estados UI |
|---|---|---|---|
| 1 | create-model o edit-model | catálogos y selección vigente | loading/ready/error |
| 2 | GET series por instrumento | series visibles | loading/empty/ready |
| 3 | GET subseries por instrumento y serie | seis campos por opción | loading/empty/ready/error |
| 4 | POST/PUT expediente | resultado | saving/success/error |

## Manejo de errores

400 corrige selección; 401 reautentica; 403 bloquea; 404 refresca jerarquía; 500 permite reintento y muestra requestId.

## Valores que frontend debe conservar

Conservar instrumento, serie, subserie, unidad de conservación, textos del responsable y `rowVersion` en edición. Limpiar subserie cuando cambie instrumento o serie.

## Checklist

- Usar idSubSerie y no el índice visual.
- Enviar idTipoUnidadConservacion bajo el nombre de payload idUnidadConservacion.
- Respetar seleccionable.
- Aceptar lista vacía.
- Conservar requestId para soporte.

# SCRUM-412: API de subseries

> Vigencia SCRUM-424: [actualización as-built](SCRUM-424-Actualizacion-As-Built.md).

## Objetivo

Se incorpora el catálogo jerárquico de subseries para creación y edición de expedientes. La fuente canónica es un endpoint autenticado dependiente de instrumento y serie; create-model y edit-model no transportan esta colección.

Además, la edición conserva el snapshot textual opcional del responsable; no intenta reconstruir una relación. Ciclos y retención aplican la misma visibilidad del instrumento que series.

## Alcance revisado

Se inspeccionaron estos repositorios y módulos:

| Repositorio | Módulos incluidos | Motivo |
|---|---|---|
| `DocuArchi.Api` | controladores de instrumentos, expedientes y catálogos de archivo | rutas HTTP, autorización, parámetros y respuestas |
| `MiApp.Services` | consultas/scope/ciclos/retención de instrumentos; create-model, edit-model y catálogos de expedientes | reglas, flujos alternativos y mapeos |
| `MiApp.Repository` | repositorios de instrumentos y escritura de expedientes | filtros de datos, orden y recuperación de responsable |
| `MiApp.DTOs` | DTOs de instrumentos y expedientes | contrato JSON, nulabilidad y validaciones declarativas |
| `DocuArchiCore` | documentación, pruebas focales, prueba documental y CI | verificación multi-repo |

No se revisó funcionalmente todo el gestor documental ni se modificó `MiApp.Models`. El endpoint nuevo es `GET /api/instrumentos-archivisticos/{idInstrumento:int}/series/{idSerie:int}/subseries`.

## Hallazgos de fidelidad

- `create-model` y `edit-model` sí entregan `data.unidadesConservacion`; no entregan subseries.
- El campo de opción es `idTipoUnidadConservacion`. Los payloads de crear/editar se llaman `idUnidadConservacion`, pero el repositorio los valida contra `tipo_unidad_conservacion.ID_TIPO_UNIDAD` y persiste el valor en `TIPO_UNIDAD_ID_TIPO`. Por tanto, dentro de estos endpoints de expediente representan el mismo identificador de tipo; no representan `unidad_conservacion.ID_UNIDAD_CONSERVACION`.
- La unidad seleccionada al editar se lee de `TIPO_UNIDAD_ID_TIPO`, se expone en `data.expediente.idUnidadConservacion` y se coteja en frontend con `data.unidadesConservacion[].idTipoUnidadConservacion`.
- El responsable de edición se reconstruye por identificación únicamente si existe una coincidencia activa y única.

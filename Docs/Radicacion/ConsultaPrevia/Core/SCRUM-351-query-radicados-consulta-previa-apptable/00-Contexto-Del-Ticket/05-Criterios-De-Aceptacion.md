# Criterios De Aceptacion

- Endpoint `POST /api/radicacion/consulta-previa/query`.
- Respuesta `AppResponses<DynamicUiTableDto>`.
- Paginacion con `Pagination.Total`, `Page` y `PageSize`.
- Filtros y sort contra whitelist derivada de BE-01.
- Acciones: `detalle_radicado`, `copiar_datos_radicado`, `anexar_expediente`, `relacionar_radicado`.
- Errores `CONSULTA_PREVIA_QUERY_*` sanitizados.


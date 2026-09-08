# Resumen

SCRUM-351 agrega consulta paginada de radicados previos compatible con AppTable.

El flujo es Controller -> fachada -> QueryService -> Repository. El service reutiliza BE-01 para obtener campos visibles/consultables y construir columnas, filtros y ordenamiento permitidos.


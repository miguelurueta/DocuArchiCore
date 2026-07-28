# Observabilidad

El contrato conserva `requestId` en `meta`. Los errores publicos se sanitizan para no exponer SQL, rutas fisicas, tokens, passwords ni connection strings.

Campos recomendados para logs productivos: `requestId`, `usuarioId`, `defaultDbAlias`, `idPlantilla`, `tipo`, `page`, `pageSize`, `cantidadFiltros`, `sortField`, `total` y `rowsCount`.


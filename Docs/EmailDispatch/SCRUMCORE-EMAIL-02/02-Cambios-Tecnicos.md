# SCRUMCORE-EMAIL-02 - Cambios Tecnicos

## Repository

`IRepositorioCorreo` expone metodos asincronos con `CancellationToken` y retorna `AppResponses<T>` usando los contratos existentes.

| Funcion | Parametros principales | Retorno | Tabla | QueryOptions |
|---|---|---|---|---|
| `ObtenerProcesoAsync` | `codigoProceso`, `defaultDbAlias`, `ct` | `AppResponses<RaEmailProceso?>` | `ra_email_proceso` | `TableName`, `Filters(codigo, estado)`, `Limit=1`, `DefaultAlias` |
| `ObtenerProveedorAsync` | `codigoProveedor`, `defaultDbAlias`, `ct` | `AppResponses<RaEmailProveedor?>` | `ra_email_proveedor` | `Filters(codigo, estado)`, `Limit=1` |
| `ObtenerTipoEnvioAsync` | `codigoTipoEnvio`, `defaultDbAlias`, `ct` | `AppResponses<RaEmailTipoEnvio?>` | `ra_email_tipo_envio` | `Filters(codigo, estado)`, `Limit=1` |
| `ObtenerEstadoCatalogoAsync` | `codigoEstado`, `defaultDbAlias`, `ct` | `AppResponses<RaEmailEstadoCatalogo?>` | `ra_email_estado_catalogo` | `Filters(codigo, estado)`, `Limit=1` |
| `ExisteIdempotenciaAsync` | `idempotencyKey`, `defaultDbAlias`, `ct` | `AppResponses<bool>` | `ra_email_idempotencia` | Reusa consulta por `idempotency_key` |
| `ObtenerIdempotenciaAsync` | `idempotencyKey`, `defaultDbAlias`, `ct` | `AppResponses<RaEmailIdempotencia?>` | `ra_email_idempotencia` | `Filters(idempotency_key, estado)`, `Limit=1` |
| `RegistrarOutboxAsync` | `RaEmailOutbox`, `defaultDbAlias`, `ct` | `AppResponses<int>` | `ra_email_outbox` | `CampoParameterRegla`, `ReglasValidacionCampo`, `DefaultAlias` |
| `RegistrarIdempotenciaAsync` | `RaEmailIdempotencia`, `defaultDbAlias`, `ct` | `AppResponses<int>` | `ra_email_idempotencia` | Escritura dinamica por engine |
| `RegistrarEstadoAsync` | `RaEmailEstado`, `defaultDbAlias`, `ct` | `AppResponses<int>` | `ra_email_estado` | Escritura dinamica por engine |
| `ActualizarEstadoOutboxAsync` | `RaEmailOutbox`, `defaultDbAlias`, `ct` | `AppResponses<bool>` | `ra_email_outbox` | `Filters(id_email_outbox)`, `ReglasValidacionCampo` |
| `RegistrarDlqAsync` | `RaEmailDlq`, `defaultDbAlias`, `ct` | `AppResponses<int>` | `ra_email_dlq` | Escritura dinamica por engine |
| `ObtenerDlqPorIdAsync` | `idEmailDlq`, `defaultDbAlias`, `ct` | `AppResponses<RaEmailDlq?>` | `ra_email_dlq` | `Filters(id_email_dlq, estado)`, `Limit=1` |
| `ListarDlqPendientesAsync` | `codigoProceso?`, `page`, `pageSize`, `defaultDbAlias`, `ct` | `AppResponses<List<RaEmailDlq>>` | `ra_email_dlq` | `Filters(reprocesado, estado, codigo_proceso?)`, `Limit`, `Offset`, `OrderBy(fallido_at DESC)` |
| `MarcarDlqReprocesadoAsync` | `RaEmailDlq`, `defaultDbAlias`, `ct` | `AppResponses<bool>` | `ra_email_dlq` | `Filters(id_email_dlq)`, `ReglasValidacionCampo` |
| `RegistrarEvidenciaCertificadaAsync` | `RaEmailEvidenciaCertificada`, `defaultDbAlias`, `ct` | `AppResponses<int>` | `ra_email_evidencia_certificada` | Escritura dinamica por engine |
| `ActualizarEvidenciaCertificadaAsync` | `RaEmailEvidenciaCertificada`, `defaultDbAlias`, `ct` | `AppResponses<bool>` | `ra_email_evidencia_certificada` | `Filters(id_email_evidencia_certificada)`, `ReglasValidacionCampo` |
| `ObtenerOutboxPorMessageIdAsync` | `messageId`, `defaultDbAlias`, `ct` | `AppResponses<RaEmailOutbox?>` | `ra_email_outbox` | `Filters(message_id, estado)`, `Limit=1` |
| `ObtenerOutboxPorIdAsync` | `idEmailOutbox`, `defaultDbAlias`, `ct` | `AppResponses<RaEmailOutbox?>` | `ra_email_outbox` | `Filters(id_email_outbox, estado)`, `Limit=1` |
| `ObtenerOutboxPorRadicadoAsync` | `numeroRadicado`, `page`, `pageSize`, `defaultDbAlias`, `ct` | `AppResponses<List<RaEmailOutbox>>` | `ra_email_outbox` | `Limit`, `Offset`, `OrderBy(created_at DESC)` |
| `ObtenerOutboxPorEntidadAsync` | `codigoProceso`, `entidadNegocio`, `idEntidadNegocio`, `page`, `pageSize`, `defaultDbAlias`, `ct` | `AppResponses<List<RaEmailOutbox>>` | `ra_email_outbox` | Filtros de entidad y paginacion |
| `ObtenerOutboxPorCorrelationIdAsync` | `correlationId`, `page`, `pageSize`, `defaultDbAlias`, `ct` | `AppResponses<List<RaEmailOutbox>>` | `ra_email_outbox` | Filtro `correlation_id` |
| `ObtenerOutboxPorReferenciaFuncionalAsync` | `referenciaFuncional`, `page`, `pageSize`, `defaultDbAlias`, `ct` | `AppResponses<List<RaEmailOutbox>>` | `ra_email_outbox` | Filtro `referencia_funcional` |
| `ObtenerEstadosPorRadicadoAsync` | `numeroRadicado`, `page`, `pageSize`, `defaultDbAlias`, `ct` | `AppResponses<List<RaEmailEstado>>` | `ra_email_estado` | Filtro `numero_radicado` |
| `ObtenerEstadosPorMessageIdAsync` | `messageId`, `defaultDbAlias`, `ct` | `AppResponses<List<RaEmailEstado>>` | `ra_email_estado` | Filtro `message_id` |
| `ObtenerEstadosPorEntidadAsync` | `codigoProceso`, `entidadNegocio`, `idEntidadNegocio`, `page`, `pageSize`, `defaultDbAlias`, `ct` | `AppResponses<List<RaEmailEstado>>` | `ra_email_estado` | Filtros de entidad |
| `ObtenerEvidenciasPorRadicadoAsync` | `numeroRadicado`, `page`, `pageSize`, `defaultDbAlias`, `ct` | `AppResponses<List<RaEmailEvidenciaCertificada>>` | `ra_email_evidencia_certificada` | Filtro `numero_radicado` |
| `ObtenerEvidenciasPorMessageIdAsync` | `messageId`, `defaultDbAlias`, `ct` | `AppResponses<List<RaEmailEvidenciaCertificada>>` | `ra_email_evidencia_certificada` | Filtro `message_id` |
| `ObtenerDlqPorRadicadoAsync` | `numeroRadicado`, `page`, `pageSize`, `defaultDbAlias`, `ct` | `AppResponses<List<RaEmailDlq>>` | `ra_email_dlq` | Filtro `numero_radicado` |

## Reglas De Validacion

- `defaultDbAlias` obligatorio.
- Entidades no nulas en escrituras.
- Identificadores `id_*` mayores a cero.
- Paginacion `page >= 1`.
- Paginacion `pageSize` entre `1` y `200`.
- Si `ct.IsCancellationRequested`, se retorna `AppResponses<T>` controlado y no se ejecuta escritura.

## Errores Esperados

| Codigo | Caso |
|---|---|
| `EMAIL_REPOSITORY_CANCELLED` | Token cancelado antes de operar |
| `EMAIL_REPOSITORY_DB_ALIAS_REQUIRED` | Alias de BD vacio |
| `EMAIL_REPOSITORY_FILTER_REQUIRED` | Consulta sin filtros validos |
| `EMAIL_REPOSITORY_ID_INVALID` | Id numerico invalido |
| `EMAIL_REPOSITORY_ENTITY_REQUIRED` | Entidad requerida |
| `EMAIL_REPOSITORY_VALUES_REQUIRED` | Escritura sin valores |
| `EMAIL_REPOSITORY_ENGINE_FAILURE` | Error controlado retornado por `DapperCrudEngine` |
| `EMAIL_REPOSITORY_EXCEPTION` | Excepcion no esperada sanitizada |

## Acceso A Datos

Todo acceso a datos se hace por `DapperCrudEngine` y `QueryOptions`. No se agrego SQL manual, Dapper directo, `QueryAsync`, `ExecuteAsync`, `connection.Query` ni `connection.Execute` en `Repositorio/Email`.

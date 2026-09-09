# SCRUMCORE-EMAIL-02 - Cambios Tecnicos

## Repository

`IRepositorioCorreo` expone metodos asincronos con `CancellationToken` y retorna `AppResponses<T>` usando los contratos existentes.

## Alcance De La Implementacion

SCRUM-241 cubre Repository Layer y el servicio de registro atomico autorizado posteriormente. La implementacion habilita persistencia y consulta sobre `ra_email_*` mediante `DapperCrudEngine` y `QueryOptions`. El punto de entrada del registro completo es `IServicioCorreo.RegistrarEnvioAsync`; los workers, webhooks y controllers quedan para integraciones posteriores.

Esta fase cubre:

- Contrato repository para operaciones de lectura, insercion y actualizacion.
- Implementacion concreta de repository sin SQL manual.
- Health check tecnico del repository.
- Registro DI modular en API.
- Servicio de registro, recuperacion del envio original y transaccion conjunta outbox/idempotencia.
- Documentacion tecnica enterprise del componente.

Esta fase no cubre:

- Controller HTTP.
- Worker de envio.
- Queue producer.
- Integracion Azure ACS.
- Integracion Certimail.
- Procesamiento webhook.
- Cambios DDL o migraciones.

## Rutas De Implementacion

| Tipo | Ruta | Rol |
|---|---|---|
| Contrato | `MiApp.Repository/Repositorio/Email/IRepositorioCorreo.cs` | Define las operaciones publicas del repository para capas superiores. |
| Implementacion | `MiApp.Repository/Repositorio/Email/RepositorioCorreo.cs` | Ejecuta operaciones contra `DapperCrudEngine` usando `QueryOptions`. |
| Health check | `MiApp.Repository/Repositorio/Email/RepositorioCorreoHealthCheck.cs` | Verifica disponibilidad funcional minima del repository consultando proveedor base. |
| DI modular | `DocuArchi.Api/Infrastructure/DependencyInjection/EmailServiceCollectionExtensions.cs` | Registra dependencias Email sin wiring granular en `Program.cs`. |
| Bootstrap API | `DocuArchi.Api/Program.cs` | Invoca `builder.Services.AddEmailDispatchEngine(builder.Configuration)`. |

## Detalle Tecnico De Implementacion

`RepositorioCorreo` centraliza tres patrones internos:

- `QuerySingleAsync<T>`: arma `QueryOptions` para lectura paginada a un registro, ejecuta `_dapperCrudEngine.GetAllAsync<T>()` y retorna el primer resultado en `AppResponses<T?>`.
- `QueryListAsync<T>`: arma `QueryOptions` con filtros, `Limit`, `Offset` y `OrderByFields`, ejecuta `_dapperCrudEngine.GetAllAsync<T>()` y retorna lista en `AppResponses<List<T>>`.
- `InsertAsync<T>` y `UpdateAsync`: convierten entidades o valores parciales en `CampoParameterRegla` y `ReglasValidacionCampo`, invocando `InsertDynamicWithValidationAsync` o `UpdateDynamicWithValidationAsync` sin SQL manual.

Los helpers internos validan:

- `defaultDbAlias` obligatorio.
- filtros requeridos.
- identificadores `id_*` mayores a cero.
- entidad requerida en escrituras.
- valores requeridos en escrituras.
- paginacion valida.
- cancelacion solicitada antes de operar.

Los retornos se normalizan a `AppResponses<T>` con:

- `success`: resultado funcional de la operacion.
- `message`: mensaje operativo controlado.
- `data`: entidad, lista, identificador creado o bandera booleana segun el metodo.
- `meta`: `AppMeta` con `RequestId`, `Status`, `Total`, `Page` y `PageSize`.
- `errors`: arreglo con `AppError` para errores de validacion, engine o excepciones sanitizadas.

| Funcion | Parametros principales | Retorno | Tabla | QueryOptions |
|---|---|---|---|---|
| `ObtenerProcesoAsync` | `codigoProceso`, `defaultDbAlias`, `ct` | `AppResponses<RaEmailProceso?>` | `ra_email_proceso` | `TableName`, `Filters(codigo, estado)`, `Limit=1`, `DefaultAlias` |
| `ObtenerProveedorAsync` | `codigoProveedor`, `defaultDbAlias`, `ct` | `AppResponses<RaEmailProveedor?>` | `ra_email_proveedor` | `Filters(codigo, estado)`, `Limit=1` |
| `ObtenerTipoEnvioAsync` | `codigoTipoEnvio`, `defaultDbAlias`, `ct` | `AppResponses<RaEmailTipoEnvio?>` | `ra_email_tipo_envio` | `Filters(codigo, estado)`, `Limit=1` |
| `ObtenerEstadoCatalogoAsync` | `codigoEstado`, `defaultDbAlias`, `ct` | `AppResponses<RaEmailEstadoCatalogo?>` | `ra_email_estado_catalogo` | `Filters(codigo, estado)`, `Limit=1` |
| `ExisteIdempotenciaAsync` | `idempotencyKey`, `defaultDbAlias`, `ct` | `AppResponses<bool>` | `ra_email_idempotencia` | Reusa consulta por `idempotency_key` |
| `ObtenerIdempotenciaAsync` | `idempotencyKey`, `defaultDbAlias`, `ct` | `AppResponses<RaEmailIdempotencia?>` | `ra_email_idempotencia` | `Filters(idempotency_key)`, `Limit=1`; incluye inactivos |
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

## Detalle Operativo Por Funcion

| Funcion | Ruta de implementacion | Descripcion operativa | Rol | Parametros | Retorno detallado |
|---|---|---|---|---|---|
| `ObtenerProcesoAsync` | `RepositorioCorreo.cs` / `IRepositorioCorreo.cs` | Busca un proceso Email activo por codigo funcional. | Resolver configuracion base del proceso antes de crear o consultar envios. | `codigoProceso`: codigo del proceso; `defaultDbAlias`: alias de BD; `ct`: cancelacion. | `AppResponses<RaEmailProceso?>`; `data` contiene el proceso o `null`; `meta.Total` refleja registros encontrados; errores por alias, filtro o engine. |
| `ObtenerProveedorAsync` | `RepositorioCorreo.cs` / `IRepositorioCorreo.cs` | Consulta proveedor activo por codigo. | Validar o resolver proveedor de envio, por ejemplo `AZURE_ACS` o `CERTIMAIL`. | `codigoProveedor`, `defaultDbAlias`, `ct`. | `AppResponses<RaEmailProveedor?>`; retorna proveedor activo o `null`. |
| `ObtenerTipoEnvioAsync` | `RepositorioCorreo.cs` / `IRepositorioCorreo.cs` | Consulta tipo de envio activo por codigo. | Resolver semantica de envio normal o certificado. | `codigoTipoEnvio`, `defaultDbAlias`, `ct`. | `AppResponses<RaEmailTipoEnvio?>`; retorna tipo activo o `null`. |
| `ObtenerEstadoCatalogoAsync` | `RepositorioCorreo.cs` / `IRepositorioCorreo.cs` | Consulta estado funcional activo por codigo. | Validar estados permitidos de outbox/trazabilidad. | `codigoEstado`, `defaultDbAlias`, `ct`. | `AppResponses<RaEmailEstadoCatalogo?>`; retorna metadata de estado o `null`. |
| `ExisteIdempotenciaAsync` | `RepositorioCorreo.cs` / `IRepositorioCorreo.cs` | Reusa consulta por idempotencia y transforma existencia a booleano. | Prevenir duplicidad funcional de solicitudes. | `idempotencyKey`, `defaultDbAlias`, `ct`. | `AppResponses<bool>`; `data=true` si existe registro activo; conserva `meta` de la consulta. |
| `ObtenerIdempotenciaAsync` | `RepositorioCorreo.cs` / `IRepositorioCorreo.cs` | Busca registro activo por `idempotency_key`. | Recuperar trazabilidad asociada a una solicitud repetida. | `idempotencyKey`, `defaultDbAlias`, `ct`. | `AppResponses<RaEmailIdempotencia?>`; retorna registro o `null`. |
| `RegistrarOutboxAsync` | `RepositorioCorreo.cs` / `IRepositorioCorreo.cs` | Inserta registro principal de correo en outbox con datos de trazabilidad y contenido operativo. | Persistir la intencion de envio antes de worker/proveedor. | `entity`: `RaEmailOutbox`; `defaultDbAlias`; `ct`. | `AppResponses<int>`; `data` contiene id generado cuando el engine lo retorna; errores por entidad, alias, valores o engine. |
| `RegistrarIdempotenciaAsync` | `RepositorioCorreo.cs` / `IRepositorioCorreo.cs` | Inserta llave idempotente asociada al outbox/correlacion. | Garantizar control de duplicidad en solicitudes posteriores. | `entity`: `RaEmailIdempotencia`; `defaultDbAlias`; `ct`. | `AppResponses<int>`; `data` contiene id generado. |
| `RegistrarEstadoAsync` | `RepositorioCorreo.cs` / `IRepositorioCorreo.cs` | Inserta un evento de estado del correo. | Mantener historial de estados y errores de envio. | `entity`: `RaEmailEstado`; `defaultDbAlias`; `ct`. | `AppResponses<int>`; `data` contiene id del estado creado. |
| `ActualizarEstadoOutboxAsync` | `RepositorioCorreo.cs` / `IRepositorioCorreo.cs` | Actualiza campos de estado, intentos, provider id y fechas del outbox. | Reflejar avance operativo del mensaje principal. | `entity`: `RaEmailOutbox` con `IdEmailOutbox`; `defaultDbAlias`; `ct`. | `AppResponses<bool>`; `data=true` si el engine reporta actualizacion exitosa. |
| `RegistrarDlqAsync` | `RepositorioCorreo.cs` / `IRepositorioCorreo.cs` | Inserta registro en DLQ con payload/error controlado. | Persistir fallo definitivo o reprocesable. | `entity`: `RaEmailDlq`; `defaultDbAlias`; `ct`. | `AppResponses<int>`; `data` contiene id DLQ generado. |
| `ObtenerDlqPorIdAsync` | `RepositorioCorreo.cs` / `IRepositorioCorreo.cs` | Busca DLQ activo por identificador. | Diagnostico puntual y posible reproceso. | `idEmailDlq`, `defaultDbAlias`, `ct`. | `AppResponses<RaEmailDlq?>`; retorna DLQ o `null`. |
| `ListarDlqPendientesAsync` | `RepositorioCorreo.cs` / `IRepositorioCorreo.cs` | Lista DLQ no reprocesados, opcionalmente filtrados por proceso. | Bandeja tecnica para reproceso controlado. | `codigoProceso?`, `page`, `pageSize`, `defaultDbAlias`, `ct`. | `AppResponses<List<RaEmailDlq>>`; lista paginada ordenada por `fallido_at DESC`. |
| `MarcarDlqReprocesadoAsync` | `RepositorioCorreo.cs` / `IRepositorioCorreo.cs` | Marca un DLQ como reprocesado con fecha y usuario. | Cerrar ciclo operativo de reproceso. | `entity`: `RaEmailDlq` con `IdEmailDlq`; `defaultDbAlias`; `ct`. | `AppResponses<bool>`; `data=true` si actualiza correctamente. |
| `RegistrarEvidenciaCertificadaAsync` | `RepositorioCorreo.cs` / `IRepositorioCorreo.cs` | Inserta evidencia certificada asociada a mensaje/correlacion. | Preparar trazabilidad probatoria para proveedor certificado. | `entity`: `RaEmailEvidenciaCertificada`; `defaultDbAlias`; `ct`. | `AppResponses<int>`; `data` contiene id de evidencia. |
| `ActualizarEvidenciaCertificadaAsync` | `RepositorioCorreo.cs` / `IRepositorioCorreo.cs` | Actualiza estado, rutas, hashes y fechas de evidencia. | Completar o corregir trazabilidad probatoria. | `entity`: `RaEmailEvidenciaCertificada` con `IdEmailEvidenciaCertificada`; `defaultDbAlias`; `ct`. | `AppResponses<bool>`; `data=true` si actualiza correctamente. |
| `ObtenerOutboxPorMessageIdAsync` | `RepositorioCorreo.cs` / `IRepositorioCorreo.cs` | Consulta outbox activo por `message_id`. | Trazabilidad tecnica del correo. | `messageId`, `defaultDbAlias`, `ct`. | `AppResponses<RaEmailOutbox?>`; retorna outbox o `null`. |
| `ObtenerOutboxPorIdAsync` | `RepositorioCorreo.cs` / `IRepositorioCorreo.cs` | Consulta outbox activo por id interno. | Recuperacion tecnica por llave primaria. | `idEmailOutbox`, `defaultDbAlias`, `ct`. | `AppResponses<RaEmailOutbox?>`; retorna outbox o `null`. |
| `ObtenerOutboxPorRadicadoAsync` | `RepositorioCorreo.cs` / `IRepositorioCorreo.cs` | Lista outbox asociados a radicado. | Trazabilidad documental. | `numeroRadicado`, `page`, `pageSize`, `defaultDbAlias`, `ct`. | `AppResponses<List<RaEmailOutbox>>`; lista paginada por `created_at DESC`. |
| `ObtenerOutboxPorEntidadAsync` | `RepositorioCorreo.cs` / `IRepositorioCorreo.cs` | Lista outbox por proceso, entidad e id de entidad. | Trazabilidad de negocio. | `codigoProceso`, `entidadNegocio`, `idEntidadNegocio`, `page`, `pageSize`, `defaultDbAlias`, `ct`. | `AppResponses<List<RaEmailOutbox>>`; lista paginada por entidad funcional. |
| `ObtenerOutboxPorCorrelationIdAsync` | `RepositorioCorreo.cs` / `IRepositorioCorreo.cs` | Lista outbox por correlacion tecnica. | Diagnostico distribuido cross-layer. | `correlationId`, `page`, `pageSize`, `defaultDbAlias`, `ct`. | `AppResponses<List<RaEmailOutbox>>`; lista paginada. |
| `ObtenerOutboxPorReferenciaFuncionalAsync` | `RepositorioCorreo.cs` / `IRepositorioCorreo.cs` | Lista outbox por referencia funcional. | Consulta funcional por clave compuesta o referencia de negocio. | `referenciaFuncional`, `page`, `pageSize`, `defaultDbAlias`, `ct`. | `AppResponses<List<RaEmailOutbox>>`; lista paginada. |
| `ObtenerEstadosPorRadicadoAsync` | `RepositorioCorreo.cs` / `IRepositorioCorreo.cs` | Lista estados por radicado. | Auditoria documental del ciclo de correo. | `numeroRadicado`, `page`, `pageSize`, `defaultDbAlias`, `ct`. | `AppResponses<List<RaEmailEstado>>`; historial paginado. |
| `ObtenerEstadosPorMessageIdAsync` | `RepositorioCorreo.cs` / `IRepositorioCorreo.cs` | Lista estados por `message_id`. | Auditoria tecnica por mensaje. | `messageId`, `defaultDbAlias`, `ct`. | `AppResponses<List<RaEmailEstado>>`; historial acotado por mensaje. |
| `ObtenerEstadosPorEntidadAsync` | `RepositorioCorreo.cs` / `IRepositorioCorreo.cs` | Lista estados por entidad funcional. | Auditoria de negocio. | `codigoProceso`, `entidadNegocio`, `idEntidadNegocio`, `page`, `pageSize`, `defaultDbAlias`, `ct`. | `AppResponses<List<RaEmailEstado>>`; historial paginado. |
| `ObtenerEvidenciasPorRadicadoAsync` | `RepositorioCorreo.cs` / `IRepositorioCorreo.cs` | Lista evidencias certificadas por radicado. | Consulta probatoria documental. | `numeroRadicado`, `page`, `pageSize`, `defaultDbAlias`, `ct`. | `AppResponses<List<RaEmailEvidenciaCertificada>>`; evidencias paginadas. |
| `ObtenerEvidenciasPorMessageIdAsync` | `RepositorioCorreo.cs` / `IRepositorioCorreo.cs` | Lista evidencias por mensaje. | Consulta probatoria tecnica por `message_id`. | `messageId`, `defaultDbAlias`, `ct`. | `AppResponses<List<RaEmailEvidenciaCertificada>>`; evidencias del mensaje. |
| `ObtenerDlqPorRadicadoAsync` | `RepositorioCorreo.cs` / `IRepositorioCorreo.cs` | Lista DLQ asociados a radicado. | Diagnostico documental de fallos definitivos. | `numeroRadicado`, `page`, `pageSize`, `defaultDbAlias`, `ct`. | `AppResponses<List<RaEmailDlq>>`; DLQ paginados por `fallido_at DESC`. |

## Fase Cubierta

Esta documentacion corresponde a la fase de implementacion `Repository + DI modular + documentacion tecnica`. La fase deja listo el acceso persistente controlado para que tickets posteriores implementen servicios, workers, controllers, webhooks y proveedores sin introducir SQL manual ni duplicar reglas de acceso a datos.

## Reglas De Validacion

- `defaultDbAlias` obligatorio.
- Entidades no nulas en escrituras.
- Identificadores `id_*` mayores a cero.
- Paginacion `page >= 1`.
- Paginacion `pageSize` entre `1` y `200`.
- Los metodos individuales devuelven error controlado ante cancelacion previa. El servicio y motor transaccional propagan `OperationCanceledException`; el motor revierte la transaccion si falla antes de confirmar.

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

## Correccion de idempotencia (2026-09-05)

- ObtenerIdempotenciaAsync y ExisteIdempotenciaAsync validan clave obligatoria, Trim y maximo 180 caracteres normalizados. Una clave inactiva sigue reservada.
- RegistrarIdempotenciaAsync y RegistrarOutboxAsync aplican la misma validacion y normalizacion antes de persistir; rechazan entidad nula y no modifican el objeto recibido.
- Errores de entrada: EMAIL_IDEMPOTENCY_KEY_REQUIRED y EMAIL_IDEMPOTENCY_KEY_TOO_LONG.
- InsertDynamicWithValidationAsync convierte MySqlException.Number 1062 a QueryResult.ErrorCode 409, con mensaje generico sin el valor duplicado. Las demas excepciones mantienen 500.
- RegistrarIdempotenciaAsync convierte ese conflicto en EMAIL_IDEMPOTENCY_DUPLICATE, success=false y data=0. El consumidor debe detener el envio ante este resultado.
- Se conserva UNIQUE uq_email_idempotencia_key del DDL canonico. No se ejecuto una migracion ni se verifico una base desplegada.
- ExisteIdempotenciaAsync es una consulta previa: la garantia ante carreras depende del UNIQUE al insertar, no de la consulta.
- RegistrarOutboxAsync y RegistrarIdempotenciaAsync siguen siendo operaciones independientes. La ampliacion posterior agrega RegistrarEnvioAtomicoAsync y ServicioCorreo.RegistrarEnvioAsync para garantizar el registro conjunto; el consumidor del registro completo debe usar el servicio.

## Registro atomico y servicio (2026-09-05)

Esta ampliacion sustituye la limitacion anterior para el nuevo flujo: IServicioCorreo.RegistrarEnvioAsync utiliza exclusivamente RegistrarEnvioAtomicoAsync. Las operaciones individuales se conservan por compatibilidad y no deben combinarse manualmente para nuevos envios.

| Componente | Funcion |
|---|---|
| MiApp.Services/Service/Email/ServicioCorreo.cs | IServicioCorreo.RegistrarEnvioAsync(SolicitudEnvioCorreoDto, defaultDbAlias, ct) devuelve AppResponses<RespuestaEnvioCorreoDto>. Valida entrada, proceso/proveedor/tipo activos y radicado requerido; registra EN_COLA o devuelve el original. |
| MiApp.Repository/Repositorio/Email/RepositorioCorreo.Transactions.cs | RegistrarEnvioAtomicoAsync(RaEmailOutbox, alias, ct) devuelve el ID confirmado; ObtenerEnvioPorIdempotenciaAsync(key, alias, ct) recupera el original sin filtrar estado. |
| MiApp.Repository/Repositorio/DataAccess/DapperCrudEngine.Transactions.cs | InsertRelatedAtomicAsync(QueryOptions parent, QueryOptions child, parentKey, childForeignKey, uniqueColumn, ct) verifica esquema y ejecuta ambas escrituras en la misma conexion/transaccion. |
| DocuArchi.Api/Infrastructure/DependencyInjection/EmailServiceCollectionExtensions.cs | Registra IServicioCorreo/ServicioCorreo con alcance scoped mediante TryAddScoped. |

Secuencia: validar -> buscar original -> validar catalogos para nuevo envio -> verificar InnoDB/UNIQUE -> iniciar transaccion -> insertar outbox -> insertar idempotencia con ID outbox -> commit. Ante fallo: rollback. Ante duplicado: rollback y lectura del ganador en una conexion nueva.

Regla de reintento: la primera solicitud confirmada define el contenido de la clave. Una solicitud posterior con la misma clave devuelve MessageId, IdEmailOutbox, CorrelationId y estado actuales del original, con FueIdempotente=true. No reemplaza datos ni crea otro correo, incluso si el original o la clave estan inactivos.

Errores nuevos:
- EMAIL_TRANSACTION_FAILED: fallo de escritura; no confirmar ni enviar al proveedor.
- EMAIL_SCHEMA_INVALID: las tablas no son InnoDB o falta UNIQUE completo de una sola columna sobre idempotency_key; corregir esquema mediante migracion revisada.
- EMAIL_IDEMPOTENCY_ORPHAN: clave reservada sin envio original coherente; requiere revision de datos, no se libera automaticamente.
- EMAIL_PROCESS_NOT_FOUND / EMAIL_PROVIDER_NOT_FOUND / EMAIL_TYPE_NOT_FOUND: catalogo requerido no activo.
- EMAIL_RADICADO_REQUIRED / EMAIL_REQUEST_INVALID: solicitud invalida.

QueryOptions.MapColumnAttributes permite al motor proyectar ColumnAttribute como nombres de propiedades .NET. Se activa en consultas Email para recuperar correctamente IDs, correlacion y estado originales, sin cambiar las consultas de otros modulos ni agregar SQL al repositorio.

El CancellationToken se propaga a comandos transaccionales y commit; rollback usa CancellationToken.None. Los metodos historicos de consulta conservan su limitacion de cancelacion del motor existente. Si se pierde la respuesta del commit, el cliente debe reintentar la misma clave.

El esquema se comprueba contra DATABASE() en la conexion seleccionada por el alias antes de nuevas escrituras. No se ha inspeccionado una base desplegada concreta: falta identificar alias/entorno. No se ejecuto migracion ni se modifico el servicio MySQL 5.1 local.

Alcance: registro durable de un correo pendiente. Este cambio no implementa worker/proveedor ni entrega externa. No agrega endpoint HTTP; los consumidores internos deben inyectar IServicioCorreo.

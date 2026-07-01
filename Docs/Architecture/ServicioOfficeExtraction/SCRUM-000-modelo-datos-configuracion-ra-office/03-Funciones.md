# Funciones

## `ResolveAsync`

Valida `operationId`, `stableSourceId`, `fileExtension` y `defaultDbAlias`.

Flujo:

1. Busca perfil activo compatible en `ra_office_profile_config`.
2. Busca motor activo en `ra_office_engine_config`.
3. Construye snapshot efectivo.
4. Si falla la configuracion DB, construye fallback desde `RespuestaHistoricalOfficeExtractionOptions`.

## `CreatePreparedJobAsync`

Resuelve configuracion, serializa `OfficeConfigurationSnapshotDto`, inserta `ra_office_job` con estado `prepared` y retorna `OfficeJobId`.

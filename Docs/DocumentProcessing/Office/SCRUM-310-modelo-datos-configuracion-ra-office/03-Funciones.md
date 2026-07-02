# Funciones

## IOfficeConfigurationResolver.ResolveAsync

Nombre: `ResolveAsync`
Ruta: `MiApp.Services/Service/DocumentProcessing/Office/Configuration/OfficeConfigurationResolver.cs`
Repo: `MiApp.Services`
Namespace: `MiApp.Services.Service.DocumentProcessing.Office.Configuration`
Clase: `IOfficeConfigurationResolver`, `OfficeConfigurationResolver`
Firma: `Task<ResolveOfficeConfigurationResponseDto> ResolveAsync(ResolveOfficeConfigurationRequestDto request, CancellationToken cancellationToken = default)`
Responsabilidad: resolver la configuracion Office efectiva desde DB o fallback.
Parametros: `ResolveOfficeConfigurationRequestDto request`, `CancellationToken cancellationToken`.
Retorno: `ResolveOfficeConfigurationResponseDto` con `Success`, provider, profile, ids, snapshot, fallback y error.
Errores/excepciones: `OFFICE_CONFIG_REQUEST_REQUIRED`, `OFFICE_CONFIG_OPERATION_REQUIRED`, `OFFICE_CONFIG_SOURCE_REQUIRED`, `OFFICE_CONFIG_EXTENSION_REQUIRED`, `OFFICE_CONFIG_ALIAS_REQUIRED`, `OFFICE_CONFIG_RESOLUTION_FAILED`.
Validaciones: `operationId`, `stableSourceId`, `fileExtension` y `defaultDbAlias`.
Dependencias: `IOfficeConfigurationRepository`, `RespuestaHistoricalOfficeExtractionOptions`, logger.
Observabilidad: logs de configuracion resuelta y fallback.
Pruebas que la cubren: `ResolveAsync_UsaPerfilDbActivo`, `ResolveAsync_UsaFallbackCuandoNoHayPerfilDb`, `ResolveAsync_PerfilSolicitadoInactivoNoSeUsaYActivaFallback`.
Notas de compatibilidad: mantiene fallback appsettings para no romper ambientes sin DB configurada.

## IOfficeConfigurationResolver.CreatePreparedJobAsync

Nombre: `CreatePreparedJobAsync`
Ruta: `MiApp.Services/Service/DocumentProcessing/Office/Configuration/OfficeConfigurationResolver.cs`
Repo: `MiApp.Services`
Namespace: `MiApp.Services.Service.DocumentProcessing.Office.Configuration`
Clase: `IOfficeConfigurationResolver`, `OfficeConfigurationResolver`
Firma: `Task<CreateOfficeJobResponseDto> CreatePreparedJobAsync(CreateOfficeJobRequestDto request, string usuario, CancellationToken cancellationToken = default)`
Responsabilidad: resolver configuracion, serializar snapshot y crear job Office en estado `prepared`.
Parametros: `CreateOfficeJobRequestDto request`, `string usuario`, `CancellationToken cancellationToken`.
Retorno: `CreateOfficeJobResponseDto` con `OfficeJobId`, status, provider/profile, fallback y error.
Errores/excepciones: propaga errores funcionales de `ResolveAsync`; errores de repository se tratan como fallo de creacion.
Validaciones: heredadas de `ResolveAsync`; usuario con fallback `system`.
Dependencias: `IOfficeJobRepository`.
Observabilidad: log `Office prepared job created`.
Pruebas que la cubren: `CreatePreparedJobAsync_PersisteSnapshotSinEjecutarExtraccion`.
Notas de compatibilidad: no ejecuta lectura ni conversion Office.

## IOfficeConfigurationRepository.GetActiveProfileAsync

Nombre: `GetActiveProfileAsync`
Ruta: `MiApp.Repository/Repositorio/DocumentProcessing/Office/Configuration/OfficeConfigurationRepository.cs`
Repo: `MiApp.Repository`
Namespace: `MiApp.Repository.Repositorio.DocumentProcessing.Office.Configuration`
Clase: `IOfficeConfigurationRepository`, `OfficeConfigurationRepository`
Firma: `Task<OfficeProfileConfig?> GetActiveProfileAsync(string defaultDbAlias, string fileExtension, string? requestedProfileKey = null)`
Responsabilidad: buscar perfil activo compatible con extension y perfil solicitado opcional.
Parametros: alias DB, extension y profile key opcional.
Retorno: `OfficeProfileConfig?`.
Errores/excepciones: `ArgumentException` por alias vacio; `InvalidOperationException` si falla motor Dapper.
Validaciones: alias requerido y extension normalizada.
Dependencias: `IDapperCrudEngine`, `QueryOptions`.
Observabilidad: no loggea directamente.
Pruebas que la cubren: pruebas del resolver con repositorio mock.
Notas de compatibilidad: no usa SQL concatenado ni EF.

## IOfficeJobRepository.CreatePreparedJobAsync

Nombre: `CreatePreparedJobAsync`
Ruta: `MiApp.Repository/Repositorio/DocumentProcessing/Office/Configuration/OfficeConfigurationRepository.cs`
Repo: `MiApp.Repository`
Namespace: `MiApp.Repository.Repositorio.DocumentProcessing.Office.Configuration`
Clase: `IOfficeJobRepository`, `OfficeJobRepository`
Firma: `Task<long> CreatePreparedJobAsync(OfficeJob job, string defaultDbAlias, string usuario)`
Responsabilidad: insertar `ra_office_job` con estado `prepared`.
Parametros: modelo `OfficeJob`, alias DB y usuario.
Retorno: id del job.
Errores/excepciones: `ArgumentException`, `ArgumentNullException`, `InvalidOperationException`.
Validaciones: alias requerido, job requerido y campos obligatorios por insert.
Dependencias: `IDapperCrudEngine`, `QueryOptions`.
Observabilidad: servicio consumidor loggea resultado.
Pruebas que la cubren: `CreatePreparedJobAsync_PersisteSnapshotSinEjecutarExtraccion`.
Notas de compatibilidad: `selected_config_json` conserva snapshot auditable.

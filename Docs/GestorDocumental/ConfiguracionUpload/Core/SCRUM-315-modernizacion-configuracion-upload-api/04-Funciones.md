# Funciones

## SolicitaEstructuraConfiguracionUploadController.Get

- Repo: `DocuArchi.Api`
- Ruta: `Controllers/GestorDocumental/ConfiguracionUpload/SolicitaEstructuraConfiguracionUploadController.cs`
- Firma: `Task<ActionResult<AppResponses<List<ConfiguracionUploadResponseDto>>>> Get(string? nameProceso)`
- Responsabilidad: recibir request HTTP, validar claim/query y retornar contrato API.
- Parametros: `nameProceso` por query string.
- Retorno: `200` con `AppResponses<List<ConfiguracionUploadResponseDto>>` o `400` con error funcional.

## ServiceSolicitaEstructuraConfiguracionUpload.SolicitaEstructuraConfiguracionUploadNameProcesoAsync

- Repo: `MiApp.Services`
- Firma: `Task<AppResponses<List<ConfiguracionUploadResponseDto>>> SolicitaEstructuraConfiguracionUploadNameProcesoAsync(string nameProceso, string defaultDbAlias, string? requestId = null)`
- Responsabilidad: validar parametros, llamar repository y mapear modelo interno a DTO publico.
- Parametros: `nameProceso`, `defaultDbAlias`, `requestId`.
- Retorno: `AppResponses<List<ConfiguracionUploadResponseDto>>`.

## SolicitaEstructuraConfiguracionUploadNameProcesoRepository.SolicitaEstructuraConfiguracionUploadNameProcesoAsync

- Repo: `MiApp.Repository`
- Firma: `Task<AppResponses<List<RaConfiguracionUploadModel>>> SolicitaEstructuraConfiguracionUploadNameProcesoAsync(string nameProceso, string defaultDbAlias)`
- Responsabilidad: consultar `ra_config_upload_gestion` con `DapperCrudEngine + QueryOptions`.
- Parametros: `nameProceso`, `defaultDbAlias`.
- Retorno: modelos de persistencia internos.

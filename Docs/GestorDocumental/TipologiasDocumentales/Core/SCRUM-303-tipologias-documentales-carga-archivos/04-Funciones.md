# SCRUM-303 - Funciones

## SolicitaListaTipologiasDocumentalesController.Get

Nombre: `Get`
Ruta: `DocuArchi.Api/Controllers/GestorDocumental/TipologiasDocumentales/SolicitaListaTipologiasDocumentalesController.cs`
Repo: `DocuArchi.Api`
Namespace: `DocuArchi.Api.Controllers.GestorDocumental.TipologiasDocumentales`
Clase: `SolicitaListaTipologiasDocumentalesController`
Firma: `Task<ActionResult<AppResponses<List<ResponseDropdownDto>>>> Get(SolicitaListaTipologiasDocumentalesRequest? request)`

Responsabilidad:

- Recibir query string.
- Validar claim obligatorio `defaulalias`.
- Leer claim opcional `usuarioid`.
- Delegar consulta al service.
- Resolver `Ok` o `BadRequest`.

Parametros:

| Parametro | Tipo | Obligatorio | Descripcion |
|---|---|---|---|
| `request` | `SolicitaListaTipologiasDocumentalesRequest?` | No | ASP.NET puede materializarlo como null; se normaliza a instancia vacia |

Retorno:

- `ActionResult<AppResponses<List<ResponseDropdownDto>>>`.

Errores/excepciones:

- Alias faltante: retorna `BadRequest(aliasValidation.Response)`.
- `success=false` del service: retorna `BadRequest(result)`.

Dependencias:

- `IClaimValidationService`.
- `IServiceSolicitaListaTipologiasDocumentales`.
- `ILogger<SolicitaListaTipologiasDocumentalesController>`.

Observabilidad:

- `api.start`
- `api.claims`
- `api.result`

Pruebas que la cubren:

- `SolicitaListaTipologiasDocumentalesControllerTests.Get_CuandoClaimAliasEsInvalido_RetornaBadRequest`
- `SolicitaListaTipologiasDocumentalesControllerTests.Get_CuandoServiceRetornaSuccess_RetornaOk`
- `SolicitaListaTipologiasDocumentalesControllerTests.Get_CuandoServiceRetornaFalse_RetornaBadRequest`

## IServiceSolicitaListaTipologiasDocumentales.SolicitaListaTipologiasDocumentalesAsync

Nombre: `SolicitaListaTipologiasDocumentalesAsync`
Ruta: `MiApp.Services/Service/GestorDocumental/TipologiasDocumentales/ServiceSolicitaListaTipologiasDocumentales.cs`
Repo: `MiApp.Services`
Namespace: `MiApp.Services.Service.GestorDocumental.TipologiasDocumentales`
Clase/interfaz: `IServiceSolicitaListaTipologiasDocumentales`, `ServiceSolicitaListaTipologiasDocumentales`

Firma:

```csharp
Task<AppResponses<List<ResponseDropdownDto>>> SolicitaListaTipologiasDocumentalesAsync(
    SolicitaListaTipologiasDocumentalesRequest request,
    string defaultDbAlias,
    string requestId,
    int? usuarioId = null);
```

Responsabilidad:

- Validar contrato de entrada.
- Normalizar contexto.
- Validar parametros requeridos.
- Ejecutar dispatch al repository.
- Construir respuesta uniforme.
- Sanitizar errores de infraestructura.

Parametros:

| Parametro | Tipo | Obligatorio | Descripcion |
|---|---|---|---|
| `request` | `SolicitaListaTipologiasDocumentalesRequest` | Si | Query funcional |
| `defaultDbAlias` | `string` | Si | Alias de base desde claim `defaulalias` |
| `requestId` | `string` | Si | Correlacion |
| `usuarioId` | `int?` | No | Trazabilidad |

Retorno:

- `success=true`, `message=YES`, `meta.Status=success`, `data` con opciones.
- `success=true`, `message=Sin resultados`, `meta.Status=empty`, `data=[]`.
- `success=false`, `meta.Status=error`, `errors[]` con `AppError`.

Validaciones:

| Contexto | Validacion |
|---|---|
| `PRODUCCION` | `IdExpediente > 0` |
| `RADICACION` | `IdTipoTramite > 0` |
| `WORKFLOW` | `IdTipoTramite > 0` |
| `TRD_SERIE` | `IdSerie > 0` |
| `TRD_SUBSERIE` | `IdSubSerie > 0` |
| `MIGRACION` | `IdSerie > 0` o `IdSubSerie > 0` |

Dependencias:

- `ISolicitaListaTipologiasDocumentalesRepository`.
- `TipologiasDocumentalesErrorResponseFactory`.

Pruebas que la cubren:

- `ServiceSolicitaListaTipologiasDocumentalesTests.SolicitaListaTipologiasDocumentalesAsync_ValidaParametrosPorContexto`
- `ServiceSolicitaListaTipologiasDocumentalesTests.SolicitaListaTipologiasDocumentalesAsync_ContextoInvalido_RetornaError`
- `ServiceSolicitaListaTipologiasDocumentalesTests.SolicitaListaTipologiasDocumentalesAsync_DeduplicaOrdenaYConservaIdCanonico`
- `ServiceSolicitaListaTipologiasDocumentalesTests.SolicitaListaTipologiasDocumentalesAsync_SinDatos_RetornaEmpty`
- `ServiceSolicitaListaTipologiasDocumentalesTests.SolicitaListaTipologiasDocumentalesAsync_RepositoryThrow_RetornaErrorSanitizado`

## ServiceSolicitaListaTipologiasDocumentales.DispatchAsync

Nombre: `DispatchAsync`
Ruta: `MiApp.Services/Service/GestorDocumental/TipologiasDocumentales/ServiceSolicitaListaTipologiasDocumentales.cs`
Repo: `MiApp.Services`
Clase: `ServiceSolicitaListaTipologiasDocumentales`
Firma: `Task<List<ResponseDropdownDto>> DispatchAsync(SolicitaListaTipologiasDocumentalesRequest request, string contexto, string defaultDbAlias, string requestId)`

Responsabilidad:

- Mapear cada contexto canonico al metodo repository correcto.
- Priorizar subserie en `MIGRACION` cuando `IdSubSerie` viene informado.
- Resolver direccion entrante/saliente para `RADICACION` y `WORKFLOW`.

Notas de compatibilidad:

- El contexto legacy `radicacion-tramite` no se normaliza a `RADICACION`; se rechaza para evitar contratos ambiguos.

## ServiceSolicitaListaTipologiasDocumentales.ValidateRequiredParameters

Nombre: `ValidateRequiredParameters`
Ruta: `MiApp.Services/Service/GestorDocumental/TipologiasDocumentales/ServiceSolicitaListaTipologiasDocumentales.cs`
Repo: `MiApp.Services`
Firma: `string? ValidateRequiredParameters(SolicitaListaTipologiasDocumentalesRequest request, string contexto)`

Responsabilidad:

- Retornar el nombre del campo faltante segun contexto.
- Retornar `null` cuando los parametros son validos.

Retorno:

- `idExpediente`
- `idTipoTramite`
- `idSerie`
- `idSubSerie`
- `idSerie|idSubSerie`
- `null`

## ServiceSolicitaListaTipologiasDocumentales.IsEntrante

Nombre: `IsEntrante`
Ruta: `MiApp.Services/Service/GestorDocumental/TipologiasDocumentales/ServiceSolicitaListaTipologiasDocumentales.cs`
Repo: `MiApp.Services`
Firma: `bool IsEntrante(string? tipoPlantillaTramite)`

Responsabilidad:

- Interpretar `tipoPlantillaTramite`.
- Retornar `false` si contiene `SALIENTE`.
- Retornar `true` si es null, vacio o no contiene `SALIENTE`.

## TipologiasDocumentalesErrorResponseFactory.Build

Nombre: `Build`
Ruta: `MiApp.Services/Service/GestorDocumental/TipologiasDocumentales/TipologiasDocumentalesErrorCatalog.cs`
Repo: `MiApp.Services`
Firma: `AppResponses<T> Build<T>(string code, string? requestId, string? field = null, string? technicalDetail = null, T? data = default)`

Responsabilidad:

- Resolver descriptor de error.
- Garantizar `requestId`.
- Sanitizar detalle tecnico.
- Construir `AppResponses<T>` con `AppError`.

Errores/excepciones:

- No lanza por codigos desconocidos; resuelve a `TIPDOC-UNEXPECTED-ERROR`.

Pruebas:

- Cubierta indirectamente por pruebas de service y sanitizacion.

## TipologiasDocumentalesErrorResponseFactory.Sanitize

Nombre: `Sanitize`
Ruta: `MiApp.Services/Service/GestorDocumental/TipologiasDocumentales/TipologiasDocumentalesErrorCatalog.cs`
Repo: `MiApp.Services`
Firma: `string Sanitize(string? raw)`

Responsabilidad:

- Eliminar SQL.
- Eliminar rutas fisicas.
- Eliminar stack traces.
- Ocultar secretos.
- Truncar a 300 caracteres.

## ISolicitaListaTipologiasDocumentalesRepository.SolicitaPorProduccionExpedienteAsync

Nombre: `SolicitaPorProduccionExpedienteAsync`
Ruta: `MiApp.Repository/Repositorio/GestorDocumental/TipologiasDocumentales/SolicitaListaTipologiasDocumentalesRepository.cs`
Repo: `MiApp.Repository`
Firma: `Task<List<ResponseDropdownDto>> SolicitaPorProduccionExpedienteAsync(long idExpediente, string defaultDbAlias, string requestId)`

Responsabilidad:

- Consultar estructura TRD del expediente.
- Usar subserie si existe.
- Usar serie si no hay subserie.

Parametros:

- `idExpediente`: identificador de expediente.
- `defaultDbAlias`: alias de base.
- `requestId`: correlacion.

Retorno:

- Lista de dropdowns canonicos.
- Lista vacia si el expediente no existe.

## ISolicitaListaTipologiasDocumentalesRepository.SolicitaPorRadicacionTramiteAsync

Firma: `Task<List<ResponseDropdownDto>> SolicitaPorRadicacionTramiteAsync(long idTipoTramite, bool esEntrante, string defaultDbAlias, string requestId)`

Responsabilidad:

- Consultar tipologias aplicables a radicacion.
- Usar columna entrante o saliente segun `esEntrante`.
- Retornar `tds.Id_Tipo_Doc_Series AS Id`.

## ISolicitaListaTipologiasDocumentalesRepository.SolicitaPorWorkflowTramiteAsync

Firma: `Task<List<ResponseDropdownDto>> SolicitaPorWorkflowTramiteAsync(long idTipoTramite, bool esEntrante, string defaultDbAlias, string requestId)`

Responsabilidad:

- Reutilizar consulta por tramite para workflow.
- Mantener mismo contrato canonico que radicacion.

## ISolicitaListaTipologiasDocumentalesRepository.SolicitaPorSerieAsync

Firma: `Task<List<ResponseDropdownDto>> SolicitaPorSerieAsync(long idSerie, string defaultDbAlias, string requestId)`

Responsabilidad:

- Consultar `tipo_doc_series` por serie.
- Incluir `tipo_doc_trasversal = 1`.
- Mantener precedencia con parentesis.

## ISolicitaListaTipologiasDocumentalesRepository.SolicitaPorSubSerieAsync

Firma: `Task<List<ResponseDropdownDto>> SolicitaPorSubSerieAsync(long idSubSerie, string defaultDbAlias, string requestId)`

Responsabilidad:

- Consultar `tipo_doc_series` por subserie.
- Incluir `tipo_doc_trasversal = 1`.
- Mantener precedencia con parentesis.

## GestorDocumentalServiceCollectionExtensions.AddGestorDocumental

Nombre: `AddGestorDocumental`
Ruta: `DocuArchi.Api/Infrastructure/DependencyInjection/GestorDocumentalServiceCollectionExtensions.cs`
Repo: `DocuArchi.Api`
Firma: `IServiceCollection AddGestorDocumental(IServiceCollection services, IConfiguration configuration)`

Responsabilidad:

- Punto unico de composicion para servicios de gestor documental.
- Invocar registro privado `AddTipologiasDocumentales`.

Pruebas:

- `SolicitaListaTipologiasDocumentalesArchitectureTests.AddGestorDocumental_RegistraServicioYRepositorioComoScoped`
- `SolicitaListaTipologiasDocumentalesArchitectureTests.Program_UsaExtensionModularSinRegistrarTipologiasDirectamente`

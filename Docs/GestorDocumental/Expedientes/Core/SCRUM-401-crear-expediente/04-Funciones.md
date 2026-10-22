# Inventario técnico AS-BUILT

## Criterio de detalle

Para cada símbolo, la tabla siguiente documenta su **Firma**, **Responsabilidad**, **Parametros**, retorno/dependencias, **Observabilidad** y **Pruebas** relacionadas. Las firmas se verifican estructuralmente mediante reflexión en `Scrum401DocumentationContractTests`.

| Tipo | Repositorio / ruta | Clase o interfaz | Nombre exacto | Parámetros y tipos | Retorno | Descripción | Dependencias |
|---|---|---|---|---|---|---|---|
| Endpoint | `DocuArchi.Api/Controllers/GestorDocumental/Expedientes/GestionExpedientesCreateModelController.cs` | `GestionExpedientesCreateModelController` | `Create` | `CrearExpedienteRequestDto`, `CancellationToken` | `Task<ActionResult<AppResponses<CrearExpedienteResponseDto>>>` | POST autorizado; traduce resultado a HTTP | `ICrearExpedienteUseCase` |
| Servicio/interfaz | `MiApp.Services/Service/GestorDocumental/Expedientes/CrearExpedienteUseCase.cs` | `ICrearExpedienteUseCase` / `CrearExpedienteUseCase` | `ExecuteAsync` | `CrearExpedienteRequestDto request`, `string ipAddress`, `string requestId`, `CancellationToken cancellationToken = default` | `Task<AppResponses<CrearExpedienteResponseDto>>` | Autoriza, valida, calcula alcance/retención, resuelve referencias, escribe y sanitiza errores | `ICurrentUserService`, scope policy, retention repository, write repository, XML, logger |
| Servicio/interfaz | misma ruta | `IExpedienteIndiceXmlInitializer` / `ExpedienteIndiceXmlInitializer` | `InitializeAsync` | `ExpedienteWriteResult result`, `ExpedienteCreateLookup lookup`, `CancellationToken cancellationToken` | `Task<string>` | Escribe temporal UTF-8 y mueve atómicamente el XML legacy | `System.IO`, `XmlWriter` |
| Servicio/interfaz | misma ruta | `IExpedienteIndiceXmlInitializer` / `ExpedienteIndiceXmlInitializer` | `CompensateAsync` | `string path`, `CancellationToken cancellationToken` | `Task` | Elimina idempotentemente el XML después del rollback | `System.IO` |
| Errores | `MiApp.Services/Service/GestorDocumental/Expedientes/CrearExpedienteErrors.cs` | `CrearExpedienteErrorCatalog` | `Resolve` | `string code` | `CrearExpedienteErrorDescriptor` | Resuelve código, tipo, campo, mensaje, HTTP y meta status | Diccionario inmutable por código |
| Errores | misma ruta | `CrearExpedienteErrorResponseFactory` | `Build` | `string code`, `string? requestId`, `string? userMessageOverride = null`, `CrearExpedienteDiagnostic? diagnostic = null` | `AppResponses<CrearExpedienteResponseDto>` | Produce error normalizado; agrega diagnóstico seguro opcional en Metadata para infraestructura | `CrearExpedienteErrorCatalog`, `AppError` |
| Repository/interfaz | `MiApp.Repository/Repositorio/GestorDocumental/Expedientes/ExpedienteWriteRepository.cs` | `IExpedienteWriteRepository` / `ExpedienteWriteRepository` | `ResolveLookupAsync` | IDs de tipo, unidad documental, instrumento, ciclo, fondo, organigrama, área, serie, subserie y unidad de conservación; empresa, usuario, alias y cancelación | `Task<ExpedienteCreateLookup?>` | Resuelve catálogos y compatibilidades exclusivamente desde backend | `IDapperCrudEngine`, `QueryOptions` |
| Repository/interfaz | misma ruta | `IExpedienteWriteRepository` / `ExpedienteWriteRepository` | `CreateAsync` | `ExpedienteWriteCommand command`, `string alias`, `Func<ExpedienteWriteResult,CancellationToken,Task<string>> initializeXml`, `Func<string,CancellationToken,Task> compensateXml`, `CancellationToken` | `Task<ExpedienteWriteResult>` | Bloquea consecutivo, inserta expediente/log, actualiza contador, coordina XML, commit/rollback | `IDapperCrudEngine`, `IDapperCrudTransactionalEngine`, `IDbConnectionFactory` |
| Registro DI | `DocuArchi.Api/Infrastructure/DependencyInjection/GestionExpedientesServiceCollectionExtensions.cs` | `GestionExpedientesServiceCollectionExtensions` | `AddGestionExpedientes` | `IServiceCollection services`, `IConfiguration configuration` | `IServiceCollection` | Registra repositorio, inicializador, use case y engine transaccional | Microsoft DI |
| DTO | `MiApp.DTOs/DTOs/GestorDocumental/Expedientes/ExpedienteCreateDtos.cs` | `CrearExpedienteRequestDto` | propiedades públicas | ver contrato API | No aplica | Entrada sin atributos de autoridad | DataAnnotations, JsonPropertyName |
| DTO | misma ruta | `CrearExpedienteResponseDto` | propiedades públicas | No aplica | No aplica | Identidad y retención calculadas | AppResponses |
| Record interno | `MiApp.Repository/Repositorio/GestorDocumental/Expedientes/ExpedienteWriteRepository.cs` | `ExpedienteCreateLookup` | constructor posicional | nombres y valores de catálogos, ruta, autor y entidad | instancia inmutable | Snapshot validado previo a escritura | Repository, XML initializer |
| Record interno | misma ruta | `ExpedienteWriteCommand` | constructor posicional | contexto autenticado, request normalizado, retención y lookup | instancia inmutable | Comando interno; no es contrato HTTP | Use case, repository |
| Record interno | misma ruta | `ExpedienteWriteResult` | constructor posicional | `int IdExpediente`, `int Consecutivo`, `string CodigoCorto`, `string CodigoUnico`, `int Disco`, `string RutaBase` | instancia inmutable | Identidad generada por transacción | Repository, XML initializer, response mapper |

## DTO de entrada

| Propiedad | Tipo | Obligatoria | Validación |
|---|---|---:|---|
| `NombreExpediente` | `string?` | No | Política vigente de SCRUM-427: hasta 70; omitido, vacío o espacios usa autogeneración. SCRUM-426 no cambia esta política. |
| `AliasExpediente` | `string?` | No | máximo 120 |
| `IdTipoExpediente`, `IdTipoUnidadDocumental`, `IdInstrumento`, `IdCiclo`, `IdOrganigrama`, `IdArea`, `IdSerie` | `int` | Sí | mayor que cero y referencia compatible |
| `IdFondo`, `IdSubSerie`, `IdUnidadConservacion` | `int?` | No | si aparece, mayor que cero y existente |
| `NombreResponsable`, `IdentificacionResponsable` | `string?` | No | trim, longitudes 255/120; snapshot textual |
| `FechaExtremaInicial` | `DateTime` | Sí | distinta de default |
| `FechaExtremaFinal` | `DateTime?` | No | no anterior a inicial |
| `NumeroFolios` | `int?` | No | cero o positivo |

`IdUnidadConservacion` conserva el nombre solicitado por el contrato, pero su valor referencia `tipo_unidad_conservacion.ID_TIPO_UNIDAD`, que es el catálogo expuesto como `idTipoUnidadConservacion` por SCRUM-400; no identifica una caja física creada en `unidad_conservacion`.

## DTO de salida

| Propiedad | Tipo | Origen |
|---|---|---|
| `IdExpediente` | `int` | identidad de `expediente_archivo` |
| `CodigoUnico` | `string` | nombre normalizado recibido o autogeneración con año y consecutivo, según SCRUM-427 |
| `CodigoCorto` | `string` | `YY-empresaId-usuarioId-consecutivo` |
| `Consecutivo` | `int` | contador bloqueado e incrementado en backend |
| `AliasExpediente` | `string?` | valor opcional normalizado del request |
| `FechaRetencionGestion` | `DateTime?` | regla TRD/TVD existente |
| `FechaRetencionCentral` | `DateTime?` | regla TRD/TVD existente |

## Filtros de referencia implementados

| Tabla | Filtros aplicados |
|---|---|
| `ra_tipo_expediente` | ID solicitado y `ESTADO_TIPO = 1` |
| `ra_registro_instrumento_archivistico` | instrumento, activo y organigrama solicitado |
| `ra_de_tipos_ciclos_archivo` | ciclo y `estado_ciclo_archivo = idTipoInstrumento` |
| `areas_depart_radicacion` | área, organigrama y estado activo |
| `series_documentales` | serie, instrumento y área |
| `subseries_documentales` | subserie y serie, cuando se informa |
| `tipo_unidad_conservacion` | tipo y `ACTIVO_PARA_EXPEDIENTE = 1`, cuando se informa |
| `ra_de_fondo_documental` | fondo y estado activo, cuando se informa |
| `remit_dest_interno` | responsable activo; autor por usuario autenticado |

Todas las consultas usan `QueryOptions`, diccionarios de parámetros y el alias obtenido del claim; el cliente no envía tabla, columna ni alias de conexión.

## SCRUM-426 — diagnóstico seguro

| Símbolo | Parámetros / retorno | Responsabilidad y verificación |
|---|---|---|
| `CrearExpedienteDiagnostic.From` | `Exception exception, string stage, string? operation` → `CrearExpedienteDiagnostic` | Proyecta contexto y causa disponibles a valores seguros; pruebas de proveedor, fallback y entradas hostiles. |
| `CrearExpedienteDiagnostic.ToMetadata` | sin argumentos → `Dictionary<string,object?>` | TechnicalCode/TechnicalDetail; Stage/Operation solo conocidos; flags secundarios solo verdaderos. |
| `ExpedienteWriteException` | operación, código, causa y compensación opcionales | Conserva causas en memoria; no es DTO ni servicio registrable. |
| `ExpedienteWriteException.ClassifyProviderCause` | `Exception` → `ExpedientePersistenceCause` | Recorre cadena principal y clasifica números MySQL conocidos en Repository. |
| `PreserveInitializationFailure` | `Exception principal, Action cleanup` → contexto interno | Frontera privada para preservar escritura temporal y limpieza fallida; sin abstracción global de filesystem. |
| `EnsureSuccess<T>` | `QueryResult<T>` → `void` | Retención conserva código exterior y causa interna; el consumidor compartido evita registrar esa cadena. |

`QueryResult.Cause` ya era interno; no se modifica el DTO público ni se introduce una dependencia de DI para estos valores puros. Las interfaces de servicio/repositorio y los marcadores CODE-REF existentes conservan sus firmas.

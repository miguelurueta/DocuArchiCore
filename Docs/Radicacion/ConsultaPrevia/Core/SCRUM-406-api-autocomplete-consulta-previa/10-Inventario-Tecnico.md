# Inventario técnico AS-BUILT

## Alcance revisado

Se revisó exclusivamente el autocomplete de SCRUM-406 y sus dependencias directas en `DocuArchi.Api`, `MiApp.Services`, `MiApp.Repository`, `MiApp.DTOs`, `MiApp.Models` y su coordinación en `DocuArchiCore`. Los demás endpoints del controller no forman parte de esta afirmación de cobertura.

## API, servicios y persistencia

| Tipo | Ruta del archivo | Clase o interfaz | Nombre exacto | Parámetros y tipos | Retorno | Descripción | Relaciones o dependencias |
|---|---|---|---|---|---|---|---|
| Endpoint POST `/api/radicacion/consulta-previa/plantillas/{idPlantilla:long}/campos/{nombreCanonico}/autocomplete`; `[Authorize]` | DocuArchi.Api: `Controllers/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoController.cs` | `ConsultaPreviaRadicadoController` | `GetAutocompleteAsync` | `long idPlantilla`; `string nombreCanonico`; body `ConsultaPreviaRadicadoAutocompleteRequestDto request`; `CancellationToken cancellationToken` | `Task<ActionResult<AppResponses<ConsultaPreviaRadicadoAutocompleteResponseDto>>>` | Valida body y claims `defaulalias`/`usuarioid`; traduce resultado a HTTP. | Claim service, fachada, error factory. |
| Interfaz fachada | MiApp.Services: `Service/Radicacion/ConsultaPrevia/Core/IConsultaPreviaRadicadoService.cs` | `IConsultaPreviaRadicadoService` | `GetAutocompleteAsync` | `long`; `string`; request DTO; `string defaultDbAlias`; `long usuarioId`; `string requestId`; `CancellationToken` | `Task<AppResponses<ConsultaPreviaRadicadoAutocompleteResponseDto>>` | Contrato de fachada. | `ConsultaPreviaRadicadoService`. |
| Implementación fachada | MiApp.Services: `Service/Radicacion/ConsultaPrevia/Core/ConsultaPreviaRadicadoService.cs` | `ConsultaPreviaRadicadoService` | `GetAutocompleteAsync` | Igual a interfaz | Igual a interfaz | Delega o retorna failure si no se configuró autocomplete. | Servicio de aplicación. |
| Interfaz aplicación | MiApp.Services: `Service/Radicacion/ConsultaPrevia/Autocomplete/IConsultaPreviaRadicadoAutocompleteService.cs` | `IConsultaPreviaRadicadoAutocompleteService` | `GetAutocompleteAsync` | Igual a fachada | Igual a fachada | Contrato del caso de uso. | Implementación de aplicación. |
| Implementación aplicación | MiApp.Services: `Service/Radicacion/ConsultaPrevia/Autocomplete/ConsultaPreviaRadicadoAutocompleteService.cs` | `ConsultaPreviaRadicadoAutocompleteService` | `GetAutocompleteAsync` | Igual a fachada | Igual a fachada | Valida, obtiene estructura, resuelve policy/provider y proyecta DTO. | Estructura, catálogo, providers, factory. |
| Interfaz catálogo | MiApp.Services: `Service/Radicacion/ConsultaPrevia/Autocomplete/ConsultaPreviaRadicadoAutocompleteCatalog.cs` | `IConsultaPreviaRadicadoAutocompleteCatalog` | `Resolve` | `string nombreCanonico`; `IReadOnlyList<ConsultaPreviaRadicadoCampoDto> campos` | `ConsultaPreviaRadicadoAutocompletePolicy?` | Contrato de estrategia. | Catálogo concreto. |
| Implementación catálogo | misma ruta | `ConsultaPreviaRadicadoAutocompleteCatalog` | `Resolve` | Igual a interfaz | Igual a interfaz | Allowlist fija/dinámica; rechaza no visible/no resuelto/fecha. | Field resolver. |
| Interfaz resolver | MiApp.Services: `Service/Radicacion/ConsultaPrevia/Fields/ConsultaPreviaRadicadoFieldResolver.cs` | `IConsultaPreviaRadicadoFieldResolver` | `ResolveAllowedFields` | `IReadOnlyList<ConsultaPreviaRadicadoCampoDto>` | `IReadOnlyList<ConsultaPreviaRadicadoCampoPermitido>` | Contrato de resolución backend de columnas. | Resolver concreto. |
| Implementación resolver | misma ruta | `ConsultaPreviaRadicadoFieldResolver` | `ResolveAllowedFields` | Igual a interfaz | Igual a interfaz | Mapea columnas fijas o dinámicas DIGITACION seguras. | DTO/modelo permitido. |
| Interfaz provider | MiApp.Services: `Service/Radicacion/ConsultaPrevia/Autocomplete/IConsultaPreviaRadicadoAutocompleteService.cs` | `IConsultaPreviaRadicadoAutocompleteProvider` | `GetValuesAsync` | `ConsultaPreviaRadicadoAutocompleteQuery`; alias; requestId; token | `Task<ConsultaPreviaRadicadoAutocompleteResult>` | Contrato común; propiedad `Strategy`. | Cuatro providers. |
| Provider | MiApp.Services: `Service/Radicacion/ConsultaPrevia/Autocomplete/ConsultaPreviaRadicadoAutocompleteProviders.cs` | `ConsultaPreviaRadicadoDistinctValuesProvider` | `GetValuesAsync` | Igual a interfaz | Igual a interfaz | `distinct_values`; delegación directa. | Repository. |
| Provider | misma ruta | `ConsultaPreviaRadicadoNumberProvider` | `GetValuesAsync` | Igual a interfaz | Igual a interfaz | `radicado`; exige `r.Consecutivo_Rad`. | Repository. |
| Provider | misma ruta | `ConsultaPreviaRadicadoRemitenteProvider` | `GetValuesAsync` | Igual a interfaz | Igual a interfaz | `remitente`; exige `r.Remitente_Cor`. | Guard/repository. |
| Provider | misma ruta | `ConsultaPreviaRadicadoDestinatarioProvider` | `GetValuesAsync` | Igual a interfaz | Igual a interfaz | `destinatario`; exige `r.Destinatario_Cor`. | Guard/repository. |
| Interfaz repository | MiApp.Repository: `Repositorio/Radicador/ConsultaPrevia/Autocomplete/ConsultaPreviaRadicadoAutocompleteRepository.cs` | `IConsultaPreviaRadicadoAutocompleteRepository` | `GetDistinctValuesAsync` | query; alias; requestId; token | `Task<ConsultaPreviaRadicadoAutocompleteResult>` | Contrato de persistencia. | Repository concreto. |
| Implementación repository | misma ruta | `ConsultaPreviaRadicadoAutocompleteRepository` | `GetDistinctValuesAsync` | Igual a interfaz | Igual a interfaz | `QueryOptions` parametrizado sobre `rad_gestion AS r`; deduplica y calcula `HasMore`. | `IDapperCrudEngine`. |
| Extensión DI | DocuArchi.Api: `Infrastructure/DependencyInjection/ConsultaPreviaRadicadoServiceCollectionExtensions.cs` | `ConsultaPreviaRadicadoServiceCollectionExtensions` | `AddConsultaPreviaRadicado` | `IServiceCollection`; `IConfiguration` | `IServiceCollection` | Registra grafo scoped y cuatro providers. | Contenedor ASP.NET Core. |

## DTOs y modelos

| Tipo | Ruta del archivo | Clase o interfaz | Nombre exacto | Parámetros y tipos | Retorno | Descripción | Relaciones o dependencias |
|---|---|---|---|---|---|---|---|
| DTO entrada | MiApp.DTOs: `DTOs/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoDtos.cs` | `ConsultaPreviaRadicadoAutocompleteRequestDto` | Propiedades | `Tipo: string` obligatorio lógico; `Texto: string` mínimo 2; `Limite: int?` 1..50; `Contexto: IReadOnlyDictionary<string,object?>` debe estar vacío | No aplica | Body público; nunca recibe alias, tabla ni columna. Validación en service, no DataAnnotations. | Controller/service. |
| DTO salida | misma ruta | `ConsultaPreviaRadicadoAutocompleteResponseDto` | Propiedades | `NombreCanonico: string`; `Items: IReadOnlyList<ConsultaPreviaRadicadoAutocompleteItemDto>`; `HasMore: bool` | No aplica | Payload público. | Item DTO. |
| DTO item | misma ruta | `ConsultaPreviaRadicadoAutocompleteItemDto` | Propiedades | `Value: string`; `Label: string` | No aplica | Opción; ambos reciben el mismo valor. | Response DTO. |
| Modelo query | MiApp.Models: `Models/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoModels.cs` | `ConsultaPreviaRadicadoAutocompleteQuery` | Propiedades | `IdPlantilla: long`; `Tipo: string`; `Texto: string`; `Limite: int`; `Campo: ConsultaPreviaRadicadoCampoPermitido` | No aplica | Entrada interna. | Service/provider/repository. |
| Modelo resultado | misma ruta | `ConsultaPreviaRadicadoAutocompleteResult` | Propiedades | `Values: IReadOnlyList<string>`; `HasMore: bool` | No aplica | Resultado interno. | Repository/provider/service. |
| Modelo fila | misma ruta | `ConsultaPreviaRadicadoAutocompleteRow` | `Value` | `object?` | No aplica | Materialización de consulta. | Repository. |

## Límites verificables

- `IDapperCrudEngine` es dependencia fuera del alcance funcional inventariado; no se afirma cobertura de su API completa.
- La prueba estructural valida existencia, ownership y firmas, pero no demuestra por sí sola fidelidad conductual completa ni cobertura de todos los casos de uso.
- No se revisaron los endpoints de estructura, query, detalle, copia, anexo o relación del mismo controller.
- El token se comprueba antes del motor; la llamada observada a `GetAllAsync` no recibe `CancellationToken`.
- La evidencia E2E existente cubre el ambiente/tenant ejecutado, no todos los tenants ni motores.

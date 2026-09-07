# Funciones y responsabilidades

Cada ficha cubre los campos exigidos por `backend-architecture-review`: ubicación, firma, responsabilidad, parámetros, retorno, errores, validaciones, dependencias, observabilidad, pruebas y compatibilidad.

Campos normalizados para validación automática: Ruta, Firma, Responsabilidad, Parametros, Retorno, Errores, Dependencias, Observabilidad y Pruebas.

## Frontera HTTP

### `ContextoDocumentalRadicadoController.Get`

- Ruta/Repo/Namespace: `DocuArchi.Api/Controllers/GestorDocumental/ContextoDocumental/ContextoDocumentalRadicadoController.cs`; `DocuArchi.Api`; `DocuArchi.Api.Controllers.GestorDocumental.ContextoDocumental`.
- Firma: `Task<ActionResult<AppResponses<ContextoDocumentalRadicadoDto?>>> Get(string radicado, ContextoDocumentalRadicadoQueryDto query, CancellationToken cancellationToken)`.
- Responsabilidad: obtener claims confiables, construir el request, delegar al servicio y mapear a HTTP.
- Parámetros: radicado route; módulo, fuente, tipo y ruta/tarea query; cancelación.
- Retorno/errores: 200 con `AppResponses<ContextoDocumentalRadicadoDto?>`; 400/401/403/404/409/500 mediante catálogo/factory.
- Validaciones: `usuarioid` positivo, `defaulalias` y alias Workflow condicional; `[Authorize]` resuelve falta de autenticación.
- Dependencias: `IClaimValidationService`, `IContextoDocumentalRadicadoService`.
- Observabilidad: propaga `HttpContext.TraceIdentifier` como requestId.
- Pruebas: atributos/ruta/responses, claims inválidos, success y errores catalogados.
- Compatibilidad: endpoint aditivo; sin cambios a rutas legacy ni JSON global.

### `ContextoDocumentalRadicadoController.MapError`

- Firma: `ActionResult<AppResponses<ContextoDocumentalRadicadoDto?>> MapError(string code, string requestId)`.
- Responsabilidad/retorno: crear envelope seguro y HTTP status desde descriptor.
- Errores/validaciones: código desconocido cae en Unexpected; conserva/genera requestId.
- Dependencias/pruebas: `ContextoDocumentalErrorResponseFactory`; factory, status, fallback y sanitización.

## Aplicación

### `ContextoDocumentalRadicadoService.ResolveAsync`

- Ruta/Repo/Namespace: `MiApp.Services/Service/GestorDocumental/ContextoDocumental/ContextoDocumentalService.cs`; `MiApp.Services`; namespace homónimo.
- Firma: `Task<ContextoDocumentalServiceResult> ResolveAsync(ContextoDocumentalRequest request, CancellationToken cancellationToken)`.
- Responsabilidad: validar semántica, seleccionar exactamente un resolver, producir DTO y catalogar fallos.
- Parámetros: radicado, módulo/fuente/tipo, ruta/tarea, usuario, aliases, requestId y cancelación.
- Retorno: resultado con success, HTTP status, code y data opcional.
- Errores: propaga cancelación; inesperados → `GD_DOCUMENT_CONTEXT_UNEXPECTED`/500.
- Validaciones: sólo CONSULTA; fuente obligatoria; exclusividad por fuente; tipo entrante/saliente; resolver único.
- Dependencias: `IEnumerable<IContextoDocumentalResolver>`, logger.
- Observabilidad: requestId, usuario, resolver, hash de radicado, etapa, duración, cantidad, code/status.
- Pruebas: combinaciones, resolver exclusivo, 404/409/500, mapping y logs sanitizados.
- Compatibilidad: no usa sesión ni `contextToken`.

### `RadicacionContextResolver.ResolveAsync`

- Clase/firma: `RadicacionContextResolver`; `Task<ContextoDocumentalQueryResult> ResolveAsync(ContextoDocumentalRequest request, CancellationToken cancellationToken)`.
- Responsabilidad: resolver candidatos de Radicación y completar su campo configurado.
- Retorno/errores: estados controlados; campo ausente → InvalidConfiguration; infraestructura sube al servicio.
- Validaciones: tipo es filtro; no limita al estado activo ni escoge arbitrariamente.
- Dependencias: `IContextoDocumentalRepository`.
- Pruebas: entrante/saliente, omitido, mismatch, históricos equivalentes/conflictivos y campo inválido.

### `WorkflowContextResolver.ResolveAsync`

- Clase/firma: `WorkflowContextResolver`; misma firma de resolver.
- Responsabilidad: delegar ruta+tarea con aliases confiables.
- Validaciones/errores: tipo ausente, ids positivos, alias Workflow; preserva NotFound/Ambiguous/Mismatch.
- Dependencias: `IContextoDocumentalRepository`.
- Observabilidad/pruebas: resolver, ruta/tarea; ausente/duplicada, mismatch, identificador inseguro y radicado externo.

## Persistencia

Ruta común: `MiApp.Repository/Repositorio/GestorDocumental/ContextoDocumental/IContextoDocumentalRepository.cs`; repo `MiApp.Repository`; clase `ContextoDocumentalRepository`.

### `ResolveRadicacionAsync`

- Firma: `Task<ContextoDocumentalQueryResult> ResolveRadicacionAsync(string radicado, string? tipo, string defaultAlias, CancellationToken cancellationToken)`.
- Responsabilidad: consultar candidatos y detectar ambigüedad.
- Retorno: NotFound/Ready/Ambiguous con candidatos normalizados.
- Validaciones: entradas; tipo `entrante/saliente` → legacy `1/2`; equivalencia por radicado/tipo/gabinete/tarea.
- Dependencias: `IDapperCrudEngine.GetAllAsync<RadicacionRow>` y `QueryOptions` parametrizado.
- Errores: failure del engine lanza infraestructura, nunca lista vacía.
- Pruebas: filtros, mapeo 1/2, duplicados y fallo de engine.
- Compatibilidad: MySQL 5.1, sin EF/conexión manual.

### `ResolveCampoRadicadoAsync`

- Firma: `Task<string?> ResolveCampoRadicadoAsync(string nombreGabinete, string documentAlias, CancellationToken cancellationToken)`.
- Responsabilidad: resolver el único `CAMPO_RADICADO=1`.
- Retorno: campo o null; duplicado/no permitido produce configuración inválida.
- Validaciones: límite 2 y allowlist `RADICADO|ENLASE|NUMERORADICA|RECIBOCAJA`.
- Dependencias: `QueryAsync<FieldRow>`, `QueryOptions`, catálogo central.
- Pruebas: cero, único, duplicado y arbitrario.

### `ResolveWorkflowAsync`

- Firma: `Task<ContextoDocumentalQueryResult> ResolveWorkflowAsync(string radicado, int idRutaWorkflow, int idTareaWorkflow, string workflowAlias, string documentAlias, CancellationToken cancellationToken)`.
- Responsabilidad: resolver ruta, tarea, gabinete y campo sin identificadores físicos del cliente.
- Retorno: NotFound/Ready/Ambiguous/InvalidConfiguration/WorkflowMismatch.
- Validaciones: ids positivos; ruta `^[A-Za-z_][A-Za-z0-9_]*$`; límite 2; radicado case-insensitive.
- Dependencias: DapperCrud/QueryOptions sobre `rutas_workflow`, `DAT_ADIC_TAR*`, `configuracion_gabinete`, `detalle_gabienete`.
- Errores/observabilidad: separa configuración/mismatch/infraestructura; servicio registra ruta/tarea sin SQL.
- Pruebas: inyección en identificador, duplicados, mismatch, gabinete y campo.
- Compatibilidad: `CAST AS CHAR` para driver legacy.

### `QueryAsync<T>`

- Firma: `Task<T[]> QueryAsync<T>(QueryOptions options, CancellationToken cancellationToken) where T : class`.
- Responsabilidad: lectura homogénea diferenciando cero filas de fallo.
- Retorno: arreglo sólo si `Success=true`; caso contrario lanza error sanitizable.
- Pruebas: vacío/no vacío, failure y cancelación.

## Políticas, errores e integración

### `ContextoDocumentalPolicyCatalog.IsAllowedRadicadoField`

- Ruta/Repo: `MiApp.Models/Models/GestorDocumental/ContextoDocumental/ContextoDocumentalModels.cs`; `MiApp.Models`.
- Firma: `bool IsAllowedRadicadoField(string? value)`.
- Responsabilidad: allowlist única. Retorna false para vacío/desconocido; compara sin distinguir mayúsculas.
- Pruebas: cuatro permitidos, espacios/casing y arbitrario.

### `ContextoDocumentalErrorDescriptors.Resolve` / `ContextoDocumentalErrorResponseFactory.Build`

- Ruta: `MiApp.Services/Service/GestorDocumental/ContextoDocumental/ContextoDocumentalErrors.cs`.
- Firmas: `ContextoDocumentalErrorDescriptor Resolve(string? code)`; `AppResponses<ContextoDocumentalRadicadoDto?> Build(string code, string? requestId)`.
- Responsabilidad: code/type/field/UserMessage/status/metaStatus y envelope seguro.
- Validaciones: fallback Unexpected; requestId vacío → GUID; jamás incorpora excepción, SQL, ruta o secreto.
- Pruebas: unicidad/completitud, status, fallback, Code/UserMessage/requestId y sanitización.

### `ListaDocumentosRadicadoService.SolicitaListaDocumentosRadicadosTreeAsync`

- Ruta: `MiApp.Services/Service/GestorDocumental/Documentos/ListaDocumentosRadicados/ListaDocumentosRadicadoService.cs`.
- Responsabilidad: reconocer CONSULTA en lectura, validar campo central y entregar tabla/paginación sin acciones mutables.
- Dependencias: repository de listado y catálogo de contexto.
- Pruebas/compatibilidad: regresión de módulos/scopes y E2E real con tres documentos; conserva `AppResponses<object>`.

### `GestorDocumentalServiceCollectionExtensions.AddGestorDocumental`

- Ruta: `DocuArchi.Api/Infrastructure/DependencyInjection/GestorDocumentalServiceCollectionExtensions.cs`.
- Firma: `IServiceCollection AddGestorDocumental(IServiceCollection services, IConfiguration configuration)`.
- Responsabilidad: composición modular; `AddContextoDocumental` registra scoped repository, dos resolvers y service.
- Pruebas: grafo resoluble y ambos resolvers registrados; `Program.cs` no acumula registros.

Las funciones mecánicas privadas (`Error`, `ValidationError`, `HashRadicado`) se prueban a través de la API pública: status/code, log y hash sin radicado plano. Los row models privados son proyecciones, no contratos externos.

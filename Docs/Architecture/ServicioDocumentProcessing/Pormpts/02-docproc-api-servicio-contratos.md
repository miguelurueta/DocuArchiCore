# Prompt 02 - API y servicio de consumo Document Processing

## ESTANDAR ENTERPRISE OPSXJ OBLIGATORIO

Este prompt debe cumplir `opsxj prompt-review`.

Rutas canonicas:

- `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`
- `MiApp.DTOs/DTOs/<Dominio>/<Componente>/`
- `MiApp.Models/Models/<Dominio>/<Componente>/`
- `MiApp.Services/Service/<Dominio>/<Componente>/`
- `MiApp.Repository/Repositorio/<Dominio>/<Componente>/`
- `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`

Si crea/modifica API/controller debe exigir `[ApiController]`, `[Authorize]`, `AppResponses<T>`, Swagger/OpenAPI, controller sin SQL, No acceso directo a repositories desde controller, Delegar a service/use case, ErrorCatalog, ErrorDescriptor, ErrorResponseFactory, Sanitizacion, `requestId`, `usuarioId`, `errorCode`, `metaStatus`, `Code`, `UserMessage`.

Repository: usar `DapperCrudEngine`, `QueryOptions`, prohibir Entity Framework y SQL concatenado.

DI: usar extension method modular. Program.cs debe limitarse a una llamada de alto nivel, por ejemplo `builder.Services.Add<Modulo>(builder.Configuration)`. Prohibido registrar servicios uno a uno en Program.cs.

Documentacion tecnica obligatoria en:

`Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`

Archivos minimos:

01-Resumen.md
02-Cambios-Tecnicos.md
03-Funciones.md
04-Contratos.md
05-Pruebas.md
06-Observabilidad.md
02-Modelo-De-Requerimientos.md
05-Contratos-Api.md
06-Documento-Tecnico-Frontend.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md

Los archivos que no apliquen deben existir y explicar `No aplica` con justificacion tecnica. Documentar funciones, parametros, retorno y errores. Si es FIX/actualizacion/deuda tecnica, ubicar y actualizar documentacion existente o solicitar ruta al usuario si no se encuentra.

Pruebas obligatorias: build, unit, focal, contract si hay API/DTO, DI si hay registros, repository si hay repositorios, E2E real en `Tools/e2e-agent/` cuando aplique.

Observabilidad: incluir `requestId`, `usuarioId`, `operationId`, `stableSourceId`, `durationMs`, `errorCode`, `metaStatus`, `Code`, `UserMessage`. No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible.

## LIMITE DE ALCANCE SOBRE ESTRUCTURA EXISTENTE

Este prompt implementa la API publica segura y el servicio de consumo de Document Processing. No debe implementar upload por chunks, OCR real, Office real ni routing profundo de procesadores en esta fase.

Reglas obligatorias:

- Document Processing debe ser la unica API publica para consumo OCR/Office.
- No crear endpoint publico separado para OCR u Office.
- No recibir binarios grandes directamente.
- No implementar otro upload chunk.
- No exponer rutas fisicas.
- No decidir OCR/Office desde el cliente.
- No hardcodear permisos ni claims.
- No crear nuevos servicios, DTOs, helpers, repositories ni clases extensas sueltas en la raiz de un directorio que ya tiene subcarpetas especializadas.
- Si se modifica un archivo existente en raiz, debe ser por fachada, compatibilidad o wiring minimo; no agregar ahi responsabilidades extensas.

Organizacion esperada para componentes nuevos, ajustable al patron real del repo:

- `DocumentProcessing/Api/`
- `DocumentProcessing/Contracts/`
- `DocumentProcessing/Security/`
- `DocumentProcessing/Status/`
- `DocumentProcessing/Artifacts/`

Regla equivalente para documentacion:

- Cada prompt debe crear su propia carpeta tecnica.
- Dentro de esa carpeta, usar subcarpetas especializadas cuando aplique: `Sql/`, `Diagramas/`, `Evidencias/`, `Contratos/`, `Pruebas/`.
- La documentacion raiz del servicio `Docs/Architecture/ServicioDocumentProcessing/README.md` solo debe actuar como indice/arquitectura viva, no como contenedor unico de evidencia del prompt.
## ENTREGABLE FINAL

Reportar archivos modificados, SQL/migraciones, carpeta tecnica creada, documentacion actualizada, pruebas con comandos exactos, E2E o razon si no aplica, riesgos residuales y evidencia de `opsxj prompt-review` sin blockers.

## ROL ESPERADO
Arquitecto senior API-first .NET para endpoints criticos, contratos AppResponses y seguridad por claims.

## CONTEXTO
Depende del Prompt 01. Document Processing debe ser la unica API publica para consumo OCR/Office.

## OBJETIVO
Crear API y IDocumentProcessingService para crear jobs, consultar estado, consultar artefactos, retry y cancel.

## RESTRICCIONES CRITICAS
- No recibir binarios grandes directamente.
- No implementar otro upload chunk.
- No exponer rutas fisicas.
- No decidir OCR/Office en cliente.
- No hardcodear permisos.

## ESTRUCTURA AFECTADA
- DocuArchi.Api/Controllers/<Dominio>/<Componente>/
- MiApp.DTOs/DTOs/<Dominio>/<Componente>/
- MiApp.Services/Service/<Dominio>/<Componente>/DocumentProcessing/Api/
- DI modular.

## RUTA ESPERADA DE LOS NUEVOS SERVICIOS
- DocumentProcessingController
- IDocumentProcessingService
- DTOs submit/status/artifacts/retry/cancel.

## ENDPOINTS ESPERADOS

Rutas sugeridas, ajustables al patron de versionamiento real del repo:

- `POST /api/document-processing/jobs`
- `GET /api/document-processing/jobs/{operationId}/status`
- `GET /api/document-processing/jobs/{operationId}/artifacts`
- `POST /api/document-processing/jobs/{operationId}/retry`
- `POST /api/document-processing/jobs/{operationId}/cancel`

Reglas para controller:

- usar `[ApiController]`;
- usar `[Authorize]`;
- retornar `AppResponses<T>`;
- documentar Swagger/OpenAPI;
- no ejecutar SQL;
- no acceder repositories directamente;
- delegar en `IDocumentProcessingService`;
- usar `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory` o patron equivalente existente;
- sanitizar errores y no exponer rutas fisicas.

## DTOS ESPERADOS

Crear DTOs en `MiApp.DTOs` solo si ese es el patron real del repo. Si el repo usa contratos internos en otra capa, documentar la decision.

### Submit

`DocumentProcessingSubmitRequestDto`:

- `string SourceType`
- `string SourceRef`
- `string? OperationId`
- `string? RequestedProcessorType`
- `Dictionary<string, string>? Metadata`

`SourceType` permitido:

- `temporary-upload`
- `stored-document`
- `physical-path`

`DocumentProcessingSubmitResponseDto`:

- `long DocprocJobId`
- `string OperationId`
- `string Status`
- `string SourceType`
- `string StableSourceId`
- `string? ProcessorType`
- `DateTime SubmittedAt`
- `string? UserMessage`

### Status

`DocumentProcessingStatusResponseDto`:

- `long DocprocJobId`
- `string OperationId`
- `string Status`
- `string SourceType`
- `string StableSourceId`
- `string? ProcessorType`
- `long? ProcessorJobId`
- `DateTime CreatedAt`
- `DateTime? StartedAt`
- `DateTime? FinishedAt`
- `string? ErrorCode`
- `string? UserMessage`

### Artifacts

`DocumentProcessingArtifactsResponseDto`:

- `long DocprocJobId`
- `string OperationId`
- `IReadOnlyList<DocumentProcessingArtifactItemDto> Items`

`DocumentProcessingArtifactItemDto`:

- `long ArtifactId`
- `string ArtifactType`
- `string? MimeType`
- `ulong? SizeBytes`
- `string? ArtifactHash`
- `string? LogicalRef`
- `DateTime CreatedAt`

Regla: no devolver path fisico. `LogicalRef` debe ser identificador seguro o referencia logica.

### Retry y Cancel

`DocumentProcessingRetryRequestDto`:

- `string Reason`
- `Dictionary<string, string>? Metadata`

`DocumentProcessingRetryResponseDto`:

- `long DocprocJobId`
- `string OperationId`
- `string Status`
- `bool Accepted`
- `string? UserMessage`

`DocumentProcessingCancelRequestDto`:

- `string Reason`
- `Dictionary<string, string>? Metadata`

`DocumentProcessingCancelResponseDto`:

- `long DocprocJobId`
- `string OperationId`
- `string Status`
- `bool Accepted`
- `string? UserMessage`

## CONTRATO DE SERVICIO ESPERADO

`IDocumentProcessingService` debe exponer metodos equivalentes a:

```csharp
Task<AppResponses<DocumentProcessingSubmitResponseDto>> SubmitAsync(DocumentProcessingSubmitRequestDto request, CancellationToken cancellationToken);
Task<AppResponses<DocumentProcessingStatusResponseDto>> GetStatusAsync(string operationId, CancellationToken cancellationToken);
Task<AppResponses<DocumentProcessingArtifactsResponseDto>> GetArtifactsAsync(string operationId, CancellationToken cancellationToken);
Task<AppResponses<DocumentProcessingRetryResponseDto>> RetryAsync(string operationId, DocumentProcessingRetryRequestDto request, CancellationToken cancellationToken);
Task<AppResponses<DocumentProcessingCancelResponseDto>> CancelAsync(string operationId, DocumentProcessingCancelRequestDto request, CancellationToken cancellationToken);
```

Responsabilidades:

- validar modelo y `sourceType`;
- obtener `usuarioId`, `requestId` y claims reales;
- validar permisos/ownership;
- crear `operationId` si no viene;
- crear `ra_docproc_job`;
- registrar eventos `job_created`, `retry_requested`, `cancel_requested` cuando aplique;
- consultar estado y artefactos sin exponer rutas fisicas;
- no ejecutar OCR/Office real en este prompt.

## ERRORES Y PERMISOS

Errores minimos:

- `DOCPROC_INVALID_SOURCE_TYPE`
- `DOCPROC_SOURCE_NOT_FOUND`
- `DOCPROC_FORBIDDEN_SOURCE`
- `DOCPROC_INVALID_OPERATION_ID`
- `DOCPROC_JOB_NOT_FOUND`
- `DOCPROC_RETRY_NOT_ALLOWED`
- `DOCPROC_CANCEL_NOT_ALLOWED`
- `DOCPROC_ARTIFACT_NOT_FOUND`
- `DOCPROC_PHYSICAL_PATH_NOT_ALLOWED`
- `DOCPROC_INTERNAL_ERROR`

Permisos minimos por operacion:

- `submit temporary-upload`: usuario autenticado y ownership/permisos sobre upload final.
- `submit stored-document`: usuario autenticado y ownership/permisos sobre documento almacenado.
- `submit physical-path`: solo flujo interno autorizado; no disponible para cliente externo comun.
- `status`: usuario debe tener permiso sobre el job/documento.
- `artifacts`: usuario debe tener permiso sobre el job/documento; no exponer rutas fisicas.
- `retry`: permiso operativo especifico y estado reintentable.
- `cancel`: permiso operativo especifico y estado cancelable.

Regla: no usar permisos hardcodeados. Si falta integracion exacta con claims, dejar adaptador/resolver de permisos y documentar pendiente bloqueante, no simular exito.
## REPOSITORIOS
- D:\imagenesda\GestorDocumental\DocuArchiCore

## FLUJO OFICIAL
POST crea job con source temporary-upload, stored-document o physical-path interno. GET consulta status. GET artifacts devuelve referencias seguras. POST retry/cancel aplica permisos.

## OBSERVABILIDAD OBLIGATORIA
requestId, usuarioId, operationId, sourceType, stableSourceId, processorType, durationMs, errorCode, metaStatus, UserMessage.

## PRUEBAS OBLIGATORIAS

Pruebas unitarias/focales minimas:

- controller retorna `AppResponses<T>`.
- controller exige `[Authorize]`.
- controller no accede repositories directamente.
- `POST /jobs` valida `sourceType` permitido.
- `POST /jobs` rechaza binarios grandes directos.
- `POST /jobs` crea `ra_docproc_job` y evento `job_created`.
- `GET /status` devuelve job existente y `DOCPROC_JOB_NOT_FOUND` cuando no existe.
- `GET /artifacts` no devuelve rutas fisicas.
- `POST /retry` valida permiso y estado reintentable.
- `POST /cancel` valida permiso y estado cancelable.
- `physical-path` requiere autorizacion interna.
- errores usan `errorCode`, `metaStatus`, `Code`, `UserMessage`.
- Swagger/OpenAPI documenta contratos.
- DI registra controller/service mediante extension modular.
- contract tests para DTOs si cambia API publica.
- build completo del proyecto afectado.

## E2E

E2E API obligatorio sin ejecutar OCR/Office real todavia:

1. Autenticarse con mecanismo real/test-auth existente del repo, no claims hardcodeados dentro del servicio.
2. Ejecutar `POST /api/document-processing/jobs` con fuente `temporary-upload` fixture o fuente simulada controlada por resolver de pruebas.
3. Validar respuesta `AppResponses<DocumentProcessingSubmitResponseDto>`.
4. Validar insercion en `ra_docproc_job` y evento `job_created`.
5. Ejecutar `GET /api/document-processing/jobs/{operationId}/status`.
6. Ejecutar `GET /api/document-processing/jobs/{operationId}/artifacts` y validar que no hay rutas fisicas.
7. Ejecutar caso negativo `sourceType` invalido.
8. Ejecutar caso negativo `physical-path` sin permiso interno.
9. Ejecutar retry/cancel contra estados controlados si el modelo ya los soporta.

No cerrar la tarea si el E2E solo invoca service unitario sin pasar por API o si usa permisos hardcodeados.
## CARPETA DE DOCUMENTACION TECNICA OBLIGATORIA

Cada prompt debe crear su propia carpeta de documentacion tecnica bajo:

`Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`

Para Document Processing, mapear el placeholder corporativo a la carpeta concreta del servicio de arquitectura: `Docs/Architecture/ServicioDocumentProcessing/SCRUM-000-api-servicio-contratos/`. Esta ruta documental no autoriza crear una carpeta `Core/` dentro del codigo del servicio ni mover archivos por deuda tecnica. Mantener referencia cruzada en:

`Docs/Architecture/ServicioDocumentProcessing/README.md`

## DOCUMENTACION TECNICA OBLIGATORIA DEL CAMBIO
Documentar API, request/response, errores, permisos, Swagger, ejemplos y contratos.

## ACTUALIZAR DOCUMENTACION TECNICA EXISTENTE POR CODIGO DOCUMENTADO
Actualizar docs que describan llamadas directas a OCR/Office como API principal.

## CRITERIOS DE ACEPTACION
API segura, contratos documentados, tests pasan.

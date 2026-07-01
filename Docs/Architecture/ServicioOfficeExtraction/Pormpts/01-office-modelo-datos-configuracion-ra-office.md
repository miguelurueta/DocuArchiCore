# Prompt 01 - Modelo de datos y configuracion Office ra_office_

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

Si no crea API publica, debe documentar `No aplica API publica`; el consumo entra por `IDocumentProcessingService` o API Document Processing.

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

## ENTREGABLE FINAL

Reportar archivos modificados, SQL/migraciones, carpeta tecnica creada, documentacion actualizada, pruebas con comandos exactos, E2E o razon si no aplica, riesgos residuales y evidencia de `opsxj prompt-review` sin blockers.


## LIMITE DE ALCANCE SOBRE ESTRUCTURA EXISTENTE

Este prompt no corrige deuda tecnica estructural y no debe convertirse en un refactor de carpetas.

Reglas obligatorias de alcance:

- No mover servicios existentes como objetivo principal.
- No reorganizar archivos raiz de `DocumentExtraction/`.
- No tocar OCR ni rutas `Ocr/`.
- No implementar extraccion Office real; eso pertenece al prompt de servicio interno de formatos.
- No ejecutar LibreOffice ni convertir documentos reales en este prompt.
- No crear API publica Office.
- No migrar consumidores funcionales de Contexto Historico.
- No crear una capa `Core/` nueva para resolver deuda transversal.
- No mezclar configuracion Office con `ra_ocr_*`.

Ubicacion permitida para codigo nuevo de este prompt:

- Subcarpetas Office especializadas existentes o equivalentes: `Office/Configuration/`, `Office/Jobs/`, `Office/Artifacts/`.
- Si existe ruta reusable `DocumentProcessing/Office/`, usar subcarpetas equivalentes: `DocumentProcessing/Office/Configuration/`, `DocumentProcessing/Office/Jobs/`, `DocumentProcessing/Office/Artifacts/`.

Si se modifica un archivo existente en raiz, debe ser solo por compatibilidad minima, fachada o wiring necesario para resolver configuracion Office. No agregar ahi nuevas responsabilidades extensas.

Regla equivalente para documentacion:

- Cada prompt debe crear su propia carpeta tecnica.
- Dentro de esa carpeta, usar subcarpetas especializadas cuando aplique: `Sql/`, `Diagramas/`, `Evidencias/`, `Contratos/`, `Pruebas/`.
- La documentacion raiz del servicio `Docs/Architecture/ServicioOfficeExtraction/README.md` solo debe actuar como indice/arquitectura viva, no como contenedor unico de evidencia del prompt.

## ROL ESPERADO
Arquitecto senior .NET/MySQL especializado en extraccion documental Office, configuracion auditable y migraciones MySQL 5.1.

## CONTEXTO
Arquitectura base: Docs/Architecture/ServicioDocumentProcessing/README.md y Docs/Architecture/ServicioOfficeExtraction/README.md. Office Extraction es servicio interno, no API publica principal.

## OBJETIVO
Implementar modelo ra_office_ para motores, perfiles, jobs, artefactos y chunks de texto Office, con repositorios y resolver de configuracion.

## RESTRICCIONES CRITICAS
- No crear API publica Office.
- No mezclar con ra_ocr_.
- No ejecutar macros.
- No ejecutar OCR.
- Mantener fallback RespuestaHistoricalOfficeExtractionOptions.
- No hardcodear rutas LibreOffice como unica fuente.

## ESTRUCTURA AFECTADA
- MiApp.Services/.../DocumentExtraction/Office/
- MiApp.Models/.../DocumentProcessing/Office/
- MiApp.Repository/.../DocumentProcessing/Office/
- DocuArchi.Api/Infrastructure/DependencyInjection/

## MODELOS Y DTOS ESPERADOS

Este prompt debe acotar explicitamente modelos de persistencia, modelos internos y DTOs. No debe crear DTOs de extraccion Office real; esos pertenecen a prompts posteriores.

### Modelos de persistencia esperados

Ruta sugerida, ajustable al patron real del repo:

`MiApp.Models/Models/.../DocumentProcessing/Office/`

Modelos minimos:

- `OfficeEngineConfig`
- `OfficeProfileConfig`
- `OfficeJob`
- `OfficeArtifact`
- `OfficeTextChunk`

#### `OfficeEngineConfig`

Representa `ra_office_engine_config`.

Campos esperados:

- `long Id`
- `string EngineKey`
- `string Provider`
- `string DisplayName`
- `int TimeoutSeconds`
- `string? ExecutableConfigJson`
- `bool IsActive`
- `DateTime CreatedAt`
- `DateTime? UpdatedAt`

Responsabilidad: definir motores o herramientas Office disponibles, por ejemplo `OpenXmlDirect`, `ClosedXmlDirect`, `LibreOfficeHeadless`.

#### `OfficeProfileConfig`

Representa `ra_office_profile_config`.

Campos esperados:

- `long Id`
- `string ProfileKey`
- `long EngineConfigId`
- `string FileExtensions`
- `bool EnableTextExtraction`
- `bool EnableLegacyConversion`
- `int MaxChars`
- `int? MaxWorksheets`
- `int? MaxRowsPerSheet`
- `int? MaxCellsPerRow`
- `ulong? MaxConvertedFileBytes`
- `int ConversionTimeoutSeconds`
- `string OutputDocumentMode`
- `string? PdfaVersion`
- `string ConversionFailureAction`
- `string ArtifactPolicy`
- `bool IsActive`
- `DateTime CreatedAt`
- `DateTime? UpdatedAt`

Responsabilidad: definir perfiles por extension, limites de extraccion, conversion legacy, salida documental y politica de artefactos.

#### `OfficeJob`

Representa `ra_office_job`.

Campos esperados:

- `long Id`
- `string OperationId`
- `string StableSourceId`
- `string InputFilePath`
- `string? InputFileHash`
- `ulong? InputFileSizeBytes`
- `long? ProfileConfigId`
- `string Provider`
- `string Status`
- `int? TextLength`
- `int? SheetCount`
- `int? PageCount`
- `string? ConvertedFilePath`
- `int AttemptCount`
- `string? ErrorCode`
- `string? ErrorMessage`
- `string? SelectedConfigJson`
- `DateTime? StartedAt`
- `DateTime? FinishedAt`
- `DateTime CreatedAt`
- `DateTime? UpdatedAt`

Responsabilidad: registrar preparacion o ejecucion Office. En este prompt puede crearse/prepararse sin extraer documento real.

#### `OfficeArtifact`

Representa `ra_office_artifact`.

Campos esperados:

- `long Id`
- `long OfficeJobId`
- `string ArtifactType`
- `string ArtifactPath`
- `string? StorageProvider`
- `string? StorageRootKey`
- `string? RelativePath`
- `string? ArtifactHash`
- `ulong? SizeBytes`
- `string? MimeType`
- `string RetentionPolicy`
- `DateTime CreatedAt`

Responsabilidad: dejar lista la trazabilidad de artefactos Office para prompts posteriores. Debe homologar el patron OCR de archivo fisico interno + ruta relativa/logica + hash + metadata, sin guardar artefactos Office en `ra_ocr_*`. Este prompt no debe generar artefactos reales.

#### `OfficeTextChunk`

Representa `ra_office_text_chunk`.

Campos esperados:

- `long Id`
- `long OfficeJobId`
- `long ArtifactId`
- `int ChunkIndex`
- `string ChunkText`
- `string? ChunkHash`
- `int? CharStart`
- `int? CharEnd`
- `int? TokenCount`
- `int? PageNumber`
- `DateTime CreatedAt`

Responsabilidad: permitir consumo incremental del texto Office extraido, homologado al patron `ra_ocr_text_chunk`, pero persistido en tabla propia `ra_office_text_chunk`. Esta tabla guarda chunks de texto extraido; no debe confundirse con chunks de subida de archivos.

### Modelos internos esperados

Ruta sugerida:

`MiApp.Services/Service/.../DocumentProcessing/Office/Configuration/`

Modelos internos minimos:

- `OfficeEffectiveConfiguration`
- `OfficeConfigurationSnapshot`

#### `OfficeEffectiveConfiguration`

Configuracion efectiva devuelta por `IOfficeConfigurationResolver`.

Campos esperados:

- `string Provider`
- `string ProfileKey`
- `string FileExtensions`
- `bool EnableTextExtraction`
- `bool EnableLegacyConversion`
- `int MaxChars`
- `int? MaxWorksheets`
- `int? MaxRowsPerSheet`
- `int? MaxCellsPerRow`
- `ulong? MaxConvertedFileBytes`
- `int ConversionTimeoutSeconds`
- `string OutputDocumentMode`
- `string? PdfaVersion`
- `string ConversionFailureAction`
- `string ArtifactPolicy`
- `string? LibreOfficeExecutablePath`
- `string? ArtifactsRoot`
- `bool UsedFallback`
- `string? FallbackReason`

Responsabilidad: representar la configuracion ya resuelta desde DB o fallback `RespuestaHistoricalOfficeExtractionOptions`.

#### `OfficeConfigurationSnapshot`

Modelo serializable para `ra_office_job.selected_config_json`.

Campos esperados:

- `string Provider`
- `string ProfileKey`
- `long? EngineConfigId`
- `long? ProfileConfigId`
- `string FileExtensions`
- `bool EnableTextExtraction`
- `bool EnableLegacyConversion`
- `int MaxChars`
- `int ConversionTimeoutSeconds`
- `string OutputDocumentMode`
- `string? PdfaVersion`
- `string ConversionFailureAction`
- `string ArtifactPolicy`
- `bool UsedFallback`
- `string? FallbackReason`
- `DateTime ResolvedAt`

Responsabilidad: auditoria de la configuracion exacta usada para crear/preparar el job Office.

### DTOs internos esperados

Crear DTOs solo si el repo separa contratos internos en `MiApp.DTOs`. Si el patron local prefiere modelos internos de servicios, documentar la decision y no duplicar tipos.

Ruta sugerida cuando aplique:

`MiApp.DTOs/DTOs/.../DocumentProcessing/Office/`

DTOs minimos:

- `ResolveOfficeConfigurationRequestDto`
- `ResolveOfficeConfigurationResponseDto`
- `CreateOfficeJobRequestDto`
- `CreateOfficeJobResponseDto`
- `OfficeConfigurationSnapshotDto`

#### `ResolveOfficeConfigurationRequestDto`

Campos esperados:

- `string OperationId`
- `string StableSourceId`
- `string FileExtension`
- `string? RequestedProfileKey`
- `ulong? FileSizeBytes`
- `Dictionary<string, string>? Metadata`

#### `ResolveOfficeConfigurationResponseDto`

Campos esperados:

- `bool Success`
- `string Provider`
- `string ProfileKey`
- `long? EngineConfigId`
- `long? ProfileConfigId`
- `OfficeConfigurationSnapshotDto Snapshot`
- `bool UsedFallback`
- `string? FallbackReason`
- `string? ErrorCode`
- `string? UserMessage`

#### `CreateOfficeJobRequestDto`

Campos esperados:

- `string OperationId`
- `string StableSourceId`
- `string InputFilePath`
- `string? InputFileHash`
- `ulong? InputFileSizeBytes`
- `string FileExtension`
- `string? RequestedProfileKey`
- `Dictionary<string, string>? Metadata`

#### `CreateOfficeJobResponseDto`

Campos esperados:

- `long OfficeJobId`
- `string OperationId`
- `string StableSourceId`
- `string Status`
- `string Provider`
- `string ProfileKey`
- `bool UsedFallback`
- `string? ErrorCode`
- `string? UserMessage`

#### `OfficeConfigurationSnapshotDto`

Campos esperados:

- `string Provider`
- `string ProfileKey`
- `string FileExtensions`
- `bool EnableTextExtraction`
- `bool EnableLegacyConversion`
- `int MaxChars`
- `int ConversionTimeoutSeconds`
- `string OutputDocumentMode`
- `string? PdfaVersion`
- `string ConversionFailureAction`
- `string ArtifactPolicy`
- `bool UsedFallback`
- `DateTime ResolvedAt`

### Tipos que NO deben crearse en este prompt

No crear todavia:

- `OfficeExtractionRequestDto`
- `OfficeExtractionResultDto`
- `OfficeTextExtractionResultDto`
- `OfficeConversionResultDto`
- `OfficeArtifactResultDto`
- DTOs de lectura real, conversion real, artefactos generados o PDF/PDF-A generado.

Esos pertenecen a prompts posteriores porque implican extraccion, conversion o artefactos reales.
## RUTA ESPERADA DE LOS NUEVOS SERVICIOS
- IOfficeConfigurationRepository
- IOfficeConfigurationResolver
- IOfficeJobRepository
- IOfficeArtifactRepository
- IOfficeTextChunkRepository

## REPOSITORIOS
- D:\imagenesda\GestorDocumental\DocuArchiCore

## FLUJO OFICIAL
Document Processing resuelve ruta segura y selecciona Office. Office resuelve perfil ra_office_profile_config; si no hay perfil activo usa fallback options. Crea snapshot auditable.

## OBSERVABILIDAD OBLIGATORIA
Loggear requestId, usuarioId, operationId, stableSourceId, profileKey, provider, durationMs, errorCode, metaStatus. No registrar contenido documental.

## PRUEBAS OBLIGATORIAS
Unit tests resolver DB/fallback/perfil inactivo; repository tests; DI tests; build; prueba focal.

## E2E
No procesar Office real en este prompt. Validar resolucion de configuracion y snapshot.

## CARPETA DE DOCUMENTACION TECNICA OBLIGATORIA

Cada prompt debe crear su propia carpeta de documentacion tecnica bajo:

`Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`

Para Office Extraction, mapear el placeholder corporativo a la carpeta concreta del servicio de arquitectura: `Docs/Architecture/ServicioOfficeExtraction/SCRUM-000-modelo-datos-configuracion-ra-office/`. Esta ruta documental no autoriza crear una carpeta `Core/` dentro del codigo del servicio ni mover archivos por deuda tecnica. Mantener referencia cruzada en:

`Docs/Architecture/ServicioOfficeExtraction/README.md`

## DOCUMENTACION TECNICA OBLIGATORIA DEL CAMBIO
Actualizar Docs/Architecture/ServicioOfficeExtraction/README.md. Documentar DDL final, tablas afectadas, perfiles seed, fallback, servicios, flujo, observabilidad, pruebas y rollback.

## ACTUALIZAR DOCUMENTACION TECNICA EXISTENTE POR CODIGO DOCUMENTADO
Actualizar documentos que indiquen que Office solo se configura por appsettings o que no tiene trazabilidad ra_office_.

## CRITERIOS DE ACEPTACION
SQL ra_office_*, repositorios, resolver, fallback, build y pruebas pasan.



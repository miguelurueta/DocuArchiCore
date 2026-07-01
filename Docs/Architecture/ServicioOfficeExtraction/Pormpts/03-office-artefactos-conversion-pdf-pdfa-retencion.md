# Prompt 03 - Artefactos Office, conversion y retencion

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

Este prompt implementa artefactos, conversion documental y retencion para Office Extraction. No debe resolver deuda tecnica transversal ni reorganizar modulos no necesarios para cumplir este flujo.

Reglas obligatorias:

- No crear API publica Office.
- No invocar OCRmyPDF, Tesseract ni ningun motor OCR.
- No convertir siempre a PDF/PDF-A; la conversion depende del perfil `ra_office_profile_config`.
- No mover ni eliminar el extractor actual de Contexto Historico en esta fase.
- No romper consumidores existentes de `DocumentExtraction/Office`.
- No exponer rutas fisicas directamente a consumidores externos.
- No borrar logs de fallo ni manifiestos de auditoria.
- No ejecutar macros.
- No crear nuevos servicios, DTOs, helpers, repositories ni clases extensas sueltas en la raiz de un directorio que ya tiene subcarpetas especializadas.
- Si se modifica un archivo existente en raiz, debe ser por fachada, compatibilidad o wiring minimo; no agregar ahi responsabilidades extensas.
- Si se detecta deuda tecnica en raiz, documentarla como deuda existente y no ampliarla.

Organizacion esperada para componentes Office nuevos, ajustable al patron real del repo:

- `Office/Artifacts/`
- `Office/Conversion/`
- `Office/Retention/`
- `Office/Manifests/`
- `Office/Reports/` cuando aplique

Regla equivalente para documentacion:

- Cada prompt debe crear su propia carpeta tecnica.
- Dentro de esa carpeta, usar subcarpetas especializadas cuando aplique: `Sql/`, `Diagramas/`, `Evidencias/`, `Contratos/`, `Pruebas/`.
- La documentacion raiz del servicio `Docs/Architecture/ServicioOfficeExtraction/README.md` solo debe actuar como indice/arquitectura viva, no como contenedor unico de evidencia del prompt.
## ROL ESPERADO
Arquitecto senior de gestion documental y preservacion digital para conversion Office controlada.

## CONTEXTO
Depende de Prompts 01 y 02. Office puede generar artefactos: plain text, converted_docx, converted_pdf, converted_pdfa, logs y manifest.

## OBJETIVO
Implementar gestion de artefactos ra_office_artifact, conversion opcional a PDF/PDF-A por perfil y politicas de retencion.

## RESTRICCIONES CRITICAS
- No mezclar con OCRmyPDF OCR.
- No generar PDF/PDF-A siempre; solo por perfil.
- No borrar logs de fallo.
- No exponer rutas fisicas directamente.
- No ejecutar macros.

## ESTRUCTURA AFECTADA
- Office service.
- ra_office_artifact.
- LibreOffice converter.
- Document Processing artifact reflection si aplica.

## RUTA ESPERADA DE LOS NUEVOS SERVICIOS
- IOfficeArtifactStore
- IOfficeTextChunkService
- IOfficeDocumentConversionService
- IOfficeRetentionPolicyResolver

## CONTRATOS, MODELOS Y DESCRIPTORES ESPERADOS

Este prompt debe acotar contratos internos para registrar artefactos y conversiones. Los nombres pueden ajustarse al patron real del repo, pero no se debe omitir la separacion de responsabilidades.

### `IOfficeArtifactStore`

Responsabilidad: persistir y describir artefactos generados por Office Extraction.

Debe homologar el patron de `OcrArtifactStore`: escribir archivo fisico interno, calcular SHA256, calcular tamano, registrar metadata en `ra_office_artifact`, conservar `storage_provider`, `storage_root_key` y `relative_path`, y no exponer rutas fisicas a consumidores externos.

Metodo esperado, ajustable al patron async real del repo:

```csharp
Task<OfficeArtifactStoreResult> StoreAsync(OfficeArtifactStoreRequest request, CancellationToken cancellationToken);
```

Entrada minima `OfficeArtifactStoreRequest`:

- `long OfficeJobId`
- `string OperationId`
- `string StableSourceId`
- `string ArtifactType`
- `string? SourceFilePath`
- `string? Content`
- `string? FileName`
- `string Context`
- `string? MimeType`
- `string RetentionPolicy`
- `bool IsTemporary`
- `string DefaultDbAlias`
- `string Usuario`
- `Dictionary<string, string>? Metadata`

Salida minima `OfficeArtifactStoreResult`:

- `bool Success`
- `long? OfficeArtifactId`
- `string ArtifactType`
- `string InternalPath`
- `string StorageProvider`
- `string StorageRootKey`
- `string RelativePath`
- `string? ArtifactHash`
- `ulong? SizeBytes`
- `string RetentionPolicy`
- `DateTime? ExpiresAt`
- `string? ErrorCode`
- `string? UserMessage`

### `IOfficeTextChunkService`

Responsabilidad: segmentar el artefacto `plain_text` de Office para consumo incremental, homologado a `OcrTextChunkService`, pero persistiendo en `ra_office_text_chunk`.

Metodo esperado:

```csharp
Task<OfficeTextChunkResult> ChunkAsync(long officeJobId, long artifactId, string text, string defaultDbAlias, string usuario, CancellationToken cancellationToken);
```

Salida minima `OfficeTextChunkResult`:

- `bool Success`
- `int ChunkCount`
- `int CoveredCharacters`
- `string? ErrorCode`
- `string? ErrorMessage`

Reglas:

- Crear chunks con `chunk_index`, `chunk_text`, `chunk_hash`, `char_start`, `char_end`, `token_count` y `created_at`.
- Usar limites configurables equivalentes al OCR (`MaxCharsPerChunk`, `OverlapChars`) o documentar valores default.
- `ra_office_text_chunk` guarda chunks de texto extraido; no representa chunks de subida.
- No guardar chunks Office en `ra_ocr_text_chunk`.

### `IOfficeDocumentConversionService`

Responsabilidad: convertir documentos Office a artefactos normalizados cuando el perfil lo permita.

Metodo esperado:

```csharp
Task<OfficeConversionResult> ConvertAsync(OfficeConversionRequest request, CancellationToken cancellationToken);
```

Entrada minima `OfficeConversionRequest`:

- `long OfficeJobId`
- `string OperationId`
- `string StableSourceId`
- `string InputFilePath`
- `string InputExtension`
- `string OutputDocumentMode`
- `string? PdfaVersion`
- `string ArtifactsRoot`
- `string Provider`
- `int TimeoutSeconds`

Salida minima `OfficeConversionResult`:

- `bool Success`
- `string Status`
- `string OutputDocumentMode`
- `string? OutputFilePath`
- `string? OutputMimeType`
- `bool PdfaRequested`
- `bool PdfaValidated`
- `string? PdfaVersion`
- `string? StdoutLogPath`
- `string? StderrLogPath`
- `string? ManifestPath`
- `string? ErrorCode`
- `string? ErrorMessage`

### `IOfficeRetentionPolicyResolver`

Responsabilidad: resolver politica de retencion por tipo de artefacto y resultado operativo.

Entrada minima:

- `string ArtifactType`
- `string ArtifactPolicy`
- `string RetentionPolicy`
- `bool IsFailureArtifact`
- `DateTime CreatedAt`

Salida minima:

- `string EffectiveRetentionPolicy`
- `bool IsTemporary`
- `DateTime? ExpiresAt`
- `bool PreserveFailureLogs`

## TAXONOMIA DE ARTEFACTOS

No usar strings libres fuera de esta taxonomia sin documentar una extension formal:

- `plain_text`
- `converted_docx`
- `converted_pdf`
- `converted_pdfa`
- `conversion_stdout_log`
- `conversion_stderr_log`
- `conversion_manifest`
- `failure_log`
- `quality_report`

## PDF, PDF/A Y LIMITE CON OCR

PDF/PDF-A en este prompt es salida documental por conversion Office, no OCR.

Reglas:

- `output_document_mode = none` no genera PDF/PDF-A.
- `output_document_mode = pdf` genera PDF si el converter esta disponible.
- `output_document_mode = pdfa` genera PDF/A solo si el converter y la validacion disponible lo soportan.
- Si PDF/A no esta disponible, registrar `OFFICE_PDFA_UNAVAILABLE` o `OFFICE_PDFA_VALIDATION_FAILED` segun corresponda.
- No ejecutar OCR para convertir una imagen escaneada embebida en Office; ese flujo pertenece al servicio OCR.
- No simular exito PDF/A: debe existir archivo, hash, tamano y evidencia de validacion o estado controlado de no disponibilidad.

## ESTADOS Y ERRORES OPERATIVOS

Estados minimos de conversion/artefacto:

- `artifact_created`
- `conversion_started`
- `conversion_completed`
- `conversion_failed`
- `retention_applied`
- `retention_failed`
- `converter_unavailable`
- `pdfa_unavailable`

Errores minimos:

- `OFFICE_CONVERSION_DISABLED`
- `OFFICE_CONVERTER_UNAVAILABLE`
- `OFFICE_CONVERSION_FAILED`
- `OFFICE_CONVERSION_TIMEOUT`
- `OFFICE_PDFA_UNAVAILABLE`
- `OFFICE_PDFA_VALIDATION_FAILED`
- `OFFICE_ARTIFACT_WRITE_FAILED`
- `OFFICE_ARTIFACT_HASH_FAILED`
- `OFFICE_RETENTION_POLICY_NOT_FOUND`
- `OFFICE_RETENTION_APPLY_FAILED`

Regla: los logs de fallo y el manifiesto de conversion deben conservarse segun politica, incluso cuando la conversion falle. No registrar contenido documental completo en logs ni metadata.
## REPOSITORIOS
- D:\imagenesda\GestorDocumental\DocuArchiCore

## FLUJO OFICIAL
Perfil define output_document_mode: none/docx/pdf/pdfa. Servicio genera artefactos, calcula hash, registra retention, segmenta `plain_text` en `ra_office_text_chunk` cuando exista texto extraido, y retorna descriptors para Document Processing.

## OBSERVABILIDAD OBLIGATORIA
Eventos/logs: office_artifact_created, office_conversion_started, office_conversion_completed, office_conversion_failed, office_retention_applied con requestId/usuarioId/operationId/stableSourceId/errorCode.

## PRUEBAS OBLIGATORIAS

Pruebas unitarias/focales minimas:

- politica `output_document_mode = none` no genera PDF/PDF-A.
- politica `output_document_mode = pdf` invoca conversion y registra `converted_pdf`.
- politica `output_document_mode = pdfa` invoca conversion PDF/A y valida disponibilidad.
- LibreOffice/converter no disponible retorna `converter_unavailable` y no simula exito.
- PDF/A no disponible retorna `pdfa_unavailable` o error controlado.
- hash de artefacto se calcula y persiste.
- `plain_text` se escribe como archivo fisico interno y se registra en `ra_office_artifact`.
- texto `plain_text` se segmenta en `ra_office_text_chunk` con hashes e indices coherentes.
- rutas fisicas no se exponen en contratos externos.
- retention success registra politica efectiva y `expires_at` cuando aplique.
- retention failure conserva artefacto/log y registra error.
- logs de fallo no se eliminan.
- no se invoca OCR.
- no se ejecutan macros.
- DI registra `IOfficeArtifactStore`, `IOfficeTextChunkService`, `IOfficeDocumentConversionService`, `IOfficeRetentionPolicyResolver`.
- repository persiste `ra_office_artifact` y `ra_office_text_chunk` sin SQL concatenado.
- build completo del proyecto afectado.

## E2E

E2E real obligatorio con archivo Office controlado y perfil de conversion:

- Con LibreOffice disponible: convertir `.docx` real a PDF, registrar `converted_pdf` en `ra_office_artifact`, validar archivo existente, `size_bytes > 0`, hash y estado final.
- Si el perfil solicita PDF/A y el ambiente lo soporta: generar `converted_pdfa`, validar archivo, hash, tamano y evidencia de validacion PDF/A.
- Si LibreOffice no esta disponible: validar `converter_unavailable` de forma real, con `error_code` operativo y sin artefacto final falso.
- Si PDF/A no esta disponible: validar `OFFICE_PDFA_UNAVAILABLE` o `OFFICE_PDFA_VALIDATION_FAILED` con logs conservados.

Validaciones de base de datos:

- `ra_office_artifact` registra `office_job_id`, `artifact_type`, `artifact_path`, `artifact_hash`, `size_bytes`, `mime_type`, `retention_policy` y `created_at`.
- `ra_office_artifact` registra ademas `storage_provider`, `storage_root_key` y `relative_path` para homologar el storage fisico/logico de OCR.
- `ra_office_text_chunk` registra chunks del artefacto `plain_text` con `office_job_id`, `artifact_id`, `chunk_index`, `chunk_text`, `chunk_hash`, `char_start`, `char_end`, `token_count` y `created_at`.
- `ra_office_job` refleja estado de conversion y error operativo cuando aplique.
- manifiesto/logs quedan registrados si hubo conversion o fallo.
- no hay contenido documental completo en logs, metadata ni mensajes de error.
## CARPETA DE DOCUMENTACION TECNICA OBLIGATORIA

Cada prompt debe crear su propia carpeta de documentacion tecnica bajo:

`Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`

Para Office Extraction, mapear el placeholder corporativo a la carpeta concreta del servicio de arquitectura: `Docs/Architecture/ServicioOfficeExtraction/SCRUM-000-artefactos-conversion-pdf-pdfa-retencion/`. Esta ruta documental no autoriza crear una carpeta `Core/` dentro del codigo del servicio ni mover archivos por deuda tecnica. Mantener referencia cruzada en:

`Docs/Architecture/ServicioOfficeExtraction/README.md`

## DOCUMENTACION TECNICA OBLIGATORIA DEL CAMBIO
Documentar artefactos, retencion, conversion PDF/PDF-A, fallos y consultas SQL.

## ACTUALIZAR DOCUMENTACION TECNICA EXISTENTE POR CODIGO DOCUMENTADO
Actualizar documentos que digan que Office solo entrega texto.

## CRITERIOS DE ACEPTACION
Artefactos registrados, conversion configurable, retencion aplicada, pruebas y E2E pasan.



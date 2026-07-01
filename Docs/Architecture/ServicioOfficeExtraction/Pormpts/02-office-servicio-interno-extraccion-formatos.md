# Prompt 02 - Servicio interno Office Extraction y formatos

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

Este prompt implementa el servicio interno de extraccion Office por formatos. No debe resolver deuda tecnica transversal ni reorganizar modulos que no sean necesarios para cumplir el flujo.

Reglas obligatorias:

- No crear API publica Office.
- No recibir ni procesar chunks de subida; la subida o almacenamiento por chunks pertenece a Document Processing o al servicio de almacenamiento existente.
- Si el resultado de texto se persiste, debe homologar el patron OCR: archivo fisico interno `plain_text.txt`, registro en `ra_office_artifact` y chunks de texto en `ra_office_text_chunk`. No usar `ra_ocr_*` para resultados Office.
- No mover ni eliminar el extractor actual de Contexto Historico en esta fase.
- No romper consumidores existentes de `DocumentExtraction/Office`.
- No crear nuevos servicios, DTOs, helpers, repositories ni clases extensas sueltas en la raiz de un directorio que ya tiene subcarpetas especializadas.
- Si se modifica un archivo existente en raiz, debe ser por fachada, compatibilidad o wiring minimo; no agregar ahi responsabilidades extensas.
- Si se detecta deuda tecnica en raiz, documentarla como deuda existente y no ampliarla.
- No invocar OCR para Office cuando el documento tiene texto valido.
- No mezclar configuracion Office con `ra_ocr_*`.

Organizacion esperada para componentes Office nuevos, ajustable al patron real del repo:

- `Office/Configuration/`
- `Office/Extraction/`
- `Office/Conversion/`
- `Office/Quality/`
- `Office/Artifacts/`
- `Office/Reports/` cuando aplique

Regla equivalente para documentacion:

- Cada prompt debe crear su propia carpeta tecnica.
- Dentro de esa carpeta, usar subcarpetas especializadas cuando aplique: `Sql/`, `Diagramas/`, `Evidencias/`, `Contratos/`, `Pruebas/`.
- La documentacion raiz del servicio `Docs/Architecture/ServicioOfficeExtraction/README.md` solo debe actuar como indice/arquitectura viva, no como contenedor unico de evidencia del prompt.
## ROL ESPERADO
Ingeniero senior .NET especializado en lectura Office segura, OpenXML, ClosedXML y conversion LibreOffice headless.

## CONTEXTO
Depende del Prompt 01. Existe codigo actual en DocumentExtraction/Office para .docx, .xlsx, .doc legacy.

## OBJETIVO
Adaptar/implementar IOfficeExtractionService interno para extraer texto de Office desde ruta segura entregada por Document Processing.

## RESTRICCIONES CRITICAS
- No ejecutar macros.
- No invocar OCR para Office con texto valido.
- No crear API publica.
- No recibir chunks de subida.
- No registrar contenido documental completo en logs.
- No romper extractor existente.

## ESTRUCTURA AFECTADA
- IRespuestaHistoricalOfficeTextExtractor
- RespuestaHistoricalOfficeTextExtractor
- IRespuestaHistoricalLegacyDocConverter
- RespuestaHistoricalLibreOfficeDocConverter
- nueva ruta reusable Office si aplica.

## RUTA ESPERADA DE LOS NUEVOS SERVICIOS
- IOfficeExtractionService
- IOfficeTextExtractor
- IOfficeLegacyConverter
- IOfficeTextQualityEvaluator
- IOfficeTextChunkService si este prompt persiste texto extraido; si la persistencia queda para Prompt 03, documentar el contrato de salida para chunking posterior.


## CONTRATOS INTERNOS ESPERADOS

Este prompt debe acotar contratos operativos de extraccion Office. Los nombres pueden ajustarse al patron real, pero no se debe omitir la separacion de responsabilidades.

### `IOfficeExtractionService`

Responsabilidad: orquestar una extraccion Office desde una ruta segura ya resuelta por Document Processing.

Metodo esperado, ajustable al patron async real del repo:

```csharp
Task<OfficeExtractionResult> ExtractAsync(OfficeExtractionRequest request, CancellationToken cancellationToken);
```

Entrada minima `OfficeExtractionRequest`:

- `string OperationId`
- `string StableSourceId`
- `string InputFilePath`
- `string? InputFileHash`
- `ulong? InputFileSizeBytes`
- `string FileExtension`
- `string? RequestedProfileKey`
- `int? UsuarioId`
- `string? RequestId`
- `Dictionary<string, string>? Metadata`

Salida minima `OfficeExtractionResult`:

- `bool Success`
- `long? OfficeJobId`
- `string OperationId`
- `string StableSourceId`
- `string Status`
- `string Provider`
- `string FileExtension`
- `string? ExtractedText`
- `int? TextLength`
- `int? SheetCount`
- `int? PageCount`
- `bool TextWasTruncated`
- `bool TextChunkingRecommended`
- `bool UsedLegacyConversion`
- `string? ConvertedFilePath`
- `string? ErrorCode`
- `string? ErrorMessage`
- `string? UserMessage`

Regla de persistencia: cuando el flujo guarde el texto extraido, `ExtractedText` debe escribirse como artefacto `plain_text` en archivo fisico interno y segmentarse en `ra_office_text_chunk`. `ra_office_job.text_length` solo conserva metadata; no debe almacenar el texto completo.

### `IOfficeTextExtractor`

Responsabilidad: extraer texto de formatos nativos con proveedor directo, sin conversion legacy.

Debe cubrir:

- `.docx`, `.docm`, `.dotx`, `.dotm` con OpenXML o libreria existente.
- `.xlsx`, `.xlsm` con ClosedXML/OpenXML o libreria existente.
- `.txt`, `.csv`, `.tsv` con lectura directa controlada.

### `IOfficeLegacyConverter`

Responsabilidad: convertir temporalmente formatos legacy solo cuando el perfil lo permita.

Debe cubrir como minimo estado controlado para:

- `.doc`
- `.rtf`
- `.xls`
- `.ppt`

Si LibreOffice no esta disponible o no esta configurado, debe retornar estado operativo `converter_unavailable`, no excepcion sin clasificar.

### `IOfficeTextQualityEvaluator`

Responsabilidad: evaluar si el texto extraido es apto para indexacion/consumo posterior.

Validaciones minimas:

- texto no vacio;
- longitud minima configurable;
- ratio maximo de caracteres invalidos/corruptos;
- deteccion de texto aparentemente binario;
- limites de filas/hojas aplicados para Excel;
- truncamiento por `MaxChars` reportado explicitamente.

## ESTADOS Y ERRORES OPERATIVOS

Estados minimos de `ra_office_job.status`:

- `pending`
- `processing`
- `ready`
- `unsupported`
- `failed`
- `low_quality`
- `converter_unavailable`

Errores minimos:

- `OFFICE_UNSUPPORTED_EXTENSION`
- `OFFICE_LEGACY_CONVERTER_UNAVAILABLE`
- `OFFICE_EXTRACTION_FAILED`
- `OFFICE_TEXT_QUALITY_LOW`
- `OFFICE_FILE_NOT_FOUND`
- `OFFICE_FILE_TOO_LARGE`
- `OFFICE_INVALID_SAFE_PATH`
- `OFFICE_PROFILE_NOT_FOUND`
- `OFFICE_PROVIDER_TIMEOUT`

Regla: no persistir `ready` si la evaluacion de calidad falla. No registrar contenido documental completo en `error_message`, logs ni metadata.
## REPOSITORIOS
- D:\imagenesda\GestorDocumental\DocuArchiCore

## FLUJO OFICIAL
Document Processing entrega ruta. Office detecta extension. .docx/.docm/.dotx/.dotm por OpenXML; .xlsx/.xlsm por ClosedXML/OpenXML; .doc/.rtf/.xls/.ppt por LibreOffice si perfil lo permite; .txt/.csv/.tsv lectura directa.

## OBSERVABILIDAD OBLIGATORIA
requestId, usuarioId, operationId, stableSourceId, extension, provider, limits applied, durationMs, errorCode, metaStatus.

## PRUEBAS OBLIGATORIAS

Pruebas unitarias/focales minimas:

- `.docx` extrae texto con proveedor directo.
- `.xlsx` extrae texto y respeta limites de hojas/filas/celdas.
- `.txt`, `.csv` y `.tsv` extraen texto con encoding controlado.
- `.doc` legacy sin LibreOffice disponible queda `converter_unavailable`.
- extension no soportada queda `unsupported` con `OFFICE_UNSUPPORTED_EXTENSION`.
- texto vacio/corrupto queda `low_quality` con `OFFICE_TEXT_QUALITY_LOW`.
- archivo inexistente queda `failed` con `OFFICE_FILE_NOT_FOUND`.
- DI registra `IOfficeExtractionService`, extractores, converter y quality evaluator.
- Repository persiste `ra_office_job` sin SQL concatenado.
- Build completo del proyecto afectado.

## E2E

E2E real obligatorio con archivos controlados en `Tools/e2e-agent/` o ruta de evidencias equivalente del repo:

- `.docx` con texto conocido: debe terminar `ready`, `text_length > 0` y texto esperado en resultado interno.
- `.xlsx` con al menos dos hojas: debe terminar `ready`, reportar `sheet_count` y respetar limites configurados.
- `.txt` o `.csv`: debe terminar `ready` con lectura directa.
- `.doc` real solo si LibreOffice esta disponible; si no esta disponible, el E2E debe validar `converter_unavailable` de forma controlada.

Validaciones de base de datos:

- `ra_office_job` creado por `operation_id` y `stable_source_id`.
- `status`, `provider`, `text_length`, `error_code`, `started_at`, `finished_at` coherentes.
- `selected_config_json` conserva snapshot sin secretos.
- No hay contenido documental completo en logs ni errores.
## CARPETA DE DOCUMENTACION TECNICA OBLIGATORIA

Cada prompt debe crear su propia carpeta de documentacion tecnica bajo:

`Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`

Para Office Extraction, mapear el placeholder corporativo a la carpeta concreta del servicio de arquitectura: `Docs/Architecture/ServicioOfficeExtraction/SCRUM-000-servicio-interno-extraccion-formatos/`. Esta ruta documental no autoriza crear una carpeta `Core/` dentro del codigo del servicio ni mover archivos por deuda tecnica. Mantener referencia cruzada en:

`Docs/Architecture/ServicioOfficeExtraction/README.md`

## DOCUMENTACION TECNICA OBLIGATORIA DEL CAMBIO
Actualizar arquitectura, matriz de extensiones implementadas/no implementadas, limites y errores.

## ACTUALIZAR DOCUMENTACION TECNICA EXISTENTE POR CODIGO DOCUMENTADO
Actualizar documentos del extractor Office existente con clases, funciones, parametros, retorno y errores.

## CRITERIOS DE ACEPTACION
Servicio interno procesa formatos soportados, no ejecuta macros, persiste job, pruebas y E2E pasan.



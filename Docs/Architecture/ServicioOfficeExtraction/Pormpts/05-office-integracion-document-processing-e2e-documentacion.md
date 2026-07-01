# Prompt 05 - Integracion Office con Document Processing y E2E real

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

Este prompt cierra la integracion de Office Extraction como procesador interno de Document Processing. No debe crear una API Office paralela ni reorganizar modulos no necesarios para el flujo.

Reglas obligatorias:

- No crear endpoint publico Office separado.
- No implementar subida por chunks en Office; debe reutilizar la capacidad existente de almacenamiento/Document Processing.
- Si Office genera texto, debe persistirlo homologado a OCR: archivo fisico interno `plain_text.txt`, metadata en `ra_office_artifact`, chunks de texto en `ra_office_text_chunk` y reflection a `ra_docproc_artifact`.
- No obligar a re-subir documentos ya almacenados.
- No invocar OCR si Office entrega texto valido.
- No usar permisos hardcodeados ni claims simulados.
- No duplicar la orquestacion global de Document Processing.
- No mover ni eliminar el extractor actual de Contexto Historico en esta fase.
- No romper consumidores existentes de `DocumentExtraction/Office`.
- No exponer rutas fisicas directamente en respuestas o artefactos externos.
- No crear nuevos servicios, DTOs, helpers, repositories ni clases extensas sueltas en la raiz de un directorio que ya tiene subcarpetas especializadas.
- Si se modifica un archivo existente en raiz, debe ser por fachada, compatibilidad o wiring minimo; no agregar ahi responsabilidades extensas.

Organizacion esperada para componentes nuevos, ajustable al patron real del repo:

- `DocumentProcessing/Processors/Office/`
- `DocumentProcessing/Routing/`
- `DocumentProcessing/Sources/`
- `DocumentProcessing/Artifacts/`
- `Office/Integration/`

Regla equivalente para documentacion:

- Cada prompt debe crear su propia carpeta tecnica.
- Dentro de esa carpeta, usar subcarpetas especializadas cuando aplique: `Sql/`, `Diagramas/`, `Evidencias/`, `Contratos/`, `Pruebas/`.
- La documentacion raiz del servicio `Docs/Architecture/ServicioOfficeExtraction/README.md` solo debe actuar como indice/arquitectura viva, no como contenedor unico de evidencia del prompt.
## ROL ESPERADO
Arquitecto senior de integracion backend enterprise para cerrar Office Extraction dentro de Document Processing.

## CONTEXTO
Depende de Prompts 01-04 y de Docs/Architecture/ServicioDocumentProcessing/README.md.

## OBJETIVO
Integrar Office como procesador interno de Document Processing, soportando temporary-upload, stored-document y physical-path, con E2E real y documentacion final.

## RESTRICCIONES CRITICAS
- No crear endpoint publico Office separado.
- No subir chunks de archivo desde Office.
- No obligar a re-subir documentos almacenados.
- No invocar OCR si Office entrega texto valido.
- No usar permisos hardcodeados.

## ESTRUCTURA AFECTADA
- IDocumentProcessingService.
- Orquestador Document Processing.
- IOfficeExtractionService.
- ra_docproc_* y ra_office_*.

## RUTA ESPERADA DE LOS NUEVOS SERVICIOS
- DocumentProcessingOrchestrator selecciona processor OFFICE.
- Resolver temporary-upload.
- Resolver stored-document.
- Resolver physical-path interno.

## CONTRATOS Y ADAPTERS ESPERADOS

Este prompt debe conectar Office con Document Processing mediante adapter interno. Los nombres pueden ajustarse al patron real, pero no se debe omitir el contrato de integracion.

### `IDocumentProcessorAdapter`

Si ya existe, reutilizarlo. Si no existe, crear contrato comun para procesadores internos.

Metodo esperado:

```csharp
Task<DocumentProcessorResult> ProcessAsync(DocumentProcessorRequest request, CancellationToken cancellationToken);
```

Entrada minima `DocumentProcessorRequest`:

- `string OperationId`
- `long? DocprocJobId`
- `string SourceType`
- `string StableSourceId`
- `string SafeInputFilePath`
- `string FileExtension`
- `string ProcessorType`
- `int UsuarioId`
- `string RequestId`
- `Dictionary<string, string>? Metadata`

Salida minima `DocumentProcessorResult`:

- `bool Success`
- `long? DocprocJobId`
- `long? SpecializedJobId`
- `string ProcessorType`
- `string CommonStatus`
- `string SpecializedStatus`
- `IReadOnlyList<DocumentProcessorArtifactDescriptor> Artifacts`
- `string? ErrorCode`
- `string? UserMessage`

### `OfficeDocumentProcessorAdapter`

Responsabilidad: traducir la solicitud comun de Document Processing hacia servicios Office.

Debe:

- crear/enlazar `ra_office_job` con `ra_docproc_job`;
- decidir sync/async segun perfil, tamano y politica existente;
- invocar `IOfficeExtractionService` o `IOfficeJobQueueService`;
- mapear estado Office a estado comun;
- reflejar artefactos Office en `ra_docproc_artifact`;
- conservar chunks especializados de texto en `ra_office_text_chunk` cuando el artefacto sea `plain_text`;
- devolver errores estandarizados.

## MATRIZ DE ROUTING POR EXTENSION

Routing minimo esperado:

- `.docx` -> `OFFICE`
- `.docm` -> `OFFICE` sin ejecutar macros
- `.dotx` -> `OFFICE`
- `.dotm` -> `OFFICE` sin ejecutar macros
- `.xlsx` -> `OFFICE`
- `.xlsm` -> `OFFICE` sin ejecutar macros
- `.txt` -> `OFFICE` lectura directa
- `.csv` -> `OFFICE` lectura directa
- `.tsv` -> `OFFICE` lectura directa
- `.doc` -> `OFFICE` legacy si LibreOffice/perfil lo permite
- `.rtf` -> `OFFICE` legacy si LibreOffice/perfil lo permite
- `.xls` -> `OFFICE` legacy si LibreOffice/perfil lo permite
- `.ppt` -> `OFFICE` legacy si LibreOffice/perfil lo permite
- `.pdf` -> no Office; enrutar al processor PDF/OCR si existe
- `.png`, `.jpg`, `.jpeg`, `.tif`, `.tiff` -> no Office; enrutar al processor OCR si existe

Regla: si el archivo es Office y la extraccion entrega texto valido, no invocar OCR.

## FUENTES SOPORTADAS

### `temporary-upload`

- Reutilizar la API/capa existente de almacenamiento por chunks.
- Office no recibe chunks de subida; recibe la ruta final segura del archivo ensamblado.
- Document Processing debe resolver ruta final segura del archivo ensamblado.
- Validar ownership/permisos antes de procesar.

### `stored-document`

- Procesar documento ya almacenado sin obligar re-subida.
- Resolver ruta/descriptor desde el almacenamiento documental existente.
- Validar ownership/permisos del documento.

### `physical-path`

- Solo consumo interno/controlado.
- Validar ruta segura y path traversal.
- No exponer ruta fisica en respuestas externas.

## MATRIZ DE ESTADOS OFFICE -> DOCUMENT PROCESSING

Mapeo minimo esperado:

- `ra_office_job.queued` -> `ra_docproc_job.queued`
- `ra_office_job.processing` -> `ra_docproc_job.processing`
- `ra_office_job.ready` -> `ra_docproc_job.ready`
- `ra_office_job.failed` -> `ra_docproc_job.failed`
- `ra_office_job.retry_pending` -> `ra_docproc_job.retry_pending`
- `ra_office_job.cancelled` -> `ra_docproc_job.cancelled`
- `ra_office_job.unsupported` -> `ra_docproc_job.unsupported`
- `ra_office_job.low_quality` -> `ra_docproc_job.warning` o `failed` segun politica documentada
- `ra_office_job.converter_unavailable` -> `ra_docproc_job.pending_dependency` o `failed` segun politica documentada
- `ra_office_job.conversion_failed` -> `ra_docproc_job.failed`

Regla: no marcar `ra_docproc_job.ready` si Office termino en `failed`, `low_quality`, `converter_unavailable`, `conversion_failed` o `unsupported`.

## REFLEJO DE ARTEFACTOS

Office debe reflejar artefactos relevantes en `ra_docproc_artifact` sin exponer rutas fisicas.

El texto extraido se conserva en dos niveles: archivo fisico interno `plain_text.txt` registrado en `ra_office_artifact`, y chunks especializados en `ra_office_text_chunk` para lectura incremental o indexacion. `ra_docproc_artifact` solo refleja el descriptor comun; no debe duplicar chunks ni exponer rutas fisicas.

Mapeo minimo:

- `plain_text` -> artefacto comun `text`
- `converted_pdf` -> artefacto comun `office_pdf`
- `converted_pdfa` -> artefacto comun `office_pdfa`
- `conversion_manifest` -> artefacto comun `diagnostic_manifest`
- `failure_log` -> artefacto comun `diagnostic_log`
- `quality_report` -> artefacto comun `quality_report`

Descriptor comun minimo:

- `docprocJobId`
- `specializedArtifactId`
- `artifactType`
- `logicalPath` o identificador interno
- `artifactHash`
- `sizeBytes`
- `mimeType`
- `createdAt`

## SEGURIDAD, PERMISOS Y CLAIMS

No usar permisos hardcodeados.

Validaciones obligatorias:

- JWT real y claims reales del usuario.
- permiso/ownership sobre `temporary-upload` o documento almacenado.
- autorizacion para `physical-path` solo en flujo interno permitido.
- validacion de `sourceType`.
- validacion de ruta segura.
- no procesar documentos ajenos.
- no registrar contenido documental.
- no exponer paths fisicos.
## REPOSITORIOS
- D:\imagenesda\GestorDocumental\DocuArchiCore

## FLUJO OFICIAL
Document Processing resuelve fuente, detecta Office, crea ra_docproc_job, crea ra_office_job, ejecuta Office sync/async, refleja artefactos en ra_docproc_artifact, devuelve estado comun.

## OBSERVABILIDAD OBLIGATORIA
Trazabilidad cruzada ra_docproc_job.id, ra_office_job.id, operationId, stableSourceId, sourceType, processorType OFFICE, status comun/especializado, errorCode.

## PRUEBAS OBLIGATORIAS

Pruebas unitarias/focales minimas:

- routing Office selecciona `OFFICE` para extensiones Office soportadas.
- routing no selecciona Office para PDF/imagenes.
- no invoca OCR cuando Office entrega texto valido.
- `temporary-upload` reutiliza resolver existente y no procesa chunks en Office.
- `stored-document` procesa documento ya almacenado sin re-subida.
- `physical-path` valida ruta segura y rechaza path traversal.
- permisos/ownership con claims JWT reales.
- `OfficeDocumentProcessorAdapter` crea/enlaza `ra_office_job` con `ra_docproc_job`.
- matriz de estados Office -> Document Processing.
- reflejo de `ra_office_artifact` en `ra_docproc_artifact`.
- persistencia de `ra_office_text_chunk` para `plain_text` sin usar `ra_ocr_text_chunk`.
- caso negativo `unsupported`.
- caso negativo `converter_unavailable`.
- DI registra adapter/procesador Office sin registros sueltos en `Program.cs`.
- contract tests si cambia API Document Processing.
- build completo del proyecto afectado.

## E2E

E2E real obligatorio con base de datos, archivo real y permisos reales:

### Caso 1: `physical-path` Office

1. Usar archivo `.docx` o `.xlsx` real en ruta segura permitida.
2. Invocar Document Processing, no Office directamente.
3. Validar `ra_docproc_job.processor_type = 'OFFICE'` o equivalente.
4. Validar `ra_office_job` enlazado.
5. Validar estado final comun/especializado.
6. Validar texto o artefacto esperado.

### Caso 2: `stored-document` Office

1. Usar documento Office ya almacenado.
2. No re-subir el archivo.
3. Validar ownership/permisos con JWT real.
4. Invocar Document Processing con `sourceType = stored-document`.
5. Validar `ra_docproc_job`, `ra_office_job` y artefactos.

### Caso 3: `temporary-upload` Office

1. Usar flujo existente de upload/chunk para dejar archivo ensamblado.
2. Invocar Document Processing sobre el upload final.
3. Validar que Office no recibe chunks de subida.
4. Validar job comun, job Office, artefactos y chunks de texto si se genero `plain_text`.

### Caso 4: negativo controlado

Validar al menos uno:

- extension no soportada -> `unsupported`.
- converter no disponible -> `converter_unavailable`.
- permiso/ownership invalido -> rechazo autorizado.
- physical-path inseguro -> rechazo controlado.

Validaciones SQL minimas:

- `ra_docproc_job` creado con `operation_id`, `stable_source_id`, `processor_type`, `source_type`, `status`.
- `ra_office_job` creado/enlazado con `ra_docproc_job` o metadata equivalente.
- `ra_docproc_artifact` refleja artefactos relevantes.
- `ra_office_artifact` conserva detalle especializado.
- `ra_office_text_chunk` conserva chunks del texto Office con indices, hashes y rangos coherentes.
- `operationId` y `stableSourceId` consistentes entre tablas.
- no hay permisos hardcodeados ni contenido documental completo en logs.

No cerrar la tarea si el E2E solo usa mocks, claims simulados o inserciones manuales sin invocar Document Processing.
## CARPETA DE DOCUMENTACION TECNICA OBLIGATORIA

Cada prompt debe crear su propia carpeta de documentacion tecnica bajo:

`Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`

Para Office Extraction, mapear el placeholder corporativo a la carpeta concreta del servicio de arquitectura: `Docs/Architecture/ServicioOfficeExtraction/SCRUM-000-integracion-document-processing-e2e-documentacion/`. Esta ruta documental no autoriza crear una carpeta `Core/` dentro del codigo del servicio ni mover archivos por deuda tecnica. Mantener referencia cruzada en:

`Docs/Architecture/ServicioOfficeExtraction/README.md`

## DOCUMENTACION TECNICA OBLIGATORIA DEL CAMBIO
Actualizar Docs/Architecture/ServicioDocumentProcessing/README.md y Docs/Architecture/ServicioOfficeExtraction/README.md con flujo final, API/servicio, fuentes, evidencia E2E, tablas y permisos.

## ACTUALIZAR DOCUMENTACION TECNICA EXISTENTE POR CODIGO DOCUMENTADO
Actualizar documentos que indiquen consumo directo de Office o ausencia de fuente stored-document.

## CRITERIOS DE ACEPTACION
Document Processing invoca Office internamente, E2E real pasa, documentacion final actualizada.



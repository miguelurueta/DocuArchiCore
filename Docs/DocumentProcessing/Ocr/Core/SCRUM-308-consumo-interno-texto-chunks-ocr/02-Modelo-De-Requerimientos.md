# Modelo De Requerimientos

## Objetivo Funcional

Un servicio interno debe poder obtener texto OCR completo o chunks paginados a partir de `docprocJobId` u `ocrJobId`.

## Actores

| Actor | Uso |
|---|---|
| Servicio backend interno | Solicita texto OCR completo para analisis, busqueda o enriquecimiento. |
| Worker/flujo Document Processing | Produce `plain_text.txt` y `ra_ocr_text_chunk`. |
| Repositorio OCR | Lee artefactos y chunks persistidos. |

## Precondiciones

- Existe `ra_docproc_job` con `processor_type = OCR`.
- `ra_docproc_job.processor_job_id` apunta a `ra_ocr_job.id`.
- Existe `ra_ocr_artifact` con `artifact_type = plain_text` para lectura canonica.
- `RespuestaHistoricalContext:DocumentExtraction:Ocr:ArtifactStorage.RootPath` o `ArtifactsRootPath` apunta al root fisico del storage OCR.

## Reglas

- `defaultDbAlias` es obligatorio.
- Se acepta `docprocJobId` u `ocrJobId`; al menos uno debe ser mayor que cero.
- Si se recibe `ocrJobId`, el servicio valida que exista el job Document Processing propietario.
- `page` inicia en 1.
- `pageSize` debe estar entre 1 y 200.
- La ruta fisica se reconstruye desde root configurado + `relative_path`; no se retorna ruta absoluta.
- La reconstruccion por chunks detecta saltos de `chunk_index` y de cobertura de caracteres.

## Criterios De Aceptacion

| Criterio | Evidencia |
|---|---|
| Lectura canonica desde archivo real. | `DocumentProcessingOcrTextReadServiceTests.GetFullTextAsync_LeePlainTextDesdeRutaPortable`. |
| Path traversal bloqueado. | `GetFullTextAsync_RelativePathEscape_RetornaErrorControlado`. |
| Chunks paginados y ordenados. | `GetChunksAsync_PaginaOrdenadaPorChunkIndex`. |
| Reconstruccion sin duplicar overlap. | `ReconstructTextFromChunksAsync_ReconstruyeSinDuplicarOverlap`. |
| Sin API publica OCR. | E2E `scrum308DocumentProcessingOcrTextRead.e2e.test.js`. |


# SCRUM-249 Diagrama de Clases

```mermaid
classDiagram
    class ReemplazoPdfController {
        +InitUploadTemporal(request)
        +UploadTemporalChunk(rutaTemporalId, archivoTemporalId, chunkIndex)
        +UploadTemporalStatus(rutaTemporalId, archivoTemporalId)
        +CompleteUploadTemporal(rutaTemporalId, archivoTemporalId)
        +CancelUploadTemporal(rutaTemporalId, archivoTemporalId)
        +Post(request)
        +PostPaginasAnotadas(request)
    }

    class IReemplazoPaginasPdfAnotadasService {
        <<interface>>
        +ExecuteAsync(request, defaultDbAlias, usuario, usuarioId, ipTrans, cancellationToken)
    }

    class ReemplazoPaginasPdfAnotadasService {
        -IStorageLargeUploadService
        -IStorageUploadPathResolver
        -IStoragePathResolver
        -IStorageRouteRepository
        -IStorageFolderLegacyPolicy
        -IReemplazoPdfDocumentLocationRepository
        -IFirmaElectronicaDocumentoService
        -IReemplazoPdfStorageReplacementExecutor
        -IPdfPageReplacementService
        +ExecuteAsync(...)
    }

    class IReemplazoPdfStorageReplacementExecutor {
        <<interface>>
        +ExecuteAsync(command)
    }

    class ReemplazoPdfStorageReplacementExecutor {
        +ExecuteAsync(command)
        -BuildBackupPath(nombreGabinete, idDocumento, fileName, requestId)
        -ComputeSha256Async(filePath)
    }

    class StorageUploadCleanupHostedService {
        +ExecuteAsync(stoppingToken)
        -RunCleanupAsync(stoppingToken)
    }

    class IStorageUploadCleanupService {
        <<interface>>
        +CleanupExpiredAsync()
    }

    class StorageUploadCleanupService {
        +CleanupExpiredAsync()
        -CleanupExpiredPreparedPdfs(root, ttl, now)
    }

    class IPdfPageReplacementService {
        <<interface>>
        +ReplacePagesWithPdfPagesAsync(command, cancellationToken)
    }

    class PdfPageReplacementService {
        +ReplacePagesWithPdfPagesAsync(command, cancellationToken)
        -CopyReplacementPageFittedToOriginalSize(source, output, replacement, pageNumber)
        -ValidateCommand(command)
        -ValidateSinglePagePdf(filePath, pageNumber)
        -BuildReaderProperties(password)
        -BuildWriterProperties(password)
    }

    class ReemplazarPaginasPdfAnotadasRequest {
        +NombreGabinete
        +IdDocumento
        +RutaTemporalId
        +OriginalPdfPassword
        +SourceDocumentHashSha256
        +SourceDocumentVersion
        +Paginas
        +Motivo
        +DescOp
        +ModuloRegistro
        +Radicado
        +IdTareaWorkflow
        +IdRutaWorkflow
        +TipologiaDocumental
    }

    class PaginaPdfAnotadaTemporalDto {
        +PageNumber
        +RutaTemporalId
        +ArchivoTemporalId
        +ContentType
        +HashSha256Esperado
        +SourcePageWidth
        +SourcePageHeight
        +SourcePageRotation
        +SourcePageFingerprintSha256
    }

    class ReemplazarPaginasPdfAnotadasResponse {
        +IdDocumento
        +NombreGabinete
        +PaginasReemplazadas
        +RutaArchivoFinal
        +RutaRespaldo
        +TamanoAnteriorBytes
        +TamanoNuevoBytes
        +HashAnteriorSha256
        +HashNuevoSha256
        +RequestId
    }

    class PdfPageReplacementCommand {
        +SourcePdfPath
        +OutputPdfPath
        +OriginalPdfPassword
        +Pages
    }

    class PdfPageReplacementItem {
        +PageNumber
        +AnnotatedSinglePagePdfPath
    }

    class PdfPageReplacementResult {
        +TotalPages
        +PagesReplaced
        +OutputSizeBytes
    }

    ReemplazoPdfController --> IReemplazoPaginasPdfAnotadasService
    IReemplazoPaginasPdfAnotadasService <|.. ReemplazoPaginasPdfAnotadasService
    ReemplazoPaginasPdfAnotadasService --> IReemplazoPdfStorageReplacementExecutor
    IReemplazoPdfStorageReplacementExecutor <|.. ReemplazoPdfStorageReplacementExecutor
    ReemplazoPaginasPdfAnotadasService --> IPdfPageReplacementService
    IPdfPageReplacementService <|.. PdfPageReplacementService
    StorageUploadCleanupHostedService --> IStorageUploadCleanupService
    IStorageUploadCleanupService <|.. StorageUploadCleanupService
    ReemplazarPaginasPdfAnotadasRequest --> PaginaPdfAnotadaTemporalDto
    PdfPageReplacementCommand --> PdfPageReplacementItem
    PdfPageReplacementService --> PdfPageReplacementResult
```

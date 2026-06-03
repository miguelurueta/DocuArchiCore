# SCRUM-249 Diagrama de Secuencia

```mermaid
sequenceDiagram
    actor Frontend
    participant Api as ReemplazoPdfController
    participant Upload as IStorageLargeUploadService
    participant Service as ReemplazoPaginasPdfAnotadasService
    participant Location as IReemplazoPdfDocumentLocationRepository
    participant Firma as IFirmaElectronicaDocumentoService
    participant Route as IStorageRouteRepository
    participant Pdf as IPdfPageReplacementService
    participant Audit as ILogDocuarchiRepository
    participant Fs as FileSystem

    Frontend->>Api: POST upload-temporal/init por cada pagina anotada
    Api->>Upload: InitAsync(request, usuarioId)
    Upload-->>Api: RutaTemporalId, ArchivoTemporalId por pagina
    Api-->>Frontend: AppResponses OK

    Frontend->>Api: PUT upload-temporal/{ruta}/{archivo}/chunk/{i}
    Api->>Upload: UploadChunkAsync(...)
    Upload->>Fs: Escribe chunk temporal
    Upload-->>Api: OK
    Api-->>Frontend: AppResponses OK

    Frontend->>Api: POST upload-temporal/{ruta}/{archivo}/complete
    Api->>Upload: CompleteAsync(...)
    Upload->>Fs: Ensambla/valida temporal final
    Upload-->>Api: COMPLETED
    Api-->>Frontend: AppResponses OK

    Frontend->>Api: POST paginas-anotadas con RutaTemporalId por item
    Api->>Api: Valida defaulalias, usuario, login, ip
    Api->>Service: ExecuteAsync(request, alias, usuario, usuarioId, ip)
    Service->>Service: Valida request y obtiene lock por gabinete/documento
    Service->>Location: GetLocationByIdAsync(gabinete, idDocumento, alias)
    Location-->>Service: Disco, Carpeta, TipoDocumento
    Service->>Firma: GetFirmaElectronicaDocumentoAsync(...)
    Firma-->>Service: firmado/no firmado
    Service->>Route: GetRouteAsync(gabinete, alias)
    Route-->>Service: RutaAlmacenamiento
    opt Metadata anti-desfase suministrada
        Service->>Fs: Calcula SHA-256 del PDF fisico actual
        Service->>Service: Lee width, height y rotation de pagina con iText
        Service->>Service: Compara contra metadata renderizada por frontend
    end
    Service->>Upload: EnsureCompletedAsync(rutaTemporalId pagina 2, archivo, usuarioId)
    Upload-->>Service: OK
    Service->>Upload: EnsureCompletedAsync(rutaTemporalId pagina 5, archivo, usuarioId)
    Upload-->>Service: OK
    Service->>Service: Resuelve paths temporales y valida extension/hash/root
    Service->>Pdf: ReplacePagesWithPdfPagesAsync(command)
    alt PDF original protegido
        Pdf->>Pdf: ReaderProperties.SetPassword(OriginalPdfPassword)
    end
    Pdf->>Fs: Lee PDF original y PDFs anotados
    Pdf->>Pdf: Conserva page box original y ajusta pagina anotada
    alt OriginalPdfPassword suministrado
        Pdf->>Pdf: WriterProperties.SetStandardEncryption
    end
    Pdf->>Fs: Escribe PDF preparado
    Pdf-->>Service: TotalPages, PagesReplaced, OutputSizeBytes
    Service->>Fs: Copia respaldo del original
    Service->>Fs: Copia PDF preparado sobre archivo final
    Service->>Fs: Valida hash final
    Service->>Audit: InsertAsync(LogDocuarchiEntryModel, alias)
    Audit-->>Service: OK
    Service->>Upload: DeleteCompletedAsync(rutaTemporalId, archivoTemporalId, usuarioId)
    Upload->>Fs: Elimina sesion temporal consumida usr_*
    Service->>Fs: Elimina replacement-prepared/{gabinete}/{idDocumento}/{requestId}
    Service-->>Api: AppResponses success
    Api-->>Frontend: PaginasReemplazadas, hashes, rutas, RequestId
```

# Funciones

Nombre: `ConvertAsync`
Ruta: MiApp.Services/Service/DocumentProcessing/Office/Conversion/OfficeDocumentConversionService.cs
Repo: MiApp.Services
Clase: `OfficeDocumentConversionService`
Firma: `Task<OfficeConversionResult> ConvertAsync(OfficeConversionRequest request, CancellationToken cancellationToken = default)`
Responsabilidad: orquestar conversion segun `OutputDocumentMode` y exigir validacion PDF/A cuando aplique.
Parametros: `OfficeJobId`, `OperationId`, `StableSourceId`, `InputFilePath`, `OutputDocumentMode`, `ArtifactsRoot`, `ConverterExecutablePath`, `TimeoutSeconds`.
Retorno: `OfficeConversionResult` con estado, archivo generado, logs, manifiesto, reporte PDF/A y error operativo.
Errores/excepciones: retorna errores controlados; no expone contenido documental.
Observabilidad: `office_conversion_started`, `office_conversion_completed`, `office_conversion_failed`.
Pruebas que la cubren: `DocumentConversion_ModeNoneNoGeneraPdf`, `DocumentConversion_PdfaSinValidadorNoSimulaExito`, `DocumentConversion_PdfaValidoMarcaValidated`, `DocumentConversion_PdfaInvalidoRetornaValidationFailed`, `DocumentConversion_ConverterNoConfiguradoQuedaUnavailable`.

Nombre: `ConvertAsync`
Ruta: MiApp.Services/Service/DocumentProcessing/Office/Conversion/OfficeConversionExecutors.cs
Repo: MiApp.Services
Clase: `LibreOfficeDocumentConverter`
Firma: `Task<OfficeDocumentConverterResult> ConvertAsync(OfficeDocumentConverterRequest request, CancellationToken cancellationToken = default)`
Responsabilidad: ejecutar conversion Office mediante proceso externo configurable.
Parametros: `InputFilePath`, `OutputDirectory`, `OutputDocumentMode`, `ConverterExecutablePath`, `TimeoutSeconds`, rutas de stdout/stderr.
Retorno: `OfficeDocumentConverterResult` con archivo generado, mime type, disponibilidad y error operativo.
Pruebas que la cubren: fakes del contrato en `OfficeExtractionServicesTests` y registro DI en `OcrDependencyInjectionTests`.

Nombre: `ValidateAsync`
Ruta: MiApp.Services/Service/DocumentProcessing/Office/Conversion/OfficeConversionExecutors.cs
Repo: MiApp.Services
Clase: `ExternalProcessOfficePdfaValidator`
Firma: `Task<OfficePdfaValidationResult> ValidateAsync(OfficePdfaValidationRequest request, CancellationToken cancellationToken = default)`
Responsabilidad: validar PDF/A con ejecutable/servicio externo configurable y conservar reporte.
Parametros: `PdfFilePath`, `ReportPath`, `TimeoutSeconds`.
Retorno: `OfficePdfaValidationResult` con `IsAvailable`, `IsValid`, reporte y error operativo.
Pruebas que la cubren: `DocumentConversion_PdfaSinValidadorNoSimulaExito`, `DocumentConversion_PdfaValidoMarcaValidated`, `DocumentConversion_PdfaInvalidoRetornaValidationFailed`.

Nombre: `Resolve`
Ruta: MiApp.Services/Service/DocumentProcessing/Office/Artifacts/OfficeArtifactServices.cs
Repo: MiApp.Services
Clase: `OfficeRetentionPolicyResolver`
Firma: `OfficeRetentionDecision Resolve(OfficeRetentionPolicyRequest request)`
Responsabilidad: resolver retencion efectiva.
Parametros: `ArtifactType`, `ArtifactPolicy`, `RetentionPolicy`, `IsFailureArtifact`, `CreatedAt`.
Retorno: `OfficeRetentionDecision`.
Pruebas que la cubren: `RetentionPolicyResolver_ConservaLogsDeFallo`.

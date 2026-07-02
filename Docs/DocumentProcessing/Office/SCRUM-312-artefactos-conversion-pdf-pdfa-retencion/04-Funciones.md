# Funciones

Nombre: `ConvertAsync`
Ruta: MiApp.Services/Service/DocumentProcessing/Office/Conversion/OfficeDocumentConversionService.cs
Repo: MiApp.Services
Clase: `OfficeDocumentConversionService`
Firma: `Task<OfficeConversionResult> ConvertAsync(OfficeConversionRequest request, CancellationToken cancellationToken = default)`
Responsabilidad: convertir segun `OutputDocumentMode`.
Parametros: `OfficeJobId`, `OperationId`, `StableSourceId`, `InputFilePath`, `OutputDocumentMode`, `ArtifactsRoot`, `ConverterExecutablePath`, `TimeoutSeconds`.
Retorno: `OfficeConversionResult` con estado, archivo generado, logs, manifiesto y error operativo.
Errores/excepciones: retorna errores controlados; no expone contenido documental.
Observabilidad: `office_conversion_started`, `office_conversion_completed`, `office_conversion_failed`.
Pruebas que la cubren: `DocumentConversion_ModeNoneNoGeneraPdf`, `DocumentConversion_PdfaSinValidadorNoSimulaExito`, `DocumentConversion_ConverterNoConfiguradoQuedaUnavailable`.

Nombre: `Resolve`
Ruta: MiApp.Services/Service/DocumentProcessing/Office/Artifacts/OfficeArtifactServices.cs
Repo: MiApp.Services
Clase: `OfficeRetentionPolicyResolver`
Firma: `OfficeRetentionDecision Resolve(OfficeRetentionPolicyRequest request)`
Responsabilidad: resolver retencion efectiva.
Parametros: `ArtifactType`, `ArtifactPolicy`, `RetentionPolicy`, `IsFailureArtifact`, `CreatedAt`.
Retorno: `OfficeRetentionDecision`.
Pruebas que la cubren: `RetentionPolicyResolver_ConservaLogsDeFallo`.

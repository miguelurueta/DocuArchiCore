# StorageProcessingResultService

Repo: **MiApp.Services**. Ruta: `Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingResultService.cs`.

Inspección de jobs/artefactos; lectura pura con publishLinks=false y ProcessorErrorCode interno conocido.

[Índice](README.md) · [Inventario completo](../04-Funciones.md) · [Contrato HTTP](../05-Contratos-Api.md)

## StorageProcessingResultService.InspectFileAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingResultService`. Acceso Public.

**Firma exacta:**

```text
InspectFileAsync(claim: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingClaim, file: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingManifestFile, publishLinks: bool = true, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingFileResult>
```

**Responsabilidad:** Inspecciona archivo, job hijo y artefacto, conservando la causa del hijo sin escrituras cuando publishLinks es false.

**Validaciones y comportamiento:** Con publishLinks=false inspecciona padre/hijo/artefacto sin reconciliar ni publicar; conserva ErrorCode histórico y añade causa estructurada del hijo. No copia ErrorMessage privado.

**Parámetros:** claim: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingClaim, file: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingManifestFile, publishLinks: bool = true, token: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| claim | Identidad y manifiesto acreditados por el llamador. |
| file | Archivo del manifiesto que se consulta. |
| publishLinks | True permite reconciliar enlaces existentes; false es lectura pura. |
| token | Cancelación de datos y verificación de artefactos. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingFileResult>`. Disponibilidad y causa interna estructurada; no publica excepciones ni mensajes del proveedor.

**Errores/excepciones:** Los fallos de capas llamadas se propagan hacia la frontera correspondiente, con causa interna preservada. No serializar Exception.Message. Códigos posibles de la clase: STORAGE_PROCESSING_INTENT_NOT_FOUND, STORAGE_PROCESSING_RECOVERY_PLAN_INVALID, STORAGE_PROCESSING_PHYSICAL_CHANGED, STORAGE_PROCESSING_PHYSICAL_INCOMPLETE, STORAGE_PROCESSING_DISPATCH_JOB_MISSING, STORAGE_PROCESSING_JOB_IDENTITY_MISMATCH, STORAGE_PROCESSING_PROCESSOR_JOB_MISSING, STORAGE_PROCESSING_ARTIFACT_MISSING, STORAGE_PROCESSING_REFLECTION_PENDING, STORAGE_PROCESSING_PARENT_RECONCILIATION_FAILED, STORAGE_PROCESSING_EXTRACTION_FAILED, STORAGE_PROCESSING_PAGE_INVALID, STORAGE_PROCESSING_FILE_NOT_FOUND, STORAGE_PROCESSING_CONTENT_NOT_CURRENT, STORAGE_PROCESSING_CHUNKS_UNAVAILABLE, STORAGE_PROCESSING_ARTIFACT_MISMATCH. Esta lista es por clase y no afirma que cada rama se emita desde este método.

**Dependencias:** dispatches: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingDispatchRepository, intents: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingIntentRepository, links: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingExtractionLinkRepository, jobs: MiApp.Repository.Repositorio.DocumentProcessing.Core.IDocumentProcessingRepository, ocrJobs: MiApp.Repository.Repositorio.DocumentProcessing.Ocr.Configuration.IOcrJobRepository, officeJobs: MiApp.Repository.Repositorio.DocumentProcessing.Office.Configuration.IOfficeJobRepository, ocrArtifacts: MiApp.Repository.Repositorio.DocumentProcessing.Ocr.Configuration.IOcrArtifactRepository, officeArtifacts: MiApp.Repository.Repositorio.DocumentProcessing.Office.Configuration.IOfficeArtifactRepository, ocrReflection: MiApp.Services.Service.DocumentProcessing.Core.IOcrArtifactReflectionService, officeReflection: MiApp.Services.Service.DocumentProcessing.Core.IOfficeArtifactReflectionService, ocrReader: MiApp.Services.Service.DocumentProcessing.Ocr.Artifacts.IDocumentProcessingOcrTextReadService, resultRepository: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingResultRepository, admission: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdmissionService, sources: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingFileSourceResolver, paths: MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Physical.IStoragePathResolver, ocrOptions: Microsoft.Extensions.Options.IOptions<MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction.Ocr.RespuestaHistoricalOcrOptions>, officeOptions: Microsoft.Extensions.Options.IOptions<MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction.Office.RespuestaHistoricalOfficeExtractionOptions>, integration: Microsoft.Extensions.Options.IOptions<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOptions>? = null Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingDispatchServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingDispatchServiceTests.cs), [ StorageProcessingTextQueryServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingTextQueryServiceTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Firma pública previa usada por jobs, backfill, dispatcher o composición de Program; se preserva el contrato y se añade XML/revisión sin renombrado histórico general.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingResultService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingResultService.InspectFileAsync`0(:StorageProcessingClaim,:StorageProcessingManifestFile,:bool,:CancellationToken)``; hash miembro `adc37e194182721fe29aaf940b53bf7e27738b1f76bd2d500e5e616c1305823d` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

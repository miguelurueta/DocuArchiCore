# Procedencia de página OCR — tarea 9.13

Flujo interno del worker común; no es una API nueva. Continuación hasta el índice en Flujo-Tecnico-Operacion.txt.

```mermaid
sequenceDiagram
participant external_WorkerOcr as OcrWorkerService [external]
participant code_DocumentProcessingOcrJobProcessor as DocumentProcessingOcrJobProcessor [code]
participant code_TesseractRespuestaHistoricalOcrEngine as TesseractRespuestaHistoricalOcrEngine [code]
participant code_ProcedenciaPaginasOcr as ProcedenciaPaginasOcr [code]
participant code_OcrTextChunkService as OcrTextChunkService [code]
external_WorkerOcr->>code_DocumentProcessingOcrJobProcessor: ProcessAsync(request: MiApp.Services.Service.DocumentProcessing.Ocr.Workers.OcrWorkerExecutionRequest, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.DocumentProcessing.Ocr.Workers.OcrWorkerExecutionResult>
code_DocumentProcessingOcrJobProcessor->>code_TesseractRespuestaHistoricalOcrEngine: ExtractAsync(request: MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction.Ocr.RespuestaHistoricalOcrRequest, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction.Ocr.RespuestaHistoricalOcrResult>
alt fuente PDF
code_TesseractRespuestaHistoricalOcrEngine->>code_TesseractRespuestaHistoricalOcrEngine: ExtraerPdfConPaginasAsync(request: MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction.Ocr.RespuestaHistoricalOcrRequest, artifactDirectory: string, provider: string, languages: string, sw: System.Diagnostics.Stopwatch, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction.Ocr.RespuestaHistoricalOcrResult>
code_TesseractRespuestaHistoricalOcrEngine->>code_ProcedenciaPaginasOcr: ExtraerTextoPdfPorPaginas(rutaPdf: string, maximoCaracteres: int, cancelacion: System.Threading.CancellationToken = default): (string Texto, System.Collections.Generic.IReadOnlyList<MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction.Ocr.TramoPaginaOcr> Paginas)
else imagen o TIFF
code_TesseractRespuestaHistoricalOcrEngine->>code_TesseractRespuestaHistoricalOcrEngine: ExtraerImagenConPaginasAsync(request: MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction.Ocr.RespuestaHistoricalOcrRequest, artifactDirectory: string, executable: string, provider: string, languages: string, sw: System.Diagnostics.Stopwatch, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction.Ocr.RespuestaHistoricalOcrResult>
code_TesseractRespuestaHistoricalOcrEngine->>code_ProcedenciaPaginasOcr: ObtenerPaginasTesseract(texto: string, tsv: string): System.Collections.Generic.IReadOnlyList<MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction.Ocr.TramoPaginaOcr>?
end
code_ProcedenciaPaginasOcr-->>code_TesseractRespuestaHistoricalOcrEngine: Texto y tramos o procedencia desconocida [concept]
code_TesseractRespuestaHistoricalOcrEngine->>code_TesseractRespuestaHistoricalOcrEngine: AdjuntarPaginasOcr(resultado: MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction.Ocr.RespuestaHistoricalOcrResult, paginas: System.Collections.Generic.IReadOnlyList<MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction.Ocr.TramoPaginaOcr>?): MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction.Ocr.RespuestaHistoricalOcrResult
code_DocumentProcessingOcrJobProcessor->>code_OcrTextChunkService: CrearFragmentosPorPaginaAsync(ocrJobId: long, artifactId: long, texto: string, paginas: System.Collections.Generic.IReadOnlyList<MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction.Ocr.TramoPaginaOcr>?, alias: string, usuario: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.DocumentProcessing.Ocr.Artifacts.OcrTextChunkResult>
code_OcrTextChunkService->>code_OcrTextChunkService: ValidarMapaPaginas(texto: string, paginas: System.Collections.Generic.IReadOnlyList<MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction.Ocr.TramoPaginaOcr>?): bool
alt mapa invalido
code_OcrTextChunkService-->>code_DocumentProcessingOcrJobProcessor: OCR_CHUNK_PAGE_MAP_INVALID sin persistir [concept]
else mapa valido o desconocido
code_OcrTextChunkService->>code_OcrTextChunkService: ConstruirFragmentosTexto(ocrJobId: long, artifactId: long, texto: string, paginas: System.Collections.Generic.IReadOnlyList<MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction.Ocr.TramoPaginaOcr>?, cancelacion: System.Threading.CancellationToken): System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.DocumentProcessing.Ocr.OcrTextChunk>
Note over code_OcrTextChunkService: CreateManyAsync persiste PageNumber nullable, texto, hash y offsets mediante el repositorio OCR existente [external]
end
```

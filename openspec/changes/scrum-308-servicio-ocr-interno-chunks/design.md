## Context

- Jira issue key: SCRUM-308
- Jira summary: SERVICIO-OCR-INTERNO-CHUNKS
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-308

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

Prompt 07 - Consumo interno de texto OCR y chunks desde Document Processing ESTANDAR ENTERPRISE OPSXJ OBLIGATORIO Este prompt debe cumplir el estandar enterprise validado por: .\Tools\jira-open\opsxj.ps1 prompt-review Docs\Architecture\SevicioOCR\Pormpts\07-ocr-consumo-interno-texto-chunks-document-processing.md El agente de IA no puede cerrar la implementacion si no ejecuta y reporta build, pruebas focales, E2E real y documentacion tecnica actualizada. ROL ESPERADO Actua como arquitecto senior backend de integracion documental, seguridad interna y persistencia de alto volumen. Tu responsabilidad es cerrar el contrato de consumo interno del resultado OCR generado por Document Processing. Debes implementar una solucion reusable para otros servicios internos, sin abrir una API OCR publica separada y sin depender de consultas SQL fragiles como GROUP_CONCAT para reconstruir textos largos. CONTEXTO SCRUM-307 ya implemento: Creacion de jobs por IDocumentProcessingService . Integracion OCR interna desde Document Processing. Persistencia de plain_text.txt y manifest.json . Registro en ra_ocr_artifact con metadata portable: storage_provider storage_root_key relative_path Persistencia de segmentos en ra_ocr_text_chunk . E2E real con PDF fisico, manifest y chunks. Problema pendiente: Los chunks existen en DB, pero no hay contrato interno formal para que otros servicios recuperen: texto completo OCR pagina de chunks metadata portable de artefactos reconstruccion paginada de respaldo No se debe recomendar GROUP_CONCAT como mecanismo productivo porque trunca por group_concat_max_len , memoria, version MySQL y tamano de paquete. OBJETIVO Implementar el contrato interno oficial para consumo de texto OCR desde Document Processing: Leer texto completo desde el artefacto canonico plain_text.txt . Leer chunks OCR paginados desde ra_ocr_text_chunk . Permitir reconstruccion desde chunks solo como fallback interno, usando paginacion ordenada en backend. Exponer metadatos suficientes para trazabilidad, auditoria e integracion con otros servicios internos. Documentar parametros, retornos, errores, pruebas y ejemplos de consumo interno. RESTRICCIONES CRITICAS No crear API publica OCR separada. No crear un endpoint OCR independiente fuera de Document Processing. No consumir repositories directamente desde controllers. No exponer rutas fisicas absolutas al frontend ni a clientes externos. No usar GROUP_CONCAT como contrato productivo. No implementar vectorizacion ni embeddings en este prompt. No duplicar el texto completo en otra tabla nueva. No leer todos los chunks en memoria sin paginacion cuando el texto pueda ser grande. No registrar contenido documental OCR en logs. No registrar tokens, passwords, connection strings, SQL sensible ni rutas fisicas internas en logs. No usar Entity Framework. Todo repository nuevo o modificado debe usar DapperCrudEngine + QueryOptions . Reutilizar codigo existente de OCR, Document Processing y storage antes de crear abstracciones nuevas. ESTRUCTURA AFECTADA Repos afectados esperados: MiApp.Services MiApp.Repository MiApp.Models DocuArchi.Api solo si se decide exponer endpoints Document Processing ya existentes o nuevos endpoints internos controlados. DocuArchiCore para OpenSpec, docs, SQL y pruebas E2E. Tablas afectadas: ra_docproc_job ra_docproc_artifact ra_ocr_job ra_ocr_artifact ra_ocr_text_chunk No se espera crear nueva tabla si ra_ocr_text_chunk y columnas portables de ra_ocr_artifact ya existen. RUTA ESPERADA DE LOS NUEVOS SERVICIOS Modelos internos: MiApp.Models/Models/DocumentProcessing/Ocr/ MiApp.Services/Service/DocumentProcessing/Core/ MiApp.Services/Service/DocumentProcessing/Ocr/Artifacts/ Repositorios: MiApp.Repository/Repositorio/DocumentProcessing/Ocr/Configuration/ Servicios esperados: IDocumentProcessingOcrTextReadService DocumentProcessingOcrTextReadService IOcrTextChunkRepository si ya existe, extenderlo sin romper compatibilidad. IOcrArtifactStore o servicio equivalente existente para resolver artifact storage portable. DTO/modelos internos esperados: DocumentProcessingOcrTextRequest DocumentProcessingOcrTextResult DocumentProcessingOcrChunkPageRequest DocumentProcessingOcrChunkPageResult DocumentProcessingOcrChunkView DocumentProcessingOcrArtifactLocation Si el repo ya tiene nombres equivalentes, reutilizarlos y documentar la decision. CONTROLLER/API SI APLICA Este prompt prioriza consumo interno por servicio. No debe crear API OCR publica separada. Si se decide exponer consumo HTTP para otros modulos o frontend, solo puede hacerse bajo Document Processing y debe cumplir obligatoriamente: Ruta fisica canonica en DocuArchi.Api/Controllers/<Dominio>/<Componente>/ . Ruta fisica canonica: DocuArchi.Api/Controllers/DocumentProcessing/Core/DocumentProcessingController.cs . Ruta HTTP permitida: GET /api/document-processing/jobs/{jobId}/ocr/text GET /api/document-processing/jobs/{jobId}/ocr/chunks?page=1&pageSize=20 [ApiController] . [Authorize] . Respuestas AppResponses<T> . Swagger/OpenAPI con request, response success/error y codigos HTTP. Controller sin SQL. Controller sin acceso directo a repositories. No acceso directo a repositories desde controller. Controller delegando exclusivamente a service/use case. Delegar a service/use case. No exponer rutas fisicas absolutas. No exponer contenido OCR en logs. Patron de errores obligatorio si se toca API/controller: ErrorCatalog . ErrorDescriptor . ErrorResponseFactory . Sanitizacion de errores. Code . UserMessage . requestId . usuarioId . errorCode . metaStatus . Si no se implementa HTTP, la documentacion debe decir explicitamente: No aplica API publica OCR. El consumo entra por IDocumentProcessingOcrTextReadService. REPOSITORIOS Repo principal de specs, docs y pruebas: D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore Repos de codigo: D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Models
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.DTOs Documentos base que deben revisarse y actualizarse si cambian contratos: Docs\Architecture\SevicioOCR\README.md
Docs\Architecture\ServicioDocumentProcessing\README.md
Docs\DocumentProcessing\Ocr\Core\SCRUM-307-servicio-ocr-integracion-e2e-documentacion\ FLUJO OFICIAL Flujo de texto completo Servicio interno llama IDocumentProcessingOcrTextReadService.GetFullTextAsync . El servicio recibe docprocJobId o ocrJobId y defaultDbAlias . Valida que el job Document Processing existe y que processor_type = OCR . Resuelve ra_ocr_job.id . Busca en ra_ocr_artifact el artefacto plain_text . Reconstruye ruta fisica usando: storage_provider storage_root_key relative_path configuracion actual ArtifactStorage.RootPath Lee el archivo plain_text.txt como fuente canonica. Retorna texto completo y metadata sin exponer ruta absoluta. Flujo de chunks paginados Servicio interno llama GetChunksAsync . El servicio recibe docprocJobId o ocrJobId , page , pageSize . Valida limites de paginacion. Consulta ra_ocr_text_chunk ordenado por chunk_index . Retorna chunks con: chunkIndex charStart charEnd tokenCount chunkText chunkHash No usa GROUP_CONCAT . Flujo de reconstruccion fallback Servicio interno llama ReconstructTextFromChunksAsync . El servicio pagina chunks en lotes configurables. Concatena en backend en orden chunk_index . Valida que los indices sean consecutivos. Retorna texto reconstruido y advertencia operativa indicando que la fuente canonica sigue siendo plain_text.txt . CONTRATO INTERNO ESPERADO Ejemplo de interfaz: public interface IDocumentProcessingOcrTextReadService
{
    Task<DocumentProcessingOcrTextResult> GetFullTextAsync(
        DocumentProcessingOcrTextRequest request,
        CancellationToken cancellationToken = default);

    Task<DocumentProcessingOcrChunkPageResult> GetChunksAsync(
        DocumentProcessingOcrChunkPageRequest request,
        CancellationToken cancellationToken = default);

    Task<DocumentProcessingOcrTextResult> ReconstructTextFromChunksAsync(
        DocumentProcessingOcrTextRequest request,
        CancellationToken cancellationToken = default);
} Parametros minimos: public sealed class DocumentProcessingOcrTextRequest
{
    public long? DocprocJobId { get; set; }
    public long? OcrJobId { get; set; }
    public string DefaultDbAlias { get; set; } = string.Empty;
    public string Usuario { get; set; } = "system";
    public int? UsuarioId { get; set; }
    public bool IncludeMetadata { get; set; } = true;
} public sealed class DocumentProcessingOcrChunkPageRequest
{
    public long? DocprocJobId { get; set; }
    public long? OcrJobId { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string DefaultDbAlias { get; set; } = string.Empty;
    public string Usuario { get; set; } = "system";
    public int? UsuarioId { get; set; }
} Retorno minimo: public sealed class DocumentProcessingOcrTextResult
{
    public bool Success { get; set; }
    public long? DocprocJobId { get; set; }
    public long? OcrJobId { get; set; }
    public long? ArtifactId { get; set; }
    public string? Text { get; set; }
    public int TextLength { get; set; }
    public string Source { get; set; } = "plain_text";
    public string? ArtifactHash { get; set; }
    public string? StorageProvider { get; set; }
    public string? StorageRootKey { get; set; }
    public string? RelativePath { get; set; }
    public string? ErrorCode { get; set; }
    public string? ErrorMessage { get; set; }
} public sealed class DocumentProcessingOcrChunkPageResult
{
    public bool Success { get; set; }
    public long? DocprocJobId { get; set; }
    public long? OcrJobId { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalChunks { get; set; }
    public IReadOnlyList<DocumentProcessingOcrChunkView> Chunks { get; set; } = Array.Empty<DocumentProcessingOcrChunkView>();
    public string? ErrorCode { get; set; }
    public string? ErrorMessage { get; set; }
} API PUBLICA No aplica API OCR publica. Si por necesidad de frontend se agrega consumo HTTP, debe vivir en DocumentProcessingController bajo rutas Document Processing, no en un OcrController publico: GET /api/document-processing/jobs/{jobId}/ocr/text
GET /api/document-processing/jobs/{jobId}/ocr/chunks?page=1&pageSize=20 Estos endpoints son opcionales para este prompt. Si se implementan, deben: Usar [ApiController] . Usar [Authorize] . Retornar AppResponses<T> . Delegar al servicio interno. No consultar repositories desde controller. No exponer rutas absolutas. Documentar OpenAPI/Swagger. DI OBLIGATORIA La inyeccion de dependencias debe: Usar extension method modular existente o nuevo. Usar extension method modular en DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs . Ruta esperada si se toca OCR/Document Processing: DocuArchi.Api/Infrastructure/DependencyInjection/RespuestaHistoricalContextServiceCollectionExtensions.cs o DocuArchi.Api/Infrastructure/DependencyInjection/DocumentProcessingServiceCollectionExtensions.cs Registrar IDocumentProcessingOcrTextReadService y dependencias por extension method. Limitar Program.cs a una llamada de alto nivel, por ejemplo: Limitar Program.cs a una llamada de alto nivel. Limitar Program.cs a una llamada de alto nivel, por ejemplo builder.Services.AddDocumentProcessing(builder.Configuration) . Limitar Program.cs a una llamada de alto nivel, por ejemplo builder.Services.Add<Modulo>(builder.Configuration) . builder.Services.AddDocumentProcessing(builder.Configuration); Prohibir multiples AddScoped directos en Program.cs . OBSERVABILIDAD OBLIGATORIA Logs/eventos requeridos: docproc_ocr_text_read_started docproc_ocr_text_read_completed docproc_ocr_text_read_failed docproc_ocr_chunks_read_completed docproc_ocr_chunks_reconstruct_completed Campos obligatorios cuando apliquen: requestId usuarioId operationId docprocJobId ocrJobId artifactId storageProvider storageRootKey relativePath page pageSize chunkCount totalChunks durationMs errorCode metaStatus Prohibido en logs: contenido de chunk_text contenido completo OCR passwords tokens connection strings rutas fisicas absolutas SQL sensible PRUEBAS OBLIGATORIAS Unitarias/focales GetFullTextAsync lee desde plain_text.txt y retorna longitud correcta. GetFullTextAsync falla si no existe plain_text . GetFullTextAsync falla si relative_path intenta escapar del root. GetChunksAsync retorna pagina ordenada por chunk_index . GetChunksAsync valida page >= 1 . GetChunksAsync valida pageSize con maximo configurable. ReconstructTextFromChunksAsync concatena chunks paginados sin GROUP_CONCAT . ReconstructTextFromChunksAsync detecta huecos en chunk_index . Repository usa DapperCrudEngine + QueryOptions . DI registra IDocumentProcessingOcrTextReadService . Contract/API si aplica HTTP Endpoint Document Processing retorna AppResponses<T> . Respuesta no incluye ruta fisica absoluta. Errores incluyen Code y UserMessage . Controller no invoca repositories. Build Ejecutar: dotnet build tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore /p:UseSharedCompilation=false Pruebas focales Ejecutar: dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-build --filter "FullyQualifiedName~DocumentProcessingOcrTextRead|FullyQualifiedName~OcrArtifactServicesTests|FullyQualifiedName~OcrDependencyInjectionTests" E2E REAL OBLIGATORIO El E2E debe usar un OCR real ya generado por SCRUM-307 o crear uno nuevo mediante: POST /api/document-processing/jobs Validaciones obligatorias: Crear o localizar ra_docproc_job real con processor_type = OCR . Confirmar ra_ocr_job . Confirmar ra_ocr_artifact con: plain_text artifact_manifest storage_provider storage_root_key relative_path Confirmar archivo fisico plain_text.txt . Confirmar ra_ocr_text_chunk con COUNT(*) > 0 . Consumir texto completo por servicio interno. Consumir chunks paginados por servicio interno. Reconstruir texto por chunks paginados y validar longitud contra plain_text.txt . Probar que no se usa GROUP_CONCAT en el E2E ni en el servicio. Evidencia minima a guardar: Tools/e2e-agent/reports/scrum-xxx-ocr-text-read/ Resumen esperado: {
  "docprocJobId": 8,
  "ocrJobId": 7,
  "plainArtifactId": 3,
  "chunkCount": 30,
  "plainTextLength": 120000,
  "reconstructedTextLength": 120000,
  "firstPageChunkCount": 10,
  "storageProvider": "FileSystem",
  "storageRootKey": "OCR_ARTIFACTS",
  "relativePath": "OCR/2026/06/30/DOCUMENT_PROCESSING/0000000007/plain_text.txt"
} DOCUMENTACION TECNICA OBLIGATORIA DEL CAMBIO Crear carpeta tecnica propia: Docs\DocumentProcessing\Ocr\Core\SCRUM-XXX-consumo-interno-texto-chunks-ocr\ Ruta obligatoria de documentacion tecnica: Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/ Para este cambio, reemplazar por: Docs/DocumentProcessing/Ocr/Core/SCRUM-XXX-consumo-interno-texto-chunks-ocr/ Archivos minimos: 01-Resumen.md 02-Modelo-De-Requerimientos.md 02-Cambios-Tecnicos.md 03-Funciones.md 04-Funciones.md 04-Contratos.md 05-Contratos-Api.md 05-Pruebas.md 06-Documento-Tecnico-Frontend.md 06-Observabilidad.md 07-Pruebas.md 08-Observabilidad.md 09-Riesgos-Y-Compatibilidad.md Diagramas/01-Casos-De-Uso.md Diagramas/02-Secuencia.md Diagramas/03-Estados.md Diagramas/04-Clases.md Reglas: Si no hay API publica, 05-Contratos-Api.md debe decir explicitamente No aplica API publica OCR y documentar el contrato interno. Si no hay frontend, 06-Documento-Tecnico-Frontend.md debe decir No aplica consumo frontend directo y explicar que el consumo es interno. 04-Funciones.md debe documentar cada metodo publico/interno: parametros, retorno, errores. 05-Pruebas.md debe existir aunque tambien exista 07-Pruebas.md ; si se mantiene doble nomenclatura, uno puede ser indice y el otro evidencia detallada. 07-Pruebas.md debe incluir comandos exactos, resultado real y evidencia E2E. Los diagramas deben usar Mermaid cuando aplique. ACTUALIZAR DOCUMENTACION TECNICA EXISTENTE POR CODIGO DOCUMENTADO Actualizar obligatoriamente si el codigo cambia: Docs\\Architecture\\SevicioOCR\\README.md Docs\\Architecture\\ServicioDocumentProcessing\\README.md Docs\\DocumentProcessing\\Ocr\\Core\\SCRUM-307-servicio-ocr-integracion-e2e-documentacion\\07-Pruebas.md Docs\\DocumentProcessing\\Ocr\\Core\\SCRUM-307-servicio-ocr-integracion-e2e-documentacion\\04-Funciones.md Debe quedar claro: plain_text.txt es la fuente canonica completa. ra_ocr_text_chunk es para consulta parcial/paginada. GROUP_CONCAT queda prohibido como contrato productivo. La reconstruccion completa desde chunks es fallback interno y se hace paginada. CODIGO DOCUMENTADO Cada clase/interfaz publica o interna reusable creada/modificada debe quedar documentada en la carpeta tecnica: Responsabilidad. Parametros. Retorno. Errores. Dependencias. Reglas de seguridad. Pruebas que la cubren. No agregar comentarios triviales al codigo. Solo comentar bloques complejos si el comportamiento no es obvio. CRITERIOS DE ACEPTACION Existe contrato interno para leer texto OCR completo. Existe contrato interno para leer chunks paginados. No se usa GROUP_CONCAT en codigo productivo ni E2E. El texto completo se obtiene desde plain_text.txt . Los chunks se consultan paginados desde ra_ocr_text_chunk . La reconstruccion desde chunks valida orden consecutivo. No se exponen rutas fisicas absolutas. Repositories usan DapperCrudEngine + QueryOptions . DI registra los nuevos servicios por extension modular. Build pasa. Pruebas focales pasan. E2E real pasa con evidencia. Documentacion tecnica queda completa y vinculada. opsxj prompt-review no reporta blockers. ENTREGABLE FINAL DEL AGENTE El cierre debe reportar: Archivos de codigo modificados por repo. Archivos SQL/migraciones creados o razon de no requerirse. Carpeta tecnica creada. Documentacion existente actualizada. Comandos de build y pruebas ejecutados con resultado. Evidencia E2E real. Riesgos residuales. Confirmacion de que no se usa GROUP_CONCAT como contrato productivo. Resultado de opsxj prompt-review .

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-308-servicio-ocr-interno-chunks.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: DocuArchiCore coordinator PR validates OpenSpec, tests, docs and E2E evidence after satellite PRs are available.

Full reconstruct policy: full_reconstruct required before archive; publish validated locally with build, focal tests, E2E and OpenSpec strict validation.

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Models | implementation_required | build_and_tests | none | Models contract compiles and tests pass. |
| 2 | MiApp.Repository | implementation_required | build_and_tests | MiApp.Models | Repository uses DapperCrudEngine + QueryOptions and no GROUP_CONCAT. |
| 3 | MiApp.Services | implementation_required | build_and_tests | MiApp.Models, MiApp.Repository | Internal service tests pass. |
| 4 | DocuArchi.Api | implementation_required | build_and_tests | MiApp.Services, MiApp.Repository | DI tests pass; no Program.cs registration and no public OCR API. |
| 5 | DocuArchiCore | implementation_required | full_reconstruct | all satellites | OpenSpec strict, docs, E2E and architecture review evidence pass. |

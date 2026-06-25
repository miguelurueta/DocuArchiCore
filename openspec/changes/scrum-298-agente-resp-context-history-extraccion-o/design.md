## Context

- Jira issue key: SCRUM-298
- Jira summary: AGENTE-RESP-CONTEXT-HISTORY-EXTRACCION-OFICCE
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-298

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

Prompt 13 - Extraccion Office y conversion temporal DOC legacy para contexto historico ROL ESPERADO Actua como arquitecto senior .NET/C# especializado en procesamiento documental backend, APIs administrativas internas, integracion segura con herramientas externas, observabilidad operacional y pruebas E2E reales para componentes consumidos por agentes de IA. Tu trabajo es extender la extraccion documental historica existente para soportar documentos Office comunes, sin redisenar el componente ni romper las garantias ya cerradas en SCRUM-297. CONTEXTO El contexto historico de respuestas ya cuenta con: Servicio interno IRespuestaHistoricalDocumentExtractionService . Descubrimiento documental en ra_context_history_document_index . Persistencia de fragmentos en ra_context_history_document_fragment . Estados terminales: ready , pending_ocr , unsupported , failed , skipped , skipped_duplicate . Proteccion de calidad textual: texto corrupto o glyphs ilegibles quedan en pending_ocr con CTX_HIST_DOC_LOW_TEXT_QUALITY . Limpieza obligatoria de fragmentos obsoletos cuando un documento deja de ser ready . E2E real con ID_RESPUESTA_RADICADO = 615 . Problema observado: document_context_id=2
stable_source_id=historico:principal:615:IMP03GESTIONTMP:5722
gabinete=IMP03GESTIONTMP
id_documento=5722
extension=.docx
estado=unsupported
error=CTX_HIST_DOC_UNSUPPORTED_EXTENSION Los documentos Word/Office son comunes en el historico y deben poder aportar contexto al agente cuando contengan texto extraible real. Estado actual del extractor: .txt -> extrae texto. .pdf -> extrae texto con iText. imagenes -> pending_ocr . .doc , .docx , .xls , .xlsx , .ppt , .pptx , .xml -> unsupported . Dependencias observadas: MiApp.Services ya tiene itext , QuestPDF , System.Drawing.Common y ClosedXML . No se encontro DocumentFormat.OpenXml , NPOI, Aspose, Tika ni servicio existente para leer Word. ClosedXML se usa para generar .xlsx , no para extraccion documental historica. OBJETIVO Implementar soporte controlado de extraccion textual para documentos Office dentro del flujo existente de IRespuestaHistoricalDocumentExtractionService . Alcance esperado: .docx : extraer texto real de documentos Word modernos. .xlsx : extraer texto de celdas si se decide incluir Excel en el mismo cambio, reutilizando ClosedXML ya existente. .doc legacy binario: convertir temporalmente usando LibreOffice/ soffice headless si y solo si la herramienta esta instalada/configurada; luego extraer desde el artefacto convertido. Crear una carpeta propia de publicacion de artefactos temporales de conversion, aislada del almacenamiento documental original. Integrar resultados al pipeline existente: calidad textual, fragmentacion, hashes, fragmentos, eventos, reporte operativo, E2E real y documentacion. El resultado final debe permitir que document_context_id=2 u otros .docx reales dejen de caer en unsupported cuando contienen texto extraible, y terminen en ready con fragmentos persistidos. FUERA DE ALCANCE No implementar OCR. No instalar LibreOffice desde el codigo. No agregar Microsoft Office Interop. No depender de Microsoft Office instalado. No usar automatizacion COM. No introducir librerias comerciales como Aspose, GroupDocs o GemBox sin aprobacion explicita. No convertir documentos en ubicaciones de almacenamiento original. No modificar bytes originales del gabinete. No exponer paths fisicos, temporales, texto completo, bytes ni URLs en respuestas administrativas. No indexar contenido corrupto o no legible. No hacer conversion masiva sin limites. RESTRICCIONES CRITICAS Reutilizar IRespuestaHistoricalDocumentExtractionService ; no duplicar logica en controllers. Mantener el flujo administrativo ya existente de extraer-documentos . Mantener permisos productivos existentes: gcor.ctxhist.index.operar . Mantener validacion de defaulalias , usuario autenticado, force/reason , limites y dryRun . No cambiar el contrato publico del agente salvo que exista defecto bloqueante. No cambiar estructura de tablas salvo necesidad estricta documentada con SQL. No usar Entity Framework. No SQL en controllers. No loguear contenido documental. No dejar fragmentos persistidos en documentos pending_ocr , unsupported o failed . Si una conversion falla para un documento, el lote debe continuar con los demas. Si dryRun=true , no escribir artefactos persistentes, estados, eventos ni fragmentos. Si se crean temporales durante dryRun , deben eliminarse en el mismo flujo. Todo archivo temporal debe quedar bajo carpeta controlada y limpiarse al final del procesamiento o ante error. ESTRUCTURA AFECTADA Repositorios principales: D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\MiApp.Services D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\MiApp.Models D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\MiApp.DTOs D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\MiApp.Repository D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\DocuArchi.Api D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\DocuArchiCore Rutas canonicas: MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/
MiApp.Models/Models/GestionCorrespondencia/AgentContext/ContextoHistorico/
MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/
MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/
DocuArchiCore/tests/TramiteDiasVencimiento.Tests/
DocuArchiCore/Tools/e2e-agent/
DocuArchiCore/Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/ RUTA ESPERADA DE NUEVOS SERVICIOS Si no existe equivalente, crear servicios pequenos y testeables en: MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/Office/ Nombres sugeridos: IRespuestaHistoricalOfficeTextExtractor.cs
RespuestaHistoricalOfficeTextExtractor.cs
IRespuestaHistoricalLegacyDocConverter.cs
RespuestaHistoricalLibreOfficeDocConverter.cs
RespuestaHistoricalOfficeExtractionOptions.cs
RespuestaHistoricalOfficeArtifactPaths.cs No crear controllers nuevos si el flujo existente extraer-documentos puede invocar el extractor extendido. CARPETA DE PUBLICACION DE ARTEFACTOS Crear una carpeta propia para artefactos temporales/controlados de conversion. No usar carpetas de gabinete ni rutas originales. Ruta base esperada configurable: <ContentRoot>/App_Data/ContextoHistorico/DocumentExtractionArtifacts/ Subestructura sugerida: DocumentExtractionArtifacts/
  office-conversion/
    yyyyMMdd/
      <operationId>/
        <documentContextId>/
          input-info.json
          converted.docx
          converted.txt
          conversion-result.json Reglas: El path debe resolverse desde configuracion o desde ContentRoot ; no hardcodear D:\\ . El artefacto convertido debe tener nombre generado por sistema, no usar nombre original sin sanitizar. Guardar solo metadata tecnica minima en JSON: extension original, extension destino, duracion, exit code, tamanos, estado. No guardar texto documental completo en JSON. El contenido convertido puede existir temporalmente solo para extraccion; si se conserva para auditoria tecnica, debe quedar documentado y limitado por retencion. Implementar limpieza por operacion cuando cleanupArtifacts=true . Si se conserva artefacto convertido, nunca debe exponerse por API. CONFIGURACION ESPERADA Agregar configuracion si no existe: {
  "ContextoHistorico": {
    "DocumentExtraction": {
      "Office": {
        "EnableDocxExtraction": true,
        "EnableXlsxExtraction": true,
        "EnableLegacyDocConversion": false,
        "LibreOfficeExecutablePath": "",
        "ArtifactsRoot": "",
        "ConversionTimeoutSeconds": 60,
        "MaxConvertedFileBytes": 10485760,
        "CleanupArtifacts": true
      }
    }
  }
} Reglas: .docx no debe depender de LibreOffice. .xlsx debe reutilizar ClosedXML si queda en alcance. .doc requiere EnableLegacyDocConversion=true y LibreOfficeExecutablePath valido. Si LibreOfficeExecutablePath esta vacio o no existe, .doc debe quedar unsupported con codigo especifico. No buscar ejecutables en rutas arbitrarias sin configuracion explicita salvo que el repo ya tenga patron seguro para herramientas externas. FLUJO OFICIAL .docx extraer-documentos
  -> RespuestaHistoricalDocumentExtractionAdminService
  -> IRespuestaHistoricalDocumentExtractionService
  -> ResolveDocumentFileAsync
  -> ExtractText
  -> OfficeTextExtractor.ExtractDocxText
  -> EvaluateTextQuality
  -> BuildFragments
  -> PersistTerminalAsync(ready)
  -> InsertFragmentAsync
  -> InsertEventAsync .xlsx ExtractText
  -> OfficeTextExtractor.ExtractXlsxText con ClosedXML
  -> normalizar hojas/filas/celdas sin formulas peligrosas
  -> EvaluateTextQuality
  -> fragmentar/persistir .doc legacy ExtractText
  -> detectar .doc
  -> validar EnableLegacyDocConversion
  -> validar LibreOfficeExecutablePath
  -> crear carpeta temporal de operacion
  -> ejecutar soffice --headless --convert-to docx --outdir <artifactDir> <input.doc>
  -> timeout estricto
  -> validar exit code y archivo convertido
  -> extraer texto del .docx convertido
  -> limpiar artefactos si aplica
  -> EvaluateTextQuality
  -> fragmentar/persistir Si falla conversion: status=unsupported o failed segun causa
error_code=CTX_HIST_DOC_LEGACY_DOC_CONVERTER_UNAVAILABLE
error_code=CTX_HIST_DOC_LEGACY_DOC_CONVERSION_FAILED
error_code=CTX_HIST_DOC_LEGACY_DOC_CONVERSION_TIMEOUT
fragment_count=0
sin fragmentos persistidos
evento auditable Decision de estado: Convertidor no configurado: unsupported . Ejecutable no existe/no permitido: unsupported . Timeout/proceso falla: failed si es incidente operacional recuperable. Conversion produce texto corrupto: pending_ocr con CTX_HIST_DOC_LOW_TEXT_QUALITY . Conversion produce texto usable: ready . IMPLEMENTACION TECNICA OBLIGATORIA DOCX Usar una estrategia mantenible: Preferido: agregar DocumentFormat.OpenXml si el equipo aprueba dependencia NuGet nueva. Alternativa sin NuGet nueva: leer el .docx como ZIP ( System.IO.Compression ) y parsear XML interno con APIs BCL. Si se exige cero dependencia NuGet nueva, implementar lectura minima: word/document.xml
word/header*.xml
word/footer*.xml Extraer texto de nodos w:t , preservar separadores razonables con w:p , w:tab , w:br . No ejecutar macros, objetos embebidos, links ni contenido externo. XLSX Si se incluye: Reutilizar ClosedXML . Leer valores visibles de celdas, no formulas ejecutadas. Limitar hojas, filas, columnas y caracteres. Incluir nombre de hoja como contexto minimo. DOC legacy con LibreOffice Usar System.Diagnostics.Process con: UseShellExecute=false CreateNoWindow=true redireccion de stdout/stderr timeout estricto kill de proceso si excede timeout argumentos sin concatenacion insegura ruta ejecutable validada ruta de salida bajo artifacts root No usar cmd.exe . No construir comandos como string con paths interpolados. No usar COM/Interop. OBSERVABILIDAD OBLIGATORIA Logs estructurados por documento: operationId requestId stableSourceId documentContextId idRespuestaRadicado idDocumento gabinete sourceType extensionOriginal conversionEnabled conversionAttempted conversionStatus durationMs extractionStatus errorCode No loguear: texto documental fragmentos completos paths fisicos originales paths temporales completos stdout/stderr completo si contiene paths o contenido bytes tokens connection strings Eventos en ra_context_history_context_events : event_type=document_extraction
event_status=ready|pending_ocr|unsupported|failed|skipped
error_code=<codigo funcional> Codigos minimos: CTX_HIST_DOC_OFFICE_DOCX_READER_FAILED
CTX_HIST_DOC_OFFICE_XLSX_READER_FAILED
CTX_HIST_DOC_LEGACY_DOC_CONVERTER_UNAVAILABLE
CTX_HIST_DOC_LEGACY_DOC_CONVERSION_FAILED
CTX_HIST_DOC_LEGACY_DOC_CONVERSION_TIMEOUT
CTX_HIST_DOC_LOW_TEXT_QUALITY PRUEBAS OBLIGATORIAS Unit tests Agregar pruebas en: DocuArchiCore/tests/TramiteDiasVencimiento.Tests/ Casos minimos: .docx con parrafos simples -> ready , fragmentos > 0. .docx con tablas -> incluye texto de celdas. .docx vacio -> pending_ocr o failed funcional segun criterio documentado, sin fragmentos. .docx corrupto/no ZIP -> failed con codigo sanitizado, sin fragmentos. .docx con texto de baja calidad -> pending_ocr , sin fragmentos, limpia previos. .xlsx si se implementa -> ready , texto de celdas, limites aplicados. .doc con conversion deshabilitada -> unsupported , CTX_HIST_DOC_LEGACY_DOC_CONVERTER_UNAVAILABLE , sin fragmentos. .doc con path de LibreOffice invalido -> unsupported , sin fragmentos. .doc con timeout simulado -> failed , sin fragmentos. dryRun=true no persiste estados, fragmentos ni artefactos retenidos. force=true reprocesa y reemplaza fragmentos previos. Estados no ready limpian fragmentos previos. Integration tests focales Si el ambiente de CI no tiene LibreOffice, los tests de conversion .doc deben ser opt-in: RUN_LIBREOFFICE_DOC_CONVERSION_TESTS=1
LIBREOFFICE_EXECUTABLE_PATH=C:\Program Files\LibreOffice\program\soffice.exe Si no estan esas variables, omitir solo los tests de conversion .doc , no los de .docx . E2E real Extender el E2E live existente: Tools/e2e-agent/test/scrum293ContextHistoryFullPipeline.live.e2e.test.js Escenarios: Ejecutar extraer-documentos para respuesta real que tenga .docx . Verificar que al menos un .docx queda ready con fragment_count > 0 . Verificar fragmentosPersistidos incrementa. Verificar que unsupported disminuye cuando el documento era .docx extraible. Verificar que documentos .doc legacy quedan: ready si LibreOffice esta habilitado y conversion funciona; unsupported con codigo especifico si no esta configurado. Verificar SQL: no hay fragmentos para unsupported , failed , pending_ocr ; hay fragmentos para .docx ready . SQL DE EVIDENCIA Consultar documentos Office: SELECT
  id,
  id_respuesta_radicado,
  source_type,
  stable_source_id,
  id_documento,
  gabinete,
  extension,
  extraction_status,
  extraction_error_code,
  extraction_error_message,
  fragment_count,
  last_attempt_at
FROM ra_context_history_document_index
WHERE id_respuesta_radicado = 615
  AND (
    extension IN ('.doc', '.docx', '.xls', '.xlsx')
    OR metadata_json LIKE '%docx%'
    OR metadata_json LIKE '%xlsx%'
  )
ORDER BY id; Validar fragmentos de documentos Office ready: SELECT
  di.id,
  di.stable_source_id,
  di.extension,
  di.extraction_status,
  di.fragment_count,
  COUNT(df.id) AS fragmentos_persistidos
FROM ra_context_history_document_index di
LEFT JOIN ra_context_history_document_fragment df
  ON df.document_context_id = di.id
WHERE di.id_respuesta_radicado = 615
GROUP BY di.id, di.stable_source_id, di.extension, di.extraction_status, di.fragment_count
ORDER BY di.id; Validar que estados no consumibles no exponen fragmentos: SELECT
  di.id,
  di.stable_source_id,
  di.extraction_status,
  di.extraction_error_code,
  di.fragment_count,
  COUNT(df.id) AS fragmentos_persistidos
FROM ra_context_history_document_index di
LEFT JOIN ra_context_history_document_fragment df
  ON df.document_context_id = di.id
WHERE di.extraction_status IN ('pending_ocr', 'unsupported', 'failed')
GROUP BY di.id, di.stable_source_id, di.extraction_status, di.extraction_error_code, di.fragment_count
HAVING COUNT(df.id) > 0
   OR COALESCE(di.fragment_count, 0) > 0; Resultado esperado: 0 filas DOCUMENTACION TECNICA OBLIGATORIA Actualizar o crear documentacion en: DocuArchiCore/Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/ Debe incluir: objetivo del cambio; formatos nuevos soportados; formatos aun no soportados; configuracion de LibreOffice; carpeta de artefactos; politica de limpieza; flujo .docx ; flujo .xlsx si aplica; flujo .doc legacy; codigos de error; observabilidad; SQL de evidencia; tablas afectadas; riesgos residuales; comandos de build/test/E2E; resultado real contra caso 615 o caso equivalente; nota explicita de que no se ejecutan macros ni links externos. Tambien actualizar: DocuArchiCore/Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/SCRUM-297-agente-resp-context-history-extraccion-operativa/
DocuArchiCore/Tools/e2e-agent/docs/SCRUM-293-E2E-MANUAL.md CRITERIOS DE ACEPTACION .docx real con texto termina ready . .docx real genera fragmentos persistidos. .docx corrupto no genera fragmentos. .docx con glyphs/texto ilegible termina pending_ocr . .doc legacy no queda como ready salvo conversion real exitosa con LibreOffice configurado. .doc legacy sin LibreOffice configurado queda unsupported con codigo especifico. Ningun documento pending_ocr , unsupported o failed conserva fragmentos. El flujo existente extraer-documentos sigue funcionando. E2E real sigue pasando. Build y pruebas focales pasan. Documentacion tecnica queda actualizada. ENTREGABLE FINAL Reportar: archivos modificados; servicios nuevos; configuracion agregada; formatos soportados; comportamiento .doc , .docx , .xlsx ; codigos de error; carpeta de artefactos; limpieza de artefactos; pruebas unitarias; E2E real; SQL de evidencia; riesgos residuales; instrucciones para habilitar LibreOffice headless en ambiente local/servidor.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-298-agente-resp-context-history-extraccion-o.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: DocuArchiCore coordinator PR https://github.com/miguelurueta/DocuArchiCore/pull/389

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Services | implementation | repo_build | n/a | Office extraction services compile; .docx and .doc fallback tests pass |
| 2 | DocuArchi.Api | implementation | repo_build | MiApp.Services | DI and configuration compile without Program.cs direct registration |
| 3 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Services, DocuArchi.Api | OpenSpec validation, documentation review, focused build/tests and E2E instructions |

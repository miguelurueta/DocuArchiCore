# SCRUM-299 - Extraccion OCR Contexto Historico

## Objetivo

Implementar OCR local real para el pipeline de extraccion documental historica, integrado al servicio existente de `IRespuestaHistoricalDocumentExtractionService`, sin cambiar el flujo administrativo ni la persistencia base del agente.

## Alcance

- OCR local con proveedor `TesseractLocal` para imagenes y proveedor `OcrMyPdfLocal` para PDF escaneado de alto volumen.
- PDF escaneado se procesa con `OCRmyPDF + Tesseract` y luego se extrae la capa textual con iText.
- Configuracion apagada por defecto mediante `RespuestaHistoricalContext:DocumentExtraction:Ocr:Enabled=false`.
- Reprocesamiento de documentos `pending_ocr` usando el endpoint existente de extraccion documental con `includeOcr=true`.
- Persistencia de fragmentos OCR solo cuando la salida cumple calidad minima.
- Marcado operativo `pending_ocr` cuando OCR esta deshabilitado, no instalado, falla, vence timeout o produce texto insuficiente.
- Observabilidad en eventos de contexto historico sin exponer rutas fisicas ni texto completo.

## Fuera De Alcance

- Instalar Tesseract, OCRmyPDF o Ghostscript desde codigo.
- Consumir APIs externas de OCR.
- Crear nuevas tablas.
- Indexar fragmentos corruptos o de baja confianza.
- Cambiar el permiso operativo `gcor.ctxhist.index.operar`.
- Mover documentacion a `Docs/<Dominio>/<Componente>/Core`; la ruta correcta es `Docs/<Dominio>/<Componente>/ContextoHistorico`.

## Repos Impactados

| Repo | Alcance |
| --- | --- |
| `MiApp.DTOs` | Campos `includeOcr`, `ocrProvider` y contadores OCR en contratos administrativos. |
| `MiApp.Models` | Opciones y resultado interno OCR para el pipeline de extraccion. |
| `MiApp.Services` | Motor OCR local, evaluacion de calidad e integracion con extractor documental. |
| `DocuArchi.Api` | Registro DI y configuracion `RespuestaHistoricalContext:DocumentExtraction:Ocr`. |
| `DocuArchiCore` | OpenSpec, pruebas focales y documentacion tecnica. |

## Validacion

- `dotnet build MiApp.DTOs`: PASS.
- `dotnet build MiApp.Models`: PASS.
- `dotnet build MiApp.Services`: PASS.
- `dotnet build DocuArchi.Api` con `OutputPath` aislado por proceso API local: PASS.
- `dotnet test ... --filter "RespuestaHistoricalDocumentExtractionServiceTests|RespuestaHistoricalContextDependencyInjectionTests"` con `OutputPath` aislado: PASS, 9/9.
- Herramientas locales OCR verificadas: OCRmyPDF `17.7.0`, Ghostscript `10.07.1`, Tesseract con idiomas `eng`, `osd`, `spa`.

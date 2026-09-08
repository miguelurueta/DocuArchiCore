# Modelo De Requerimientos

## Requerimientos Funcionales

| ID | Requerimiento | Resultado Esperado |
| --- | --- | --- |
| RF-01 | Ejecutar OCR local solo cuando el request indique `includeOcr=true`. | El flujo actual sin OCR se mantiene compatible. |
| RF-02 | Soportar proveedor `TesseractLocal`. | El servicio invoca `tesseract` headless para imagenes con idiomas configurables. |
| RF-02A | Soportar proveedor `OcrMyPdfLocal`. | PDF escaneado usa `ocrmypdf` para generar capa textual y luego iText para extraer texto. |
| RF-03 | Reprocesar documentos `pending_ocr`. | El mismo endpoint `extraer-documentos` puede volver a intentar OCR. |
| RF-04 | Persistir fragmentos OCR solo si pasan calidad. | `ra_context_history_document_fragment` recibe texto util con hash estable. |
| RF-05 | Marcar pendientes OCR operativos. | `extraction_status='pending_ocr'` y codigo auditable. |

## Requerimientos No Funcionales

| ID | Requerimiento | Criterio |
| --- | --- | --- |
| RNF-01 | Configuracion segura. | OCR queda apagado por defecto. |
| RNF-02 | Sin instalacion desde codigo. | La ruta del binario se recibe por configuracion. |
| RNF-03 | Observabilidad sin fuga de datos. | No se registran rutas fisicas ni texto completo. |
| RNF-04 | Extensibilidad. | El contrato `IRespuestaHistoricalOcrEngine` permite nuevos proveedores. |
| RNF-05 | Idempotencia operacional. | Reintentos limpian fragmentos no listos y actualizan estado del documento. |

## Criterios De Aceptacion

- Si `includeOcr=false`, imagenes/documentos digitalizados siguen quedando `pending_ocr` sin invocar motor OCR.
- Si `includeOcr=true` y OCR esta deshabilitado, el documento queda `pending_ocr` con `CTX_HIST_OCR_DISABLED`.
- Si `includeOcr=true` y Tesseract no existe para imagenes, el documento queda `pending_ocr` con `CTX_HIST_OCR_ENGINE_NOT_FOUND`.
- Si `includeOcr=true`, `ocrProvider=OcrMyPdfLocal` y OCRmyPDF/Ghostscript no esta disponible, el documento queda `pending_ocr` con `CTX_HIST_OCR_PDF_ENGINE_NOT_FOUND`.
- Si OCR retorna texto de baja calidad, no se persisten fragmentos y se registra alerta operativa.
- Si OCR retorna texto valido, el documento queda `ready` y sus fragmentos se persisten con metadata OCR.

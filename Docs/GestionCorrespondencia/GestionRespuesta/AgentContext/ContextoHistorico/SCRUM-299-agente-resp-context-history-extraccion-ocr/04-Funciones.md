# Funciones

## IRespuestaHistoricalOcrEngine

Responsabilidad:

- Recibir un archivo fisico resuelto por el pipeline documental.
- Ejecutar el proveedor OCR configurado.
- Devolver texto, confianza media y metadata sin exponer rutas fisicas.

Resultado esperado:

- `Success=true` cuando existe texto util y confianza suficiente.
- `Success=false` con codigo operativo cuando OCR no puede producir texto usable.

## TesseractRespuestaHistoricalOcrEngine

Responsabilidad:

- Ejecutar `tesseract` en modo headless para imagenes.
- Ejecutar `ocrmypdf` para PDF escaneado cuando `ocrProvider=OcrMyPdfLocal`.
- Generar salidas temporales `.txt`, `.tsv` o PDF con capa textual en carpeta de artefactos.
- Calcular confianza media desde TSV cuando aplica.
- Aplicar timeout y limpieza de artefactos segun configuracion.

Codigos principales:

| Codigo | Uso |
| --- | --- |
| `CTX_HIST_OCR_DISABLED` | OCR solicitado pero apagado por configuracion. |
| `CTX_HIST_OCR_SOURCE_NOT_FOUND` | El archivo fisico no existe. |
| `CTX_HIST_OCR_ENGINE_NOT_FOUND` | El binario Tesseract no esta disponible. |
| `CTX_HIST_OCR_PDF_PROVIDER_REQUIRED` | PDF escaneado fue solicitado con un proveedor no apto para PDF. |
| `CTX_HIST_OCR_PDF_ENGINE_NOT_FOUND` | El binario OCRmyPDF/Ghostscript requerido para PDF no esta disponible. |
| `CTX_HIST_OCR_PDF_FAILED` | OCRmyPDF termino con error o no genero PDF con capa textual. |
| `CTX_HIST_OCR_TIMEOUT` | El proceso supero el timeout configurado. |
| `CTX_HIST_OCR_FAILED` | Tesseract termino con error. |
| `CTX_HIST_OCR_NO_TEXT` | OCR no produjo texto. |
| `CTX_HIST_OCR_LOW_CONFIDENCE` | Texto producido no supera calidad minima. |

## RespuestaHistoricalOcrQualityEvaluator

Responsabilidad:

- Parsear TSV de Tesseract.
- Calcular confianza media ignorando valores negativos/no validos.
- Evaluar longitud minima y umbral de confianza.

## IRespuestaHistoricalDocumentExtractionService

Responsabilidad nueva:

- Decidir si intenta OCR segun `IncludeOcr`.
- Persistir `ready` con fragmentos OCR cuando pasa calidad.
- Persistir `pending_ocr` sin fragmentos cuando OCR no entrega texto usable.
- Insertar eventos operativos OCR.

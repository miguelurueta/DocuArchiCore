# Contratos API

## Endpoint Existente

El cambio se integra al endpoint administrativo existente de extraccion documental del contexto historico. No se crea endpoint nuevo.

Request conceptual:

```json
{
  "idRespuestaRadicado": 615,
  "maxDocumentos": 20,
  "includeOcr": true,
  "ocrProvider": "OcrMyPdfLocal"
}
```

## Parametros Nuevos

| Campo | Tipo | Default | Descripcion |
| --- | --- | --- | --- |
| `includeOcr` | boolean | `false` | Habilita intento OCR para documentos que el extractor textual no puede dejar `ready`. |
| `ocrProvider` | string | `TesseractLocal` | Proveedor solicitado. `TesseractLocal` aplica a imagenes; `OcrMyPdfLocal` aplica a PDF escaneado. |

## Respuesta

Campos nuevos de resumen:

```json
{
  "ocrProcessed": 1,
  "ocrReady": 0,
  "ocrPending": 1,
  "ocrFailed": 0
}
```

Campos nuevos por documento:

```json
{
  "idRespuestaRadicado": 615,
  "idDocumento": 123,
  "gabinete": "CORRESPO",
  "extractionStatus": "pending_ocr",
  "extractionErrorCode": "CTX_HIST_OCR_PDF_ENGINE_NOT_FOUND",
  "ocrAttempted": true,
  "ocrProvider": "OcrMyPdfLocal",
  "ocrMeanConfidence": null
}
```

## Permiso

Se mantiene el permiso oficial:

`gcor.ctxhist.index.operar`

No se agregan permisos hardcodeados ni claims nuevos en SCRUM-299.

## Compatibilidad

Si el cliente no envia `includeOcr`, el flujo conserva el comportamiento previo: documentos digitalizados quedan como `pending_ocr` y no se invoca motor OCR.

Para PDF escaneado de alto volumen, el cliente debe enviar `ocrProvider=OcrMyPdfLocal` y el ambiente debe tener disponible `ocrmypdf`, Ghostscript y Tesseract. Si falta el motor PDF, el documento queda `pending_ocr` con `CTX_HIST_OCR_PDF_ENGINE_NOT_FOUND`.

# Observabilidad

## Eventos

SCRUM-299 usa la tabla existente de eventos de contexto historico.

Evento OCR:

| Campo | Valor |
| --- | --- |
| `event_type` | `document_extraction_ocr` |
| `event_status` | `ocr_started`, `ocr_ready`, `ocr_pending`, `ocr_low_quality` |
| `id_respuesta_radicado` | Respuesta procesada |
| `id_documento` | Documento fisico cuando aplica |
| `gabinete` | Gabinete origen |
| `error_code` | Codigo OCR si no queda `ready` |
| `error_message` | Mensaje operativo sin ruta fisica ni texto completo |

## Metadata

`ra_context_history_document_index.metadata_json` puede incluir:

```json
{
  "ocr": {
    "attempted": true,
    "provider": "OcrMyPdfLocal",
    "languages": "spa+eng",
    "meanConfidence": 74.3,
    "durationMs": 1820
  }
}
```

`ra_context_history_document_fragment.metadata_json` puede incluir metadata OCR equivalente solo cuando el documento queda `ready`.

## Codigos Operativos

| Codigo | Accion Recomendada |
| --- | --- |
| `CTX_HIST_OCR_DISABLED` | Habilitar configuracion OCR si el ambiente debe procesar digitalizados. |
| `CTX_HIST_OCR_ENGINE_NOT_FOUND` | Instalar/configurar Tesseract y `spa.traineddata`. |
| `CTX_HIST_OCR_PDF_PROVIDER_REQUIRED` | Ejecutar PDF escaneado con `ocrProvider=OcrMyPdfLocal`. |
| `CTX_HIST_OCR_PDF_ENGINE_NOT_FOUND` | Instalar/configurar OCRmyPDF, Ghostscript y Tesseract para PDF. |
| `CTX_HIST_OCR_PDF_FAILED` | Revisar salida operativa de OCRmyPDF y calidad del PDF fuente. |
| `CTX_HIST_OCR_TIMEOUT` | Revisar tamano/calidad del documento o aumentar timeout. |
| `CTX_HIST_OCR_NO_TEXT` | Revisar calidad del escaneo. |
| `CTX_HIST_OCR_LOW_CONFIDENCE` | Reprocesar con mejor imagen o motor externo futuro. |

## Politicas De No Fuga

- No loguear ruta completa del archivo.
- No loguear texto completo OCR.
- No retornar artefactos temporales al cliente.
- No persistir fragmentos cuando OCR falla o tiene baja confianza.

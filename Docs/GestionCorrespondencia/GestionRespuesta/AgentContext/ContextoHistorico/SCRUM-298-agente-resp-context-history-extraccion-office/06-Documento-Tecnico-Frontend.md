# Documento Tecnico Frontend

## Objetivo Frontend

No hay nuevo componente UI. El cambio mejora los estados y conteos ya expuestos por la API administrativa existente.

## Alcance Para UI

La UI operativa puede seguir usando:

- `extraer-documentos`
- `estado`
- `reintentar-fallidos`

## Estados Esperados

| Estado | Significado UI |
|---|---|
| `ready` | Documento Office extraido y fragmentado. |
| `unsupported` | Formato no procesable o `.doc` sin LibreOffice configurado. |
| `pending_ocr` | Texto extraido insuficiente/corrupto; requiere OCR. |
| `failed` | Incidente recuperable de lectura/conversion. |

## Mensajes Recomendados

- `CTX_HIST_DOC_LEGACY_DOC_CONVERTER_UNAVAILABLE`: "Documento DOC requiere conversor LibreOffice configurado."
- `CTX_HIST_DOC_OFFICE_DOCX_READER_FAILED`: "No fue posible leer el documento Word."
- `CTX_HIST_DOC_LOW_TEXT_QUALITY`: "El documento requiere OCR para obtener texto confiable."

## Restricciones

Frontend no debe esperar texto completo, paths, bytes, URLs ni artefactos temporales. Solo debe mostrar estados, conteos y codigos funcionales sanitizados.

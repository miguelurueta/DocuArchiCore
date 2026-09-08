# Riesgos Y Compatibilidad

## Riesgos

- `stored-document` requiere resolver productivo especifico del entorno para gabinete/idDocumento/alias.
- El motor OCR base sigue desacoplado; el flujo actual encola `ra_ocr_job`.
- Los artefactos reales dependen del worker/motor OCR y de `ra_ocr_artifact`.
- El runner OCR queda deshabilitado por defecto; despliegue debe activar `DocumentProcessing:OcrWorker:Enabled=true` solo en ambientes con OCR, DB y storage configurados.
- `DefaultDbAlias` es obligatorio cuando el runner esta habilitado; si falta, el hosted service omite la iteracion y registra error operativo.

## Compatibilidad

- No rompe API OCR porque no existe API OCR publica.
- Reutiliza upload chunk existente.
- No cambia contratos de almacenamiento documental.
- Agrega API Document Processing nueva bajo `/api/document-processing/jobs`.
- El hosted worker es compatible con schedulers externos: si `Enabled=false`, los jobs quedan `queued` para procesamiento manual o externo.

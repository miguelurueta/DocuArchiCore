# Riesgos Y Compatibilidad

## Riesgos

| Riesgo | Mitigacion |
| --- | --- |
| Tesseract no instalado. | Rutas absolutas configuradas y codigo `CTX_HIST_OCR_ENGINE_NOT_FOUND`. |
| OCRmyPDF/Ghostscript no instalado para PDF. | Rutas absolutas configuradas y codigo `CTX_HIST_OCR_PDF_ENGINE_NOT_FOUND`. |
| OCR lento en documentos grandes. | Timeout configurable. |
| Texto OCR corrupto. | Evaluacion de longitud/confianza y no persistencia de fragmentos no confiables. |
| Fuga de rutas o texto sensible. | Metadata y eventos sanitizados. |
| Diferencias por idioma. | `Languages` configurable, default `spa+eng`. |

## Compatibilidad

- El endpoint existente sigue funcionando sin parametros nuevos.
- `includeOcr=false` mantiene comportamiento previo.
- No se crean tablas ni migraciones.
- No se cambia permiso operativo.
- No se rompen documentos Office de SCRUM-298.
- No se modifica el flujo de indexacion historica de SCRUM-293.

## Deuda Tecnica No Resuelta

- La carpeta raiz `DocumentExtraction` aun contiene clases grandes del flujo principal. SCRUM-299 agrega OCR en su propia subcarpeta `Ocr` para no ampliar esa deuda.
- APIs externas de OCR quedan fuera de alcance; el contrato permite agregarlas despues.

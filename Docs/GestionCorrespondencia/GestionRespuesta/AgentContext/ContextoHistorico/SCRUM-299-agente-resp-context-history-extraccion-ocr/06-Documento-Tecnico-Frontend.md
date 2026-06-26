# Documento Tecnico Frontend

## Alcance Frontend

SCRUM-299 no introduce pantallas nuevas obligatorias. El frontend administrativo puede seguir usando el flujo existente de extraccion documental.

## Cambios Consumibles

Cuando se exponga control operativo, el frontend debe mapear:

- Toggle `includeOcr`.
- Selector `ocrProvider` con `TesseractLocal` para imagenes y `OcrMyPdfLocal` para PDF escaneado.
- Contadores `ocrProcessed`, `ocrReady`, `ocrPending`, `ocrFailed`.
- Estado por documento `pending_ocr` con codigos OCR.

## UX Operativa Recomendada

- Mostrar `pending_ocr` como alerta accionable, no como fallo de indexacion.
- Diferenciar:
  - OCR deshabilitado: requiere configuracion.
  - Motor no encontrado: requiere instalacion/configuracion Tesseract para imagenes u OCRmyPDF/Ghostscript para PDF.
  - Baja confianza: requiere revision o reproceso posterior.
- No mostrar rutas fisicas de documentos ni artefactos OCR.
- No mostrar texto completo OCR en respuestas administrativas; usar previews controlados si ya existen en el endpoint de estado.

## Sin Cambios De Navegacion

No se modifica menu, ruta SPA ni permisos visuales. El permiso funcional sigue siendo `gcor.ctxhist.index.operar`.

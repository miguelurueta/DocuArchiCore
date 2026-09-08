# Riesgos Y Compatibilidad

## Compatibilidad

- No cambia el endpoint administrativo.
- No cambia tablas.
- No cambia permisos.
- No agrega dependencia NuGet para DOCX; usa BCL ZIP/XML.
- XLSX reutiliza ClosedXML existente.

## Riesgos Residuales

- `.doc` legacy depende de LibreOffice instalado y configurado.
- DOCX con texto escaneado o glyphs corruptos terminara `pending_ocr`.
- El lector DOCX es intencionalmente textual; no interpreta imagenes, macros, objetos embebidos ni comentarios complejos.
- XLSX limita hojas, filas, columnas y caracteres; hojas enormes pueden quedar truncadas por diseno.

## Mitigaciones

- Estados no consumibles limpian fragmentos.
- Conversion `.doc` es opt-in.
- Timeout y cleanup para artefactos temporales.
- No se exponen paths ni contenido documental completo.

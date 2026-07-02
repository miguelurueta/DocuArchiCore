# Riesgos Y Compatibilidad

Compatibilidad:
- No cambia API publica.
- No cambia tablas `ra_office_*`.
- No mezcla Office con `ra_ocr_*`.

Riesgos:
- PDF/A real requiere validador adicional; mientras tanto retorna `OFFICE_PDFA_UNAVAILABLE`.
- Conversion PDF real depende de LibreOffice disponible en ambiente.
- E2E con DB real queda pendiente hasta preparar ambiente.

Mitigaciones:
- Estados operativos controlados.
- Manifiesto de conversion siempre que aplica.
- Logs de fallo preservados por retencion.

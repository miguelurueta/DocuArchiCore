# Riesgos Y Compatibilidad

Compatibilidad:
- No cambia API publica.
- No cambia tablas `ra_office_*`.
- No mezcla Office con `ra_ocr_*`.

Riesgos:
- PDF/A real depende de configurar validador externo; si no esta disponible retorna `OFFICE_PDFA_UNAVAILABLE`.
- Un PDF convertido puede fallar validacion PDF/A y retornar `OFFICE_PDFA_VALIDATION_FAILED`.
- Conversion PDF real depende de LibreOffice disponible en ambiente.
- E2E con DB real queda pendiente hasta preparar ambiente.

Mitigaciones:
- Estados operativos controlados.
- Manifiesto de conversion siempre que aplica.
- Reporte PDF/A conservado cuando el validador se ejecuta.
- Logs de fallo preservados por retencion.

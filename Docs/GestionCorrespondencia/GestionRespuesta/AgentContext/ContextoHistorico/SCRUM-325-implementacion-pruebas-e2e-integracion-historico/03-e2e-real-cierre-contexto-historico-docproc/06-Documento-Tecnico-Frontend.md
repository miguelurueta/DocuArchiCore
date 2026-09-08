# Documento tecnico frontend

No aplica cambio frontend.

SCRUM-325 valida un proceso backend administrativo ya existente. La UI no debe renderizar estados internos de `ra_docproc_*`, `ra_ocr_*` o `ra_office_*` sin un contrato especifico aprobado.

Si una pantalla operativa necesita mostrar resultado de esta indexacion, debe consumir contratos sanitizados de Contexto Historico y no leer directamente:

- rutas fisicas;
- texto completo de documentos;
- metadata interna de motores OCR/Office;
- errores tecnicos no sanitizados.

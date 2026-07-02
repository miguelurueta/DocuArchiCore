# Observabilidad

Eventos agregados:
- `office_conversion_started`
- `office_conversion_completed`
- `office_conversion_failed`

Campos:
- `operationId`
- `stableSourceId`
- `officeJobId`
- `outputDocumentMode`
- `provider`
- `errorCode`
- `pdfaValidationReportPath`

Reglas:
- No registrar contenido documental.
- No registrar rutas como contrato externo.
- Conservar manifiesto, logs de conversion/fallo y reporte PDF/A como artefactos internos.
- PDF/A exitoso requiere reporte/evidencia del validador; si no existe validador configurado se registra `OFFICE_PDFA_UNAVAILABLE`.

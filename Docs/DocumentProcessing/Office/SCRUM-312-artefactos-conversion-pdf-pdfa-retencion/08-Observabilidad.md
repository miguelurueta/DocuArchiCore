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

Reglas:
- No registrar contenido documental.
- No registrar rutas como contrato externo.
- Conservar manifiesto y logs de conversion/fallo como artefactos internos.

# Riesgos y compatibilidad

## Riesgos

- El E2E real depende de API local levantada, credenciales validas y base de datos con fixture documental.
- Los fixtures pueden variar entre ambientes; la prueba descubre varios desde `ra_context_history_document_index` o acepta `SCRUM325_ID_RESPUESTA_RADICADOS`.
- OCR requiere configuracion local adicional; por eso `SCRUM325_INCLUDE_OCR` queda opt-in.
- Si los workers OCR/Office estan apagados, los jobs pueden quedar `queued`; eso bloquea el cierre completo.

## Compatibilidad

- No se cambia contrato publico.
- No se agregan tablas.
- No se modifica DI.
- La prueba reconoce `ra_context_history_context_events` como nombre real de tabla, aunque algunos prompts previos mencionen `ra_context_history_context_event`.
- `ra_context_history_index_operation` puede no registrar filas para la extraccion documental puntual; no reemplaza la evidencia obligatoria de eventos y Document Processing.
- SCRUM-294 esta pendiente y no forma parte de la aceptacion de SCRUM-325. Cuando SCRUM-294 se implemente, debe tener su propio E2E de consulta tool-calling sobre read model preparado.

## Riesgo residual aceptado

La existencia de `ra_ocr_job` o `ra_office_job` depende del tipo de documentos del fixture y del routing de Document Processing. La prueba valida integridad de referencias cuando esos procesadores participan.

# Runbook Soporte Delete

## Diagnóstico rápido
1. Tomar `meta.requestId` de la respuesta.
2. Buscar logs por `requestId`.
3. Identificar fase de fallo:
   - Restricción
   - DB transaccional
   - Fase física
   - Compensación

## Códigos y acción
1. `DEL-BIZ-SHARED-ACTIVE`
   - Acción: validar relación activa en tablas de compartidos.
2. `DEL-BIZ-PRODUCTION-RADICADO-ACTIVE`
   - Acción: validar vínculo en producción/radicado.
3. `DEL-FS-COMPENSATION-PERSISTED`
   - Acción: revisar evidencia en `ra_log_sotorage_compensacion`.
4. `DEL-FS-COMPENSATION-FAILED`
   - Acción: priorizar reconciliación manual y corregir persistencia.
5. `DEL-FS-XML-INDEX-RECONCILE`
   - Acción: ejecutar proceso de reconciliación de índice XML de expediente.

## Consultas operativas
1. Revisar evidencia técnica:
   - tabla `ra_log_sotorage_compensacion`
   - por `REQUEST_ID`, `ID_ALMACEN`, `FASE_ERROR`.
2. Revisar logdocuarchi para trazabilidad de operación de eliminación.

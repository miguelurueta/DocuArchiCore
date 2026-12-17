# Resumen — SCRUM-431

Estado: refinamiento pendiente de la decisión de identidad de entrada. Entregar la base del único POST `api/GestionCorrespondencia/solicitudes/contexto-documental` y la tool `get_solicitud_document_context`, con contrato estable, autorización y límites. El contrato HTTP no está implementado todavía. El adaptador interno independiente ya se implementó y pasó 65 pruebas focales/regresión; véase Evidencias/Adaptador/README.md.

El prompt delimita esta entrega frente a persistencia, indexación, extracción y cierre completo de fases posteriores. Reutilizar contratos comunes y consulta documental existente; no crear otro OCR ni generar respuestas de IA. La falta de preparación debe ser explícita y no se convierte en empty o ready sin prueba.

La consulta sobre `idSolicitud` aislado está pendiente: los resolutores revisados acreditan radicado y ruta/tarea Workflow. No se ha decidido admitir o rechazar esa entrada por cuenta del agente. [Inventario de código y commits](Evidencias/Refinamiento/inventario-estatico.json).

[Inicio y antecedentes](README.md), [requerimientos en refinamiento](02-Modelo-De-Requerimientos.md), [pruebas e inventario E2E](07-Pruebas.md), [riesgos y dependencias](09-Riesgos-Y-Compatibilidad.md).

# Consumo de contexto de solicitud

Enviar POST JSON al endpoint documentado con el Bearer de la sesión; no enviar alias, usuario, gabinete ni permisos. idRespuestaRadicado es opcional. Conservar el origen y referencias de Radicación o Workflow cuando se omita. No equiparar el identificador con el de una aprobación o tarea.

Leer data.agentContext.contextStatus. partial significa cobertura/preparación incompleta; en esta base los fragments están vacíos y no permiten afirmar contenido documental ni redactar conclusiones. empty exige inventario completo. No interpretar success=true como texto OCR listo. Mantener summary y versiones null; no rellenar con valores inventados.

Respetar agentContext.limits.truncated y sourceCoverage.inventoryComplete; authorizedDocumentsEvaluated solo cuenta documentos acreditados dentro del inventario evaluado. No extrapolar un total global. Los stableSourceId son opacos y no sirven como autorización.

En errores mostrar errors[].UserMessage y permitir consultar Code, meta.RequestId y diagnóstico seguro de meta.Metadata en Network. HTTP status ya viene resuelto por el servidor. No aplicar reintentos automáticos a 403/409/500. El endpoint no ejecuta acciones transaccionales ni prepara OCR. No se modificó un consumidor frontend en SCRUM-431; contrato inicial documentado, integración UI posterior.

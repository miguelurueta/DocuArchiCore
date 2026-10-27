# Consumidores y frontend

Sin implementación React en SCRUM-430. La inspección focal del coordinador y DocuArchiCore.Web no encontró consumidor frontend específico del endpoint; no prueba ausencia de clientes externos. Sí existen consumidores de pruebas .NET y Node live SCRUM-294. Inventariar integraciones externas antes de habilitar.

Conservar campos anteriores evita exigir una migración simultánea de UI/tooling. El nuevo consumidor opta por AgentContext y respeta partial/stale/failed y hallazgos source_not_found/truncated_context. No se promete diagnóstico en Console; se verifica respuesta HTTP en Network. No mostrar scope_key, rutas físicas, secretos ni contenido extra por el nuevo bloque.

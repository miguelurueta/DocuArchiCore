# SCRUM-246 — Worker de correo y adjuntos opcionales

El cambio continúa en los repositorios principales. El Worker usa el contenido persistido, adquiere exclusión mediante CAS y confirma el mensaje únicamente tras persistir el resultado que corresponde. La capacidad de adjuntos conserva copias independientes e integridad; su activación operativa sigue pendiente.

El endurecimiento diferencia ausencia de Outbox y error de lectura, limita entregas y versiones persistentes, impide republicar reintentos agotados, crea un scope por callback, separa concurrencia y prefetch, acota cancelación/apagado y agrega salud pasiva y telemetría con dimensiones acotadas. Certimail permanece bloqueado.

La aceptación de ACS se registra como ENVIADO; no acredita recepción, entrega certificada ni apertura. La integración documental de cada trámite continúa diferida por decisión del usuario.

Documentación: [cambios](02-Cambios-Tecnicos.md), [funciones y casos de uso](04-Funciones.md), [pruebas](05-Pruebas.md), [contrato HTTP](05-Contratos-Api.md), [frontend](06-Documento-Tecnico-Frontend.md), [inventario compilado](07-Inventario-Tecnico.md), [habilitación pendiente](06-Habilitacion-Real.md). El detalle histórico de adjuntos se conserva en [01-Adjuntos.md](01-Adjuntos.md).

Se reutilizan los contratos de [SCRUM-242](../SCRUM-242-servicio-despacho-correo/01-Resumen.md) y [SCRUM-245](../SCRUM-245-mensaje-cola/01-Resumen.md); no se reemplazan sus evidencias históricas.

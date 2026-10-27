# Observabilidad

El service registra:

- `requestId`
- `usuarioId`
- alias
- `contextStatus`
- `metaStatus`
- `errorCode`
- resumen seguro de filtros
- conteos de respuestas, documentos, fuentes y fragmentos
- truncamiento
- omision de fragmentos y resumen
- duracion en milisegundos

No se deben registrar tokens, passwords, connection strings, SQL sensible, paths fisicos, bytes, texto documental completo ni URLs temporales.

## Diagnóstico compatible SCRUM-430

El resumen de filtros registra presencia booleana y límites, sin sus valores. El controlador deja de registrar el radicado. Los fallos del servicio añaden `stage`, `operation`, `errorCode`, `metaStatus`, `durationMs` y `usuarioId` resuelto, correlacionados con `meta.RequestId`. La respuesta HTTP conserva diagnóstico controlado también en Production; los mensajes del proveedor y las excepciones retenidas en memoria no se serializan ni se registran en crudo.

La configuración de `AgentContext`, la política de retención y las pruebas de sanitización/correlación se documentan en [SCRUM-430/08-Observabilidad](../../../Core/SCRUM-430-agentcontext-contrato-transversal/08-Observabilidad.md) y su [reporte de pruebas](../../../Core/SCRUM-430-agentcontext-contrato-transversal/Evidencias/Resultados-E2E.md).

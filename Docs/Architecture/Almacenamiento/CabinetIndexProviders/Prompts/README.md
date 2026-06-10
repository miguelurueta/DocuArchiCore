# Prompts de implementacion - Cabinet Index Providers

Estos prompts implementan la estructura aprobada para construccion extensible de indices de gabinete.

Orden recomendado:

| Orden | Prompt | Proposito |
| --- | --- | --- |
| 1 | `PROMPT-01-contratos-modelos-y-resolucion-base.md` | Crear contratos, modelos y estructura base. |
| 2 | `PROMPT-02-politicas-configuracion-y-resolver.md` | Crear politicas de seleccion unica y validacion de parametros. |
| 3 | `PROMPT-03-providers-iniciales-request-workflow-radicacion.md` | Implementar providers iniciales sin integraciones externas. |
| 4 | `PROMPT-04-integracion-orchestrator-pre-transaccion.md` | Integrar resolucion de indices dentro del orchestrator antes de transaccion. |
| 5 | `PROMPT-05-provider-integracion-staging-api-controlada.md` | Implementar provider de integracion con staging y API externa controlada. |
| 6 | `PROMPT-06-pruebas-e2e-regresion-documentacion.md` | Cubrir E2E, regresion y documentacion final. |

Reglas globales:

- Muchos providers disponibles.
- Un solo provider seleccionado por operacion.
- Construccion de indices fuera del `begin transaction`.
- Persistencia dentro de `StorageTransactionCoordinator`.
- Sin cambios en controller.
- Sin SQL dinamico desde payload externo.
- El frontend puede enviar campos como valores semilla.
- Si se ejecuta provider, el provider prevalece en los campos que gobierna.
- Los conflictos criticos entre request seed y provider deben resolverse por politica explicita.

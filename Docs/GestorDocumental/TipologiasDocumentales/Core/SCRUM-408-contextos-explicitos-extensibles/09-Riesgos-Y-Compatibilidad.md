# Riesgos y compatibilidad

- Radicacion V2 sin direccion recibe error funcional y debe migrar a un literal canonico.
- IDs Workflow en Radicacion ya no cambian de provider.
- Un registro DI duplicado falla deterministicamente al construir el coordinador.
- Gestion Respuesta con ruta inconsistente conserva la validacion Workflow.
- Contextos no transaccionales en V2 conservan `requiereTipologia=false` y fuente `NO_APLICA_AL_CONTEXTO`.

Rollback: retirar registros/estrategias y restaurar el coordinador anterior; no existe migracion de datos.

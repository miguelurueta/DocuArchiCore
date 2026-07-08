# Riesgos Y Compatibilidad

## Compatibilidad

- No cambia contrato HTTP.
- No requiere DDL nuevo.
- Usa tablas existentes de Contexto Historico.
- Usa `ra_context_history_context_events` como tabla equivalente de eventos.

## Riesgos Residuales

| Riesgo | Mitigacion |
|---|---|
| Politica agregada de contexto no conectada completamente | `ContextSummaryUpdated=false` y documentacion explicita. |
| E2E pendiente sin fixture real validado | No cerrar sin evidencia SQL real. |
| Reproceso con texto cambiado requiere politica completa de versionado | Servicio evita duplicados por hash y registra eventos; versionado avanzado queda para politica de lote. |

## Rollback

Retirar el consumo del servicio interno de persistencia o desregistrarlo de DI. No hay migracion de esquema para revertir.

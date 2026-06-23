# Casos De Uso

```mermaid
flowchart LR
  Operador[Worker o Job Operativo] --> Backfill[Ejecutar backfill por lote]
  Backfill --> Fuente[Leer respuestas efectivas]
  Backfill --> Docs[Resolver documentos]
  Backfill --> ReadModel[Actualizar read model]
  Backfill --> Checkpoint[Actualizar checkpoint]
  Backfill --> Logs[Emitir observabilidad]
```

## Actores

| Actor | Responsabilidad |
|---|---|
| Worker/job operativo | Invoca `IRespuestaHistoricalBackfillService.RunBatchAsync`. |
| Repositorio fuente | Lee `ra_respuesta_radicado` y resuelve documentos. |
| Repositorios de persistencia | Guardan contexto, documentos, eventos, operaciones y checkpoints. |


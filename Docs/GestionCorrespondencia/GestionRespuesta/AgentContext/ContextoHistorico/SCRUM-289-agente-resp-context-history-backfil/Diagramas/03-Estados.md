# Estados

```mermaid
stateDiagram-v2
  [*] --> Pending
  Pending --> Running: RunBatchAsync
  Running --> Empty: sin filas
  Running --> Success: filas procesadas sin errores
  Running --> Partial: al menos una fila falla
  Running --> Failed: error global
  Success --> [*]
  Empty --> [*]
  Partial --> [*]
  Failed --> [*]
```

## Estados Operativos

| Estado | Significado |
|---|---|
| `running` | Lote en ejecucion. |
| `empty` | No hubo filas efectivas para procesar. |
| `success` | Lote procesado sin fallos de fila. |
| `partial` | Lote finalizado con fallos aislados. |
| `failed` | Error global antes de completar el lote. |


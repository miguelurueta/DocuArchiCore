# Estados

```mermaid
stateDiagram-v2
    [*] --> Pendiente
    Pendiente --> Validando
    Validando --> Rechazado: opciones invalidas
    Validando --> LeyendoCheckpoint
    LeyendoCheckpoint --> LeyendoFuente
    LeyendoFuente --> SinDatos: lote vacio
    LeyendoFuente --> Procesando
    Procesando --> OmitidoHashIgual
    Procesando --> Actualizado
    Procesando --> FallidoParcial
    OmitidoHashIgual --> ActualizandoCheckpoint
    Actualizado --> ActualizandoCheckpoint
    FallidoParcial --> ActualizandoCheckpoint
    ActualizandoCheckpoint --> Completado
    Rechazado --> [*]
    SinDatos --> [*]
    Completado --> [*]
```

## Estados Operativos

| Estado | Descripcion |
|---|---|
| `Rechazado` | Entrada invalida, por ejemplo `force=true` sin `reason`. |
| `SinDatos` | La fuente no devuelve registros para la ventana. |
| `OmitidoHashIgual` | Documento ya indexado con el mismo hash. |
| `Actualizado` | Contexto/documento/evento persistido. |
| `FallidoParcial` | Error controlado en una fila o documento; el lote reporta conteos. |


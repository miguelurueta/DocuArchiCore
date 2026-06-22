# Estados

```mermaid
stateDiagram-v2
    [*] --> empty
    empty --> ready: read model con contexto util
    ready --> partial: documentos pendientes/no soportados
    ready --> stale: checkpoint atrasado
    partial --> ready: documentos procesados
    stale --> ready: reindexacion completada
    ready --> failed: error tecnico
    partial --> failed: error bloqueante
```

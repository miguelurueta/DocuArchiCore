# Diagrama - Estados

```mermaid
stateDiagram-v2
    [*] --> empty
    empty --> ready: candidatos compatibles
    empty --> failed: error tecnico
    ready --> partial: faltante documental
    ready --> stale: checkpoint atrasado
    partial --> ready: evidencia completa
    partial --> stale: fuente mas nueva
    stale --> ready: reindexacion exitosa
    stale --> failed: error de reconstruccion
    failed --> ready: reproceso exitoso
    failed --> partial: reproceso parcial
```


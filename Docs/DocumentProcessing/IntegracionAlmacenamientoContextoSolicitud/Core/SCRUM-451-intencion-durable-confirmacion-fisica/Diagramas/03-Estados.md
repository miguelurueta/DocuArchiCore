# Estados de la integración de fase 2

```mermaid
stateDiagram-v2
    [*] --> waiting_physical_confirmation: admision con commit
    waiting_physical_confirmation --> ready: conjunto confirmado y politica permite
    waiting_physical_confirmation --> paused: conjunto confirmado y politica no permite
    waiting_physical_confirmation --> cancelled: compensacion confirmada
    ready --> cancelled: exclusión atomica antes de compensar
    paused --> cancelled: exclusión atomica antes de compensar
    ready --> obsolete: contenido cambiado
    paused --> obsolete: contenido cambiado
    completed --> obsolete: contenido cambiado
```

Se reutiliza la máquina completa de SCRUM-450. La fase 2 no añade despacho OCR. Sin cancelación durable se retienen bytes/registro para recuperación; no se inventa una transición a cancelled.
